using System.Collections.ObjectModel;
using Microsoft.EntityFrameworkCore;

namespace ComicBookCollector
{
    public enum GridViewMode { AllComics, UniqueSeries }

    /// <summary>
    /// Search box + filter combos + current series, captured as an immutable value for background queries.
    /// </summary>
    public sealed record ComicFilter(string SearchText, string? Publisher, int? Year, string? Condition, string? Series)
    {
        private static string EscapeLikePattern(string text) =>
            text.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");

        public bool HasUiFilters => SearchText.Length > 0 || Publisher != null || Year != null || Condition != null;

        /// <summary>Applies search and filters (not the series).</summary>
        public IQueryable<ComicBook> ApplyUiFilters(IQueryable<ComicBook> query)
        {
            // SQLite LIKE is case-insensitive for ASCII, so no per-row lower() calls are needed
            if (SearchText.Length > 0)
            {
                string pattern = "%" + EscapeLikePattern(SearchText) + "%";
                query = query.Where(c => EF.Functions.Like(c.Title, pattern, "\\") ||
                                         EF.Functions.Like(c.Publisher, pattern, "\\"));
            }
            if (Publisher != null)
            {
                string publisher = Publisher;
                query = query.Where(c => c.Publisher == publisher);
            }
            if (Year is int year)
            {
                query = query.Where(c => c.Year == year);
            }
            if (Condition != null)
            {
                string condition = Condition;
                query = query.Where(c => c.Condition == condition);
            }
            return query;
        }
    }

    /// <summary>
    /// State of the paginated cover grid: query, filters, view mode, paging, zoom, selection and tiles.
    /// Queries run on worker threads with their own short-lived DbContext; everything else is UI-thread only.
    /// </summary>
    public sealed class MainViewModel : ObservableObject
    {
        public const string AllPublishers = "(All Publishers)";
        public const string AllYears = "(All Years)";
        public const string AllConditions = "(All Conditions)";

        private readonly string _databasePath;
        private readonly ThumbnailService _thumbnails;
        private readonly HashSet<int> _selectedIds = new();

        private List<ComicBook> _allComics = new();
        private Dictionary<string, int> _seriesCounts = new();
        private bool _listLoaded;
        private int _queryGeneration;
        private int _pageGeneration;
        private CancellationTokenSource? _prefetchCts;
        private List<ComicTileViewModel> _pageTiles = new();

        private string _selectedPublisher = AllPublishers;
        private string _selectedYear = AllYears;
        private string _selectedCondition = AllConditions;
        private string _searchText = string.Empty;
        private GridViewMode _viewMode = GridViewMode.AllComics;
        private string? _seriesFilter;
        private bool _isSelectionMode;
        private int _zoom;
        private double _dpiScale = 1.0;
        private double _viewportWidth;
        private double _viewportHeight;
        private int _columns = 1;
        private int _pageSize = 24;
        private int _currentPage = 1;
        private int _totalPages = 1;
        private string _statusText = "Opening library...";
        private string _pageInfo = "Page 1 of 1";
        private string? _emptyMessage;
        private bool _isBusy;
        private TileMetrics _metrics;

        public MainViewModel(string databasePath, ThumbnailService thumbnails, int zoom)
        {
            _databasePath = databasePath;
            _thumbnails = thumbnails;
            _zoom = Math.Clamp(zoom, 50, 300);
            _metrics = TileMetrics.Create(_zoom, _dpiScale);
        }

        // ===== Bindable state =====

        public ObservableCollection<string> Publishers { get; } = new() { AllPublishers };
        public ObservableCollection<string> Years { get; } = new() { AllYears };
        public ObservableCollection<string> Conditions { get; } = new() { AllConditions };
        public ObservableCollection<TileRow> Rows { get; } = new();

        public string SelectedPublisher { get => _selectedPublisher; set => SetProperty(ref _selectedPublisher, value ?? AllPublishers); }
        public string SelectedYear { get => _selectedYear; set => SetProperty(ref _selectedYear, value ?? AllYears); }
        public string SelectedCondition { get => _selectedCondition; set => SetProperty(ref _selectedCondition, value ?? AllConditions); }
        public string SearchText { get => _searchText; set => SetProperty(ref _searchText, value ?? string.Empty); }

        public GridViewMode ViewMode => _viewMode;
        public string? SeriesFilter => _seriesFilter;
        public bool IsSelectionMode => _isSelectionMode;
        public bool IsNormalMode => !_isSelectionMode;
        public bool IsBackToSeriesVisible => _seriesFilter != null;
        public string ViewModeButtonText => _viewMode == GridViewMode.AllComics ? "View: All Comics" : "View: Series";
        public string CurrentViewText => _seriesFilter != null ? $"Viewing: {_seriesFilter}" : string.Empty;
        public string SelectionCountText => $"{_selectedIds.Count} comic(s) selected";
        public bool HasSelection => _selectedIds.Count > 0;
        public IReadOnlyCollection<int> SelectedIds => _selectedIds;

        public int Zoom => _zoom;
        public int CurrentPage => _currentPage;
        public int TotalPages => _totalPages;
        public int PageSize => _pageSize;
        public bool CanGoBack => _currentPage > 1;
        public bool CanGoForward => _currentPage < _totalPages;

        public string StatusText { get => _statusText; set => SetProperty(ref _statusText, value); }
        public string PageInfo { get => _pageInfo; private set => SetProperty(ref _pageInfo, value); }
        public string? EmptyMessage { get => _emptyMessage; private set => SetProperty(ref _emptyMessage, value); }
        public bool IsBusy { get => _isBusy; private set => SetProperty(ref _isBusy, value); }

        /// <summary>The unique-series grid shows one representative comic per series.</summary>
        public bool IsUniqueSeriesGrid => _viewMode == GridViewMode.UniqueSeries && _seriesFilter == null;

        public ComicFilter CurrentFilter => new(
            SearchText.Trim(),
            SelectedPublisher == AllPublishers ? null : SelectedPublisher,
            SelectedYear != AllYears && int.TryParse(SelectedYear, out int year) ? year : null,
            SelectedCondition == AllConditions ? null : SelectedCondition,
            _seriesFilter);

        private void RaiseModeProperties()
        {
            OnPropertyChanged(nameof(ViewMode));
            OnPropertyChanged(nameof(SeriesFilter));
            OnPropertyChanged(nameof(IsSelectionMode));
            OnPropertyChanged(nameof(IsNormalMode));
            OnPropertyChanged(nameof(IsBackToSeriesVisible));
            OnPropertyChanged(nameof(ViewModeButtonText));
            OnPropertyChanged(nameof(CurrentViewText));
            OnPropertyChanged(nameof(IsUniqueSeriesGrid));
            RaiseSelectionProperties();
        }

        private void RaiseSelectionProperties()
        {
            OnPropertyChanged(nameof(SelectionCountText));
            OnPropertyChanged(nameof(HasSelection));
        }

        // ===== Filters =====

        public async Task LoadFilterOptionsAsync()
        {
            // One query for all three combo boxes
            var rows = await Task.Run(() =>
            {
                using var context = new ComicBookContext(_databasePath);
                return context.ComicBooks.AsNoTracking()
                    .Select(c => new { c.Publisher, c.Year, c.Condition })
                    .ToList();
            });

            // Keep the "(All ...)" entry (index 0) so the combo boxes never lose their selection
            static void Fill(ObservableCollection<string> target, string all, IEnumerable<string> values)
            {
                if (target.Count == 0 || target[0] != all)
                    target.Insert(0, all);
                while (target.Count > 1)
                    target.RemoveAt(target.Count - 1);
                foreach (var value in values)
                    target.Add(value);
            }

            Fill(Publishers, AllPublishers, rows.Where(c => !string.IsNullOrEmpty(c.Publisher)).Select(c => c.Publisher).Distinct().OrderBy(p => p));
            Fill(Years, AllYears, rows.Where(c => c.Year > 0).Select(c => c.Year).Distinct().OrderByDescending(y => y).Select(y => y.ToString()));
            Fill(Conditions, AllConditions, rows.Where(c => !string.IsNullOrEmpty(c.Condition)).Select(c => c.Condition).Distinct().OrderBy(c => c));

            SelectedPublisher = AllPublishers;
            SelectedYear = AllYears;
            SelectedCondition = AllConditions;
            OnPropertyChanged(nameof(SelectedPublisher));
            OnPropertyChanged(nameof(SelectedYear));
            OnPropertyChanged(nameof(SelectedCondition));
        }

        public void ResetFilters()
        {
            SearchText = string.Empty;
            SelectedPublisher = AllPublishers;
            SelectedYear = AllYears;
            SelectedCondition = AllConditions;
        }

        // ===== View mode / series / selection =====

        public Task ToggleViewModeAsync()
        {
            _viewMode = _viewMode == GridViewMode.AllComics ? GridViewMode.UniqueSeries : GridViewMode.AllComics;
            _seriesFilter = null;
            RaiseModeProperties();
            return RefreshAsync();
        }

        public Task ViewSeriesAsync(string seriesTitle)
        {
            _seriesFilter = seriesTitle;
            RaiseModeProperties();
            return RefreshAsync();
        }

        public Task ClearSeriesAsync()
        {
            _seriesFilter = null;
            RaiseModeProperties();
            return RefreshAsync();
        }

        public void EnterSelectionMode()
        {
            _isSelectionMode = true;
            _selectedIds.Clear();
            RaiseModeProperties();
            RebuildPage(); // tiles get checkboxes; the comic list is unchanged
        }

        public void ExitSelectionMode()
        {
            _isSelectionMode = false;
            _selectedIds.Clear();
            RaiseModeProperties();
            RebuildPage();
        }

        private void OnTileSelectionChanged(ComicTileViewModel tile)
        {
            if (tile.IsSelected)
                _selectedIds.Add(tile.Comic.Id);
            else
                _selectedIds.Remove(tile.Comic.Id);
            RaiseSelectionProperties();
        }

        // ===== Loading =====

        /// <summary>Re-queries the list (after edits, filter changes...) and shows page 1.</summary>
        public Task RefreshAsync()
        {
            _currentPage = 1;
            return ReloadListAsync();
        }

        /// <summary>Re-queries the list, keeping the current page.</summary>
        public async Task ReloadListAsync()
        {
            using var _ = PerformanceProfiler.Instance.Profile("Database.LoadComicBooks");

            int generation = ++_queryGeneration;
            var filter = CurrentFilter;
            bool seriesGrid = IsUniqueSeriesGrid;

            IsBusy = true;
            StatusText = seriesGrid ? "Loading series..." : "Loading comics...";
            try
            {
                var (comics, counts) = await Task.Run(() => seriesGrid ? QueryUniqueSeries(filter) : (QueryComics(filter), new Dictionary<string, int>()));
                if (generation != _queryGeneration)
                    return; // a newer query superseded this one

                _allComics = comics;
                _seriesCounts = counts;
                _listLoaded = true;
                RebuildPage();
            }
            finally
            {
                if (generation == _queryGeneration)
                    IsBusy = false;
            }
        }

        private List<ComicBook> QueryComics(ComicFilter filter)
        {
            using var _ = PerformanceProfiler.Instance.Profile("Database.QueryAllComics");
            using var context = new ComicBookContext(_databasePath);

            IQueryable<ComicBook> query = context.ComicBooks.AsNoTracking();
            if (filter.Series != null)
            {
                string seriesTitle = filter.Series;
                query = query.Where(c => c.Title == seriesTitle);
            }

            return filter.ApplyUiFilters(query)
                .OrderBy(c => c.Title)
                .ThenBy(c => c.IssueNumber)
                .ToList();
        }

        /// <summary>Unique-series view: one representative comic (lowest issue) per title, plus issue counts.</summary>
        private (List<ComicBook>, Dictionary<string, int>) QueryUniqueSeries(ComicFilter filter)
        {
            using var _ = PerformanceProfiler.Instance.Profile("Database.LoadUniqueSeries");
            using var context = new ComicBookContext(_databasePath);

            var rows = filter.ApplyUiFilters(context.ComicBooks.AsNoTracking())
                .OrderBy(c => c.Title)
                .ThenBy(c => c.IssueNumber)
                .Select(c => new { c.Id, c.Title })
                .ToList();

            var firstIds = new List<int>();
            var counts = new Dictionary<string, int>();
            string? currentTitle = null;
            foreach (var row in rows)
            {
                if (row.Title != currentTitle)
                {
                    currentTitle = row.Title;
                    firstIds.Add(row.Id);
                    counts[row.Title] = 0;
                }
                counts[row.Title]++;
            }

            var firstComics = context.ComicBooks.AsNoTracking()
                .Where(c => firstIds.Contains(c.Id))
                .ToDictionary(c => c.Id);

            var comics = firstIds.Where(firstComics.ContainsKey).Select(id => firstComics[id]).ToList();
            return (comics, counts);
        }

        /// <summary>
        /// Every comic currently in view, in grid order (the reader's next/previous comic list).
        /// In the unique-series view this is every comic matching the filters.
        /// </summary>
        public async Task<List<ComicBook>> GetCurrentlyDisplayedComicsAsync()
        {
            if (_listLoaded && !IsUniqueSeriesGrid)
                return new List<ComicBook>(_allComics);

            var filter = CurrentFilter with { Series = null };
            return await Task.Run(() =>
            {
                using var context = new ComicBookContext(_databasePath);
                return filter.ApplyUiFilters(context.ComicBooks.AsNoTracking())
                    .OrderBy(c => c.Title)
                    .ThenBy(c => c.IssueNumber)
                    .ToList();
            });
        }

        /// <summary>Clears the in-memory list (e.g. after the database was emptied).</summary>
        public void ClearList()
        {
            _allComics.Clear();
            _seriesCounts.Clear();
            _listLoaded = false;
            RebuildPage();
        }

        // ===== Layout, zoom and paging =====

        /// <summary>
        /// Called by the view when the grid's viewport or DPI changes. Re-flows rows, and re-pages
        /// when the number of tiles per page changes noticeably.
        /// </summary>
        public void SetViewport(double width, double height, double dpiScale)
        {
            bool dpiChanged = Math.Abs(dpiScale - _dpiScale) > 0.001;
            _viewportWidth = width;
            _viewportHeight = height;
            _dpiScale = dpiScale;

            if (dpiChanged)
                _metrics = TileMetrics.Create(_zoom, _dpiScale);

            int oldPageSize = _pageSize;
            int oldColumns = _columns;
            CalculatePageSize();
            if (_pageSize != oldPageSize || _columns != oldColumns || dpiChanged)
                DebugLogger.Log($"Viewport {width:F0}x{height:F0} DIP at {dpiScale:P0}: {_columns} columns, page size {_pageSize} (tile {_metrics.OuterWidth:F0}x{_metrics.OuterHeight:F0} DIP)");

            if (!_listLoaded)
                return;

            if (dpiChanged || Math.Abs(_pageSize - oldPageSize) > 2)
            {
                // Keep the first comic of the current page in view
                int firstIndex = (_currentPage - 1) * oldPageSize;
                _currentPage = firstIndex / _pageSize + 1;
                RebuildPage();
            }
            else if (_columns != oldColumns)
            {
                ReflowRows();
            }
        }

        public void SetZoom(int zoom)
        {
            zoom = Math.Clamp(zoom, 50, 300);
            if (zoom == _zoom)
                return;

            int firstIndex = (_currentPage - 1) * _pageSize;
            _zoom = zoom;
            _metrics = TileMetrics.Create(_zoom, _dpiScale);
            OnPropertyChanged(nameof(Zoom));

            // Thumbnails at the old size are no longer needed. The disk cache keeps them for next time.
            _thumbnails.ClearMemory();

            CalculatePageSize();
            _currentPage = firstIndex / _pageSize + 1;
            if (_listLoaded)
                RebuildPage();
        }

        private void CalculatePageSize()
        {
            if (_viewportWidth <= 0 || _viewportHeight <= 0)
                return;

            _columns = Math.Max(1, (int)(_viewportWidth / _metrics.OuterWidth));
            int rowsPerPage = Math.Max(1, (int)(_viewportHeight / _metrics.OuterHeight));
            _pageSize = Math.Clamp(_columns * rowsPerPage, 12, 200);
        }

        public void GoToPage(int page)
        {
            page = Math.Clamp(page, 1, _totalPages);
            if (page == _currentPage)
                return;
            _currentPage = page;
            using var _ = PerformanceProfiler.Instance.Profile("Navigation.ShowPageQuick");
            RebuildPage();
        }

        public void NextPage() => GoToPage(_currentPage + 1);
        public void PreviousPage() => GoToPage(_currentPage - 1);
        public void FirstPage() => GoToPage(1);
        public void LastPage() => GoToPage(_totalPages);

        private List<ComicBook> GetPageComics(int pageNumber)
        {
            int skip = (pageNumber - 1) * _pageSize;
            if (skip < 0 || skip >= _allComics.Count)
                return new List<ComicBook>();
            return _allComics.GetRange(skip, Math.Min(_pageSize, _allComics.Count - skip));
        }

        /// <summary>
        /// Builds the tiles for the current page. Covers already in memory appear immediately;
        /// the rest are decoded in parallel on worker threads. Neighbouring pages are then prefetched.
        /// </summary>
        private void RebuildPage()
        {
            _pageGeneration++;
            _prefetchCts?.Cancel();

            _totalPages = Math.Max(1, (int)Math.Ceiling((double)_allComics.Count / _pageSize));
            _currentPage = Math.Clamp(_currentPage, 1, _totalPages);

            var metrics = _metrics;
            bool seriesGrid = IsUniqueSeriesGrid;
            var tiles = new List<ComicTileViewModel>();
            var missing = new List<string>();
            int index = (_currentPage - 1) * _pageSize + 1;

            foreach (var comic in GetPageComics(_currentPage))
            {
                int? seriesCount = seriesGrid ? (_seriesCounts.TryGetValue(comic.Title, out int count) ? count : 1) : null;
                var tile = new ComicTileViewModel(comic, index++, metrics, _isSelectionMode,
                    _selectedIds.Contains(comic.Id), OnTileSelectionChanged, seriesCount);

                if (string.IsNullOrEmpty(comic.CoverImagePath))
                {
                    if (!tile.IsSeries)
                        tile.PlaceholderText = "No\nImage";
                }
                else
                {
                    tile.Thumbnail = _thumbnails.TryGetCached(comic.CoverImagePath, metrics.ThumbPixelWidth, metrics.ThumbPixelHeight);
                    if (tile.Thumbnail == null)
                        missing.Add(comic.CoverImagePath);
                }
                tiles.Add(tile);
            }

            _pageTiles = tiles;
            ReflowRows();

            EmptyMessage = _allComics.Count == 0 && CurrentFilter.HasUiFilters
                ? "No comics match the selected filters."
                : _allComics.Count == 0 && _listLoaded ? "No comics in this library yet. Use Import CBR/CBZ to add some." : null;

            UpdatePaginationText();
            DebugLogger.Log($"Pagination: Page {_currentPage} of {_totalPages}, Page Size: {_pageSize}, Items: {_allComics.Count}");

            _ = LoadPageThumbnailsAsync(_pageGeneration, tiles, missing, metrics);
        }

        private void ReflowRows()
        {
            Rows.Clear();
            for (int i = 0; i < _pageTiles.Count; i += _columns)
            {
                Rows.Add(new TileRow(_pageTiles.GetRange(i, Math.Min(_columns, _pageTiles.Count - i))));
            }
        }

        private async Task LoadPageThumbnailsAsync(int generation, List<ComicTileViewModel> tiles, List<string> missing, TileMetrics metrics)
        {
            try
            {
                if (missing.Count > 0)
                {
                    var results = await Task.Run(() => _thumbnails.LoadMany(missing, metrics.ThumbPixelWidth, metrics.ThumbPixelHeight));
                    if (generation != _pageGeneration)
                        return;

                    foreach (var tile in tiles)
                    {
                        if (tile.Thumbnail != null || !results.TryGetValue(tile.Comic.CoverImagePath, out var result))
                            continue;

                        if (result.Image != null)
                        {
                            tile.Thumbnail = result.Image;
                        }
                        else if (!tile.IsSeries)
                        {
                            if (result.Status == ThumbnailService.LoadStatus.Missing)
                            {
                                tile.PlaceholderText = "No\nImage";
                            }
                            else
                            {
                                DebugLogger.Log($"WARNING: Failed to load image for #{tile.Index}: {tile.Comic.Title} #{tile.Comic.IssueNumber}");
                                tile.PlaceholderText = "⚠\nLoad\nError";
                                tile.IsError = true;
                            }
                        }
                    }
                }

                if (generation == _pageGeneration)
                    PrefetchAdjacentPages(metrics);
            }
            catch (Exception ex)
            {
                DebugLogger.LogException("Loading page thumbnails", ex);
            }
        }

        /// <summary>Decodes the next and previous pages' covers into the memory cache in the background.</summary>
        private void PrefetchAdjacentPages(TileMetrics metrics)
        {
            var paths = new List<string>();
            foreach (int page in new[] { _currentPage + 1, _currentPage - 1 })
            {
                if (page < 1 || page > _totalPages)
                    continue;
                paths.AddRange(GetPageComics(page)
                    .Select(c => c.CoverImagePath)
                    .Where(p => !string.IsNullOrEmpty(p) && !_thumbnails.IsCached(p, metrics.ThumbPixelWidth, metrics.ThumbPixelHeight)));
            }

            if (paths.Count == 0)
                return;

            var cts = new CancellationTokenSource();
            _prefetchCts = cts;
            _ = Task.Run(() => _thumbnails.LoadMany(paths, metrics.ThumbPixelWidth, metrics.ThumbPixelHeight, cts.Token));
        }

        private void UpdatePaginationText()
        {
            bool seriesGrid = IsUniqueSeriesGrid;
            string noun = seriesGrid ? "series" : "comics";
            int skip = (_currentPage - 1) * _pageSize;
            int shownTo = Math.Min(skip + _pageSize, _allComics.Count);

            string pageInfo = $"Page {_currentPage} of {_totalPages}";
            string rangeInfo = _allComics.Count == 0
                ? $"No {noun}"
                : $"Showing {skip + 1}-{shownTo} of {_allComics.Count} {noun}";

            if (seriesGrid)
                rangeInfo += $" | Total Comics: {_seriesCounts.Values.Sum()}";
            else if (_seriesFilter != null)
                rangeInfo = $"Series: {_seriesFilter} | {rangeInfo}";

            PageInfo = pageInfo;
            StatusText = $"{pageInfo} | {rangeInfo}";
            OnPropertyChanged(nameof(CurrentPage));
            OnPropertyChanged(nameof(TotalPages));
            OnPropertyChanged(nameof(CanGoBack));
            OnPropertyChanged(nameof(CanGoForward));
        }

        public void Shutdown()
        {
            _queryGeneration++;
            _pageGeneration++;
            _prefetchCts?.Cancel();
            if (_thumbnails.Hits + _thumbnails.Misses > 0)
            {
                DebugLogger.Log($"Final cache statistics - Hits: {_thumbnails.Hits}, Misses: {_thumbnails.Misses}, Evictions: {_thumbnails.Evictions}");
                DebugLogger.Log($"Cache memory usage at exit: {_thumbnails.MemoryBytes / (1024 * 1024)}MB");
            }
        }
    }
}
