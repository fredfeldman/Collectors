using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using Microsoft.EntityFrameworkCore;

namespace ComicBookCollector
{
    public partial class MainWindow : Window
    {
        private readonly LibraryConfig _currentLibrary;
        private readonly ThumbnailService _thumbnails;
        private readonly MainViewModel _vm;
        private ComicBookContext _context = null!;
        private AppSettings _settings;
        private GlobalAppSettings _globalSettings;

        private readonly DispatcherTimer _resizeTimer = new() { Interval = TimeSpan.FromMilliseconds(300) };
        private readonly DispatcherTimer _zoomTimer = new() { Interval = TimeSpan.FromMilliseconds(250) };
        private ScrollViewer? _gridScrollViewer;
        private bool _isReady;

        public MainWindow(LibraryConfig library)
        {
            InitializeComponent();

            _currentLibrary = library;
            Title = $"Comic Book Collector - {library.Name}";

            _settings = AppSettings.Load(library);
            _globalSettings = GlobalAppSettings.Load();

            // The disk cache lives in its own sub-folder: the thumbnail folder itself holds the extracted
            // cover images, which the cache's cleanup must never touch.
            _thumbnails = new ThumbnailService(new ThumbnailDiskCache(Path.Combine(library.ThumbnailCachePath, "DiskCache")));
            string legacyCacheDirectory = library.ThumbnailCachePath;
            Task.Run(() => ThumbnailDiskCache.DeleteLegacyEntries(legacyCacheDirectory));

            _vm = new MainViewModel(library.DatabasePath, _thumbnails, _settings.ThumbnailZoomLevel);
            DataContext = _vm;

            ZoomSlider.Value = _vm.Zoom;
            ZoomLabel.Text = $"Zoom: {_vm.Zoom}%";

            var version = Assembly.GetExecutingAssembly().GetName().Version;
            VersionText.Text = $"v{version?.ToString() ?? "1.0.0.0"}";

            _resizeTimer.Tick += ResizeTimer_Tick;
            _zoomTimer.Tick += ZoomTimer_Tick;
        }

        // ===== Startup =====

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            _gridScrollViewer = TileRows.Template.FindName("PART_ScrollViewer", TileRows) as ScrollViewer;
            UpdateViewport();

            // Opening/upgrading the database used to block the UI thread before the window appeared
            _vm.StatusText = "Opening library...";
            string databasePath = _currentLibrary.DatabasePath;
            string? error = await Task.Run(() => LibraryDatabase.EnsureReady(databasePath));
            if (error != null)
            {
                Dialogs.Warn(this, $"Error updating database schema: {error}", "Database Error");
            }

            _context = new ComicBookContext(databasePath);
            _isReady = true;

            await _vm.LoadFilterOptionsAsync();
            await _vm.ReloadListAsync();

            // Refresh query-planner statistics in the background (separate connection)
            _ = Task.Run(() => LibraryDatabase.Analyze(databasePath));
        }

        private void Window_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
        {
            _resizeTimer.Stop();
            _zoomTimer.Stop();
            _vm.Shutdown();
            _thumbnails.ClearMemory();
            _context?.Dispose();
        }

        // ===== Layout, keyboard and wheel paging =====

        private void UpdateViewport()
        {
            double width = _gridScrollViewer?.ViewportWidth > 0 ? _gridScrollViewer.ViewportWidth : TileRows.ActualWidth;
            double height = _gridScrollViewer?.ViewportHeight > 0 ? _gridScrollViewer.ViewportHeight : TileRows.ActualHeight;
            // Leave room for the vertical scroll bar so a full page never needs a horizontal one
            width = Math.Max(0, TileRows.ActualWidth - SystemParameters.VerticalScrollBarWidth - 4);
            _vm.SetViewport(width, Math.Max(0, height), VisualTreeHelper.GetDpi(this).DpiScaleX);
        }

        private void TileRows_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            // Debounce: re-page once resizing stops
            _resizeTimer.Stop();
            _resizeTimer.Start();
        }

        private void ResizeTimer_Tick(object? sender, EventArgs e)
        {
            _resizeTimer.Stop();
            UpdateViewport();
        }

        private void Window_DpiChanged(object sender, DpiChangedEventArgs e) => UpdateViewport();

        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            // Don't hijack typing in text boxes / combo boxes, or keys meant for menus
            if (_vm.TotalPages <= 1 || Keyboard.FocusedElement is TextBox or ComboBox or ComboBoxItem or MenuItem)
                return;

            switch (e.Key)
            {
                case Key.PageDown when _vm.CanGoForward:
                    _vm.NextPage();
                    e.Handled = true;
                    break;
                case Key.PageUp when _vm.CanGoBack:
                    _vm.PreviousPage();
                    e.Handled = true;
                    break;
                case Key.Home when _vm.CurrentPage != 1:
                    _vm.FirstPage();
                    e.Handled = true;
                    break;
                case Key.End when _vm.CurrentPage != _vm.TotalPages:
                    _vm.LastPage();
                    e.Handled = true;
                    break;
            }

            if (e.Handled)
                _gridScrollViewer?.ScrollToTop();
        }

        private void TileRows_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            if (_vm.TotalPages <= 1 || _gridScrollViewer == null)
                return;

            // Only change page when the grid is already scrolled to the edge
            bool atTop = _gridScrollViewer.VerticalOffset <= 0;
            bool atBottom = _gridScrollViewer.VerticalOffset >= _gridScrollViewer.ScrollableHeight - 1;

            if (e.Delta > 0 && atTop && _vm.CanGoBack)
            {
                _vm.PreviousPage();
                _gridScrollViewer.ScrollToTop();
                e.Handled = true;
            }
            else if (e.Delta < 0 && atBottom && _vm.CanGoForward)
            {
                _vm.NextPage();
                _gridScrollViewer.ScrollToTop();
                e.Handled = true;
            }
        }

        private void GoToPage(Action move)
        {
            move();
            _gridScrollViewer?.ScrollToTop();
        }

        private void FirstPage_Click(object sender, RoutedEventArgs e) => GoToPage(_vm.FirstPage);
        private void PrevPage_Click(object sender, RoutedEventArgs e) => GoToPage(_vm.PreviousPage);
        private void NextPage_Click(object sender, RoutedEventArgs e) => GoToPage(_vm.NextPage);
        private void LastPage_Click(object sender, RoutedEventArgs e) => GoToPage(_vm.LastPage);

        // ===== Zoom =====

        private void ZoomSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (ZoomLabel == null)
                return; // during InitializeComponent

            // Only update the label while the slider moves; the rebuild runs once it settles
            ZoomLabel.Text = $"Zoom: {(int)ZoomSlider.Value}%";
            _zoomTimer.Stop();
            _zoomTimer.Start();
        }

        private void ZoomTimer_Tick(object? sender, EventArgs e)
        {
            _zoomTimer.Stop();
            int zoom = (int)Math.Round(ZoomSlider.Value);
            if (zoom == _vm.Zoom)
                return;

            _vm.SetZoom(zoom);
            _settings.ThumbnailZoomLevel = _vm.Zoom;
            _settings.Save(_currentLibrary.Id);
            _gridScrollViewer?.ScrollToTop();
        }

        // ===== Search, filters and view mode =====

        private async void SearchBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                e.Handled = true;
                await RefreshAsync();
            }
        }

        private Task RefreshAsync()
        {
            if (!_isReady)
                return Task.CompletedTask;
            _gridScrollViewer?.ScrollToTop();
            return _vm.RefreshAsync();
        }

        private async void Search_Click(object sender, RoutedEventArgs e) => await RefreshAsync();
        private async void ApplyFilters_Click(object sender, RoutedEventArgs e) => await RefreshAsync();

        private async void ClearFilters_Click(object sender, RoutedEventArgs e)
        {
            _vm.ResetFilters();
            await RefreshAsync();
        }

        private async void ShowAll_Click(object sender, RoutedEventArgs e)
        {
            _vm.ResetFilters();
            if (_vm.SeriesFilter != null)
                await _vm.ClearSeriesAsync();
            else
                await RefreshAsync();
        }

        private async void ViewMode_Click(object sender, RoutedEventArgs e)
        {
            if (_isReady)
                await _vm.ToggleViewModeAsync();
        }

        private async void BackToSeries_Click(object sender, RoutedEventArgs e) => await _vm.ClearSeriesAsync();

        // ===== Tiles and context menus =====

        private static ComicTileViewModel? TileFrom(object sender) =>
            (sender as FrameworkElement)?.DataContext as ComicTileViewModel;

        private async void Tile_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (TileFrom(sender) is not ComicTileViewModel tile)
                return;

            if (tile.IsSelectionMode)
            {
                // In selection mode a click toggles the check box (the check box itself handles its own clicks)
                if (e.OriginalSource is not DependencyObject source || FindAncestor<CheckBox>(source) == null)
                {
                    tile.IsSelected = !tile.IsSelected;
                    e.Handled = true;
                }
                return;
            }

            if (e.ClickCount == 2)
            {
                e.Handled = true;
                if (tile.IsSeries)
                    await ViewSeriesAsync(tile.SeriesTitle);
                else
                    await OpenComicReaderAsync(tile.Comic);
            }
        }

        private static T? FindAncestor<T>(DependencyObject? element) where T : DependencyObject
        {
            while (element != null)
            {
                if (element is T match)
                    return match;
                element = VisualTreeHelper.GetParent(element);
            }
            return null;
        }

        private async void ReadComic_Click(object sender, RoutedEventArgs e)
        {
            if (TileFrom(sender) is ComicTileViewModel tile)
                await OpenComicReaderAsync(tile.Comic);
        }

        private async void ViewMetadata_Click(object sender, RoutedEventArgs e)
        {
            if (TileFrom(sender) is ComicTileViewModel tile)
            {
                var window = new MetadataWindow(tile.Comic, _currentLibrary.Id, _currentLibrary.DatabasePath) { Owner = this };
                window.ShowDialog();
                // The metadata window saves through its own context: re-query so the grid shows the change
                if (window.MetadataSaved)
                    await _vm.ReloadListAsync();
            }
        }

        private async void EditComic_Click(object sender, RoutedEventArgs e)
        {
            if (TileFrom(sender) is ComicTileViewModel tile)
                await EditComicBookAsync(tile.Comic);
        }

        private async void DeleteComic_Click(object sender, RoutedEventArgs e)
        {
            if (TileFrom(sender) is ComicTileViewModel tile)
                await DeleteComicBookAsync(tile.Comic);
        }

        private async void ViewSeries_Click(object sender, RoutedEventArgs e)
        {
            if (TileFrom(sender) is ComicTileViewModel tile)
                await ViewSeriesAsync(tile.SeriesTitle);
        }

        private async void FindMissingIssues_Click(object sender, RoutedEventArgs e)
        {
            if (TileFrom(sender) is ComicTileViewModel tile)
                await FindMissingIssuesAsync(tile.SeriesTitle);
        }

        private Task ViewSeriesAsync(string seriesTitle)
        {
            _gridScrollViewer?.ScrollToTop();
            return _vm.ViewSeriesAsync(seriesTitle);
        }

        // ===== Comic actions =====

        /// <summary>Saves a comic that may be detached (grid comics are loaded with AsNoTracking).</summary>
        private void SaveComic(ComicBook comic)
        {
            var tracked = _context.ComicBooks.Local.FirstOrDefault(c => c.Id == comic.Id);
            if (tracked == null)
            {
                _context.ComicBooks.Update(comic);
            }
            else if (!ReferenceEquals(tracked, comic))
            {
                _context.Entry(tracked).CurrentValues.SetValues(comic);
            }
            _context.SaveChanges();
        }

        private async Task ReloadAfterChangeAsync(bool reloadFilters = true)
        {
            if (reloadFilters)
                await _vm.LoadFilterOptionsAsync();
            await RefreshAsync();
        }

        private async Task OpenComicReaderAsync(ComicBook comic)
        {
            if (string.IsNullOrEmpty(comic.FilePath))
            {
                Dialogs.Warn(this, "The comic file path is not set.", "Missing Path");
                return;
            }

            bool isFolder = Directory.Exists(comic.FilePath);
            bool isFile = File.Exists(comic.FilePath);

            if (!isFolder && !isFile)
            {
                if (!Dialogs.Confirm(this, "The comic file or folder could not be found. Would you like to locate it manually?", "Not Found"))
                    return;

                // If the path has an extension it is most likely an archive, otherwise a folder
                string? located = Path.HasExtension(comic.FilePath)
                    ? Dialogs.PickFile(this, "Locate Comic File", "Comic Files|*.cbr;*.cbz|All Files|*.*")
                    : Dialogs.PickFolder(this, "Locate Comic Folder");

                if (located == null)
                    return;

                comic.FilePath = located;
                SaveComic(comic);
            }

            var currentComics = await _vm.GetCurrentlyDisplayedComicsAsync();
            int comicIndex = currentComics.FindIndex(c => c.Id == comic.Id);

            new ComicReaderWindow(comic, currentComics, comicIndex) { Owner = this }.ShowDialog();
        }

        private async Task EditComicBookAsync(ComicBook comic)
        {
            var window = new ComicBookWindow(_currentLibrary.Id, comic) { Owner = this };
            if (window.ShowDialog() == true)
            {
                SaveComic(comic);
                await ReloadAfterChangeAsync();
            }
        }

        private async Task DeleteComicBookAsync(ComicBook comic)
        {
            if (!Dialogs.Confirm(this, $"Are you sure you want to delete {comic.Title} #{comic.IssueNumber}?", "Confirm Delete"))
                return;

            // Cached thumbnails are left alone: they are keyed by cover path + size + timestamp,
            // so they can never be shown for a different image, and the LRU ages them out.
            var entity = _context.ComicBooks.Local.FirstOrDefault(c => c.Id == comic.Id) ?? comic;
            _context.ComicBooks.Remove(entity);
            _context.SaveChanges();
            await ReloadAfterChangeAsync();
        }

        private async void AddComic_Click(object sender, RoutedEventArgs e)
        {
            var window = new ComicBookWindow(_currentLibrary.Id) { Owner = this };
            if (window.ShowDialog() != true || window.ComicBook == null)
                return;

            var newComic = window.ComicBook;

            // Check for a hash-based duplicate if the file exists
            if (!string.IsNullOrEmpty(newComic.FilePath) && !string.IsNullOrEmpty(newComic.FileHash))
            {
                var duplicate = await FileHashService.CheckForDuplicateAsync(newComic.FilePath, _context);
                if (duplicate != null &&
                    !Dialogs.Confirm(this,
                        $"This file appears to be a duplicate of:\n\n" +
                        $"{duplicate.Title} #{duplicate.IssueNumber}\n" +
                        $"Publisher: {duplicate.Publisher}\n" +
                        $"File: {duplicate.FilePath}\n\n" +
                        "Do you want to add it anyway?",
                        "Duplicate Detected", MessageBoxImage.Warning))
                {
                    return;
                }
            }

            _context.ComicBooks.Add(newComic);
            _context.SaveChanges();
            await ReloadAfterChangeAsync();
        }

        private async Task FindMissingIssuesAsync(string seriesTitle)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_globalSettings.ComicVineApiKey))
                {
                    Dialogs.Warn(this,
                        "ComicVine API key is not configured.\n\n" +
                        "Please set your API key in File > Preferences to use this feature.",
                        "API Key Required");
                    return;
                }

                var ownedComics = _context.ComicBooks
                    .Where(c => c.Title == seriesTitle)
                    .OrderBy(c => c.IssueNumber)
                    .ToList();

                if (ownedComics.Count == 0)
                {
                    Dialogs.Info(this, $"No comics found for series: {seriesTitle}", "No Comics");
                    return;
                }

                int? volumeId = ownedComics.FirstOrDefault(c => c.VolumeId.HasValue)?.VolumeId;

                if (!volumeId.HasValue)
                {
                    if (!Dialogs.Confirm(this,
                            $"This series doesn't have ComicVine volume information yet.\n\n" +
                            $"Would you like to search ComicVine for \"{seriesTitle}\" to link it?",
                            "Volume Not Linked"))
                        return;

                    _vm.StatusText = $"Searching ComicVine for {seriesTitle}...";
                    var searchResults = await new ComicVineService(_globalSettings.ComicVineApiKey).SearchIssuesAsync(seriesTitle, 20);

                    if (searchResults.Count == 0)
                    {
                        Dialogs.Info(this,
                            $"No results found on ComicVine for \"{seriesTitle}\".\n\n" +
                            "Try searching from the metadata form for individual issues to link the volume.",
                            "No Results");
                        return;
                    }

                    // The first result's volume (the user confirms it below)
                    volumeId = searchResults[0].Volume?.Id;
                    if (!volumeId.HasValue)
                    {
                        Dialogs.Error(this, "Could not determine ComicVine Volume ID from search results.", "Error");
                        return;
                    }

                    var volumeName = searchResults[0].Volume?.Name ?? seriesTitle;
                    var publisher = searchResults[0].Volume?.Publisher?.Name ?? "Unknown";
                    var startYear = searchResults[0].Volume?.StartYear ?? "Unknown";

                    if (!Dialogs.Confirm(this,
                            $"Found ComicVine volume:\n\n" +
                            $"Name: {volumeName}\n" +
                            $"Publisher: {publisher}\n" +
                            $"Start Year: {startYear}\n" +
                            $"Volume ID: {volumeId}\n\n" +
                            "Is this the correct series?",
                            "Confirm Volume"))
                        return;

                    foreach (var comic in ownedComics)
                    {
                        comic.VolumeId = volumeId;
                    }
                    _context.SaveChanges();
                    DebugLogger.Log($"Linked series '{seriesTitle}' to ComicVine Volume ID: {volumeId}");
                }

                _vm.StatusText = $"Querying ComicVine for all issues in {seriesTitle}...";
                var allIssues = await new ComicVineService(_globalSettings.ComicVineApiKey).GetAllIssuesInVolumeAsync(volumeId.Value);

                if (allIssues.Count == 0)
                {
                    Dialogs.Info(this, $"No issues found on ComicVine for Volume ID: {volumeId}", "No Issues");
                    return;
                }

                DebugLogger.Log($"Found {allIssues.Count} issues on ComicVine for '{seriesTitle}' (Volume {volumeId})");
                new MissingIssuesWindow(seriesTitle, ownedComics, allIssues) { Owner = this }.ShowDialog();
            }
            catch (Exception ex)
            {
                DebugLogger.LogException($"Finding missing issues for '{seriesTitle}'", ex);
                Dialogs.Error(this, $"Error finding missing issues:\n\n{ex.Message}", "Error");
            }
            finally
            {
                _vm.StatusText = "Ready";
            }
        }

        // ===== Selection mode =====

        private void SelectMode_Click(object sender, RoutedEventArgs e) => _vm.EnterSelectionMode();

        private void CancelSelection_Click(object sender, RoutedEventArgs e) => _vm.ExitSelectionMode();

        private async void BulkEdit_Click(object sender, RoutedEventArgs e)
        {
            if (!_vm.HasSelection)
            {
                Dialogs.Info(this, "Please select at least one comic to edit.", "No Selection");
                return;
            }

            var ids = _vm.SelectedIds.ToList();
            var selectedComics = _context.ComicBooks.Where(c => ids.Contains(c.Id)).ToList();

            var window = new BulkEditWindow(selectedComics, _context) { Owner = this };
            if (window.ShowDialog() == true)
            {
                _vm.ExitSelectionMode();
                await ReloadAfterChangeAsync();
            }
        }

        // ===== Import / relink / organize / archive =====

        private ImportProgressWindow ShowProgressWindow(string title, string status)
        {
            var window = new ImportProgressWindow(title, status) { Owner = this };
            window.Show();
            return window;
        }

        private async void Import_Click(object sender, RoutedEventArgs e)
        {
            string folderToScan = _settings.LibraryFolder;
            if (string.IsNullOrEmpty(folderToScan) || !Directory.Exists(folderToScan))
            {
                string? picked = Dialogs.PickFolder(this, "Select folder containing CBR/CBZ files");
                if (picked == null)
                    return;
                folderToScan = picked;
            }

            var progressWindow = ShowProgressWindow("Import Progress", "Importing Comic Books...");
            var progress = progressWindow.CreateProgress();

            try
            {
                // Load duplicate-detection keys once, instead of hashing and querying per imported comic
                var existingComics = await _context.ComicBooks
                    .AsNoTracking()
                    .Select(c => new { c.Id, c.Title, c.IssueNumber, c.Publisher, c.FileHash, c.FileSize, c.FilePath })
                    .ToListAsync();

                var existingPaths = new HashSet<string>(
                    existingComics.Where(c => !string.IsNullOrEmpty(c.FilePath)).Select(c => c.FilePath),
                    StringComparer.OrdinalIgnoreCase);
                var existingByHash = new Dictionary<(long Size, string Hash), int>();
                foreach (var c in existingComics.Where(c => !string.IsNullOrEmpty(c.FileHash)))
                {
                    existingByHash.TryAdd((c.FileSize, c.FileHash), c.Id);
                }
                var existingMetadata = new HashSet<(string Title, int Issue, string Publisher)>(
                    existingComics.Select(c => (c.Title, c.IssueNumber, c.Publisher)));

                // Files already in the library are not re-processed
                var importer = new CbrImporter(_settings);
                var comics = await importer.ScanFolderAsync(folderToScan, progress, existingPaths);

                progressWindow.UpdateProgress($"\nFound {comics.Count} new comic books.");
                progressWindow.UpdateProgress("Checking for duplicates...");

                int added = 0, skipped = 0, duplicatesHash = 0;

                foreach (var comic in comics)
                {
                    // File hash (computed once during the scan) + size
                    if (!string.IsNullOrEmpty(comic.FileHash) &&
                        existingByHash.TryGetValue((comic.FileSize, comic.FileHash), out int duplicateId))
                    {
                        string sameAs = duplicateId > 0 ? $"same as #{duplicateId}" : "duplicate within this import";
                        progressWindow.UpdateProgress($"Duplicate detected (hash match): {comic.Title} #{comic.IssueNumber} ({sameAs})");
                        duplicatesHash++;
                        skipped++;
                        continue;
                    }

                    // Fallback: metadata match (title, issue, publisher)
                    if (!existingMetadata.Add((comic.Title, comic.IssueNumber, comic.Publisher)))
                    {
                        progressWindow.UpdateProgress($"Duplicate detected (metadata match): {comic.Title} #{comic.IssueNumber}");
                        skipped++;
                        continue;
                    }

                    _context.ComicBooks.Add(comic);
                    added++;

                    // Also catch duplicates within this import batch
                    if (!string.IsNullOrEmpty(comic.FileHash))
                        existingByHash.TryAdd((comic.FileSize, comic.FileHash), 0);
                }

                await _context.SaveChangesAsync();

                progressWindow.UpdateProgress("\nImport complete!");
                progressWindow.UpdateProgress($"Added: {added}");
                progressWindow.UpdateProgress($"Skipped (hash duplicates): {duplicatesHash}");
                progressWindow.UpdateProgress($"Skipped (metadata duplicates): {skipped - duplicatesHash}");
                progressWindow.SetComplete("Import complete");

                await progressWindow.WaitForCloseAsync();
                await _vm.LoadFilterOptionsAsync();
                await _vm.ReloadListAsync();
            }
            catch (Exception ex)
            {
                DebugLogger.LogException("Import", ex);
                progressWindow.UpdateProgress($"\nError: {ex.Message}");
                progressWindow.SetComplete("Import failed");
            }
        }

        private async void Relink_Click(object sender, RoutedEventArgs e)
        {
            string? folderPath = Dialogs.PickFolder(this, "Select folder containing CBR/CBZ files to re-link");
            if (folderPath == null)
                return;

            var comicsNeedingRelink = _context.ComicBooks
                .ToList()
                .Where(c => string.IsNullOrEmpty(c.FilePath) || !File.Exists(c.FilePath))
                .ToList();

            if (comicsNeedingRelink.Count == 0)
            {
                Dialogs.Info(this, "All comics already have valid file paths!", "Re-link Files");
                return;
            }

            if (!Dialogs.Confirm(this,
                    $"Found {comicsNeedingRelink.Count} comic(s) that need file paths.\n\n" +
                    "This will scan the selected folder and attempt to match files to comics based on title and issue number.\n\n" +
                    "Continue?",
                    "Re-link Files"))
                return;

            var progressWindow = ShowProgressWindow("Re-link Files", "Re-linking comic files...");
            var progress = progressWindow.CreateProgress();

            try
            {
                var comicFiles = await Task.Run(() =>
                    Directory.GetFiles(folderPath, "*.cbr", SearchOption.AllDirectories)
                        .Concat(Directory.GetFiles(folderPath, "*.cbz", SearchOption.AllDirectories))
                        .ToList());

                progressWindow.UpdateProgress($"Found {comicFiles.Count} comic files in folder.");
                progressWindow.UpdateProgress($"Attempting to match {comicsNeedingRelink.Count} comics...\n");

                int matched = 0, notMatched = 0;

                await Task.Run(() =>
                {
                    foreach (var comic in comicsNeedingRelink)
                    {
                        progress.Report($"Matching: {comic.Title} #{comic.IssueNumber}");

                        var matchedFile = FileOrganizer.FindMatchingFile(comic, comicFiles);
                        if (matchedFile != null)
                        {
                            comic.FilePath = matchedFile;
                            matched++;
                            progress.Report($"  ✓ Matched to: {Path.GetFileName(matchedFile)}");
                        }
                        else
                        {
                            notMatched++;
                            progress.Report("  ✗ No match found");
                        }
                    }
                });

                await _context.SaveChangesAsync();

                progressWindow.UpdateProgress("\n\nRe-linking complete!");
                progressWindow.UpdateProgress($"Matched: {matched}");
                progressWindow.UpdateProgress($"Not matched: {notMatched}");
                progressWindow.SetComplete("Re-linking complete");

                await progressWindow.WaitForCloseAsync();
                await _vm.ReloadListAsync();
            }
            catch (Exception ex)
            {
                progressWindow.UpdateProgress($"\nError: {ex.Message}");
                progressWindow.SetComplete("Re-linking failed");
            }
        }

        private async void Organize_Click(object sender, RoutedEventArgs e)
        {
            string? targetFolder = Dialogs.PickFolder(this, "Select folder where organized comic library will be created");
            if (targetFolder == null)
                return;

            var comicsWithFiles = _context.ComicBooks
                .ToList()
                .Where(c => !string.IsNullOrEmpty(c.FilePath) && File.Exists(c.FilePath))
                .ToList();

            if (comicsWithFiles.Count == 0)
            {
                Dialogs.Info(this,
                    "No comics with valid file paths found.\n\nUse 'Re-link Files' or 'Import CBR/CBZ' to add file paths first.",
                    "Organize Files");
                return;
            }

            var seriesGroups = comicsWithFiles
                .GroupBy(c => FileOrganizer.SanitizeFolderName(c.Title))
                .OrderBy(g => g.Key)
                .ToList();

            if (!Dialogs.Confirm(this,
                    $"Found {comicsWithFiles.Count} comic(s) across {seriesGroups.Count} series.\n\n" +
                    "This will:\n" +
                    $"• Create a folder for each series in: {targetFolder}\n" +
                    "• Move comic files into their respective series folders\n" +
                    "• Update file paths in the database\n" +
                    "• Optionally move cover images\n\n" +
                    "Continue?",
                    "Organize Files"))
                return;

            var moveCoverResult = Dialogs.YesNoCancel(this, "Do you also want to move cover images to the series folders?", "Move Cover Images");
            if (moveCoverResult == MessageBoxResult.Cancel)
                return;
            bool moveCoverImages = moveCoverResult == MessageBoxResult.Yes;

            var progressWindow = ShowProgressWindow("Organize Files", "Organizing comic files...");
            var progress = progressWindow.CreateProgress();

            try
            {
                var result = await Task.Run(() => FileOrganizer.Organize(seriesGroups, targetFolder, moveCoverImages, progress));

                await _context.SaveChangesAsync();

                progressWindow.UpdateProgress("\n\nOrganization complete!");
                progressWindow.UpdateProgress($"Comic files moved: {result.MovedFiles}");
                if (moveCoverImages)
                    progressWindow.UpdateProgress($"Cover images moved: {result.MovedCovers}");
                if (result.Errors > 0)
                    progressWindow.UpdateProgress($"Errors: {result.Errors}");
                progressWindow.SetComplete("Organization complete");

                await progressWindow.WaitForCloseAsync();
                await _vm.ReloadListAsync();
            }
            catch (Exception ex)
            {
                progressWindow.UpdateProgress($"\nError: {ex.Message}");
                progressWindow.SetComplete("Organization failed");
            }
        }

        private async void CreateArchive_Click(object sender, RoutedEventArgs e)
        {
            var window = new FolderToArchiveWindow(_settings) { Owner = this };
            if (window.ShowDialog() == true && window.CreatedComicBook != null)
            {
                _context.ComicBooks.Add(window.CreatedComicBook);
                _context.SaveChanges();
                await ReloadAfterChangeAsync();

                Dialogs.Info(this,
                    "Archive created and added to collection!\n\n" +
                    $"Title: {window.CreatedComicBook.Title} #{window.CreatedComicBook.IssueNumber}",
                    "Success");
            }
        }

        // ===== File menu =====

        private void Preferences_Click(object sender, RoutedEventArgs e)
        {
            var window = new PreferencesWindow(_settings, _currentLibrary.Id) { Owner = this };
            if (window.ShowDialog() == true)
            {
                _settings = AppSettings.Load(_currentLibrary);
                _globalSettings = GlobalAppSettings.Load();
            }
        }

        private void SwitchLibrary_Click(object sender, RoutedEventArgs e)
        {
            var libraryManager = LibraryManager.Load();
            var selection = new LibrarySelectionWindow(libraryManager) { Owner = this };
            if (selection.ShowDialog() == true && selection.SelectedLibrary != null &&
                selection.SelectedLibrary.Id != _currentLibrary.Id)
            {
                // Open the new library's window first, then close this one
                var newWindow = new MainWindow(selection.SelectedLibrary);
                Application.Current.MainWindow = newWindow;
                newWindow.Show();
                Close();
            }
        }

        private void ViewDebugLog_Click(object sender, RoutedEventArgs e)
        {
            string logPath = DebugLogger.GetLogFilePath();
            if (!File.Exists(logPath))
            {
                Dialogs.Info(this, "Debug log file does not exist yet.\n\nThe log will be created when comics are loaded.", "Debug Log");
                return;
            }
            Dialogs.OpenWithShell(this, logPath);
        }

        private void Exit_Click(object sender, RoutedEventArgs e) => Close();

        // ===== Tools menu =====

        private async void ValidateComics_Click(object sender, RoutedEventArgs e)
        {
            var comicsToValidate = await _vm.GetCurrentlyDisplayedComicsAsync();
            if (comicsToValidate.Count == 0)
            {
                Dialogs.Info(this, "No comics to validate. Import some comics first!", "No Comics");
                return;
            }

            if (!Dialogs.Confirm(this,
                    $"This will validate {comicsToValidate.Count} comic file(s) and check for issues that may prevent them from displaying.\n\n" +
                    "This may take a few minutes depending on the number and size of comics.\n\n" +
                    "Continue?",
                    "Validate Comic Files"))
                return;

            var progressWindow = ShowProgressWindow("Validate Comic Files", "Validating comic files...");
            var progress = progressWindow.CreateProgress();

            try
            {
                var validationResults = new List<ComicValidationResult>();
                progressWindow.UpdateProgress($"Validating {comicsToValidate.Count} comic files...\n");

                await Task.Run(() =>
                {
                    int current = 0;
                    foreach (var comic in comicsToValidate)
                    {
                        current++;
                        progress.Report($"[{current}/{comicsToValidate.Count}] Validating: {comic.Title} #{comic.IssueNumber}");

                        var validationResult = ComicValidator.ValidateComic(comic);
                        validationResults.Add(validationResult);

                        if (!validationResult.IsValid)
                            progress.Report($"  ✗ ERRORS: {string.Join(", ", validationResult.Issues)}");
                        else if (validationResult.Warnings.Any())
                            progress.Report($"  ⚠ {validationResult.Warnings.Count} warning(s)");
                        else
                            progress.Report("  ✓ OK");
                    }
                });

                int validCount = validationResults.Count(r => r.IsValid && r.Warnings.Count == 0);
                int warningCount = validationResults.Count(r => r.IsValid && r.Warnings.Count > 0);
                int errorCount = validationResults.Count(r => !r.IsValid);

                progressWindow.UpdateProgress("\n\nValidation Complete!");
                progressWindow.UpdateProgress($"✓ Perfect: {validCount}");
                progressWindow.UpdateProgress($"⚠ With warnings: {warningCount}");
                progressWindow.UpdateProgress($"✗ With errors: {errorCount}");
                progressWindow.SetComplete("Validation complete");

                await progressWindow.WaitForCloseAsync();
                new ValidationResultsWindow(validationResults) { Owner = this }.ShowDialog();
            }
            catch (Exception ex)
            {
                progressWindow.UpdateProgress($"\nError: {ex.Message}");
                progressWindow.SetComplete("Validation failed");
            }
        }

        private void PerformanceProfile_Click(object sender, RoutedEventArgs e) =>
            new PerformanceProfileWindow { Owner = this }.ShowDialog();

        private void ManageDiskCache_Click(object sender, RoutedEventArgs e) =>
            new DiskCacheWindow(_thumbnails.DiskCache) { Owner = this }.ShowDialog();

        // ===== Maintenance menu =====

        private async void ClearDatabase_Click(object sender, RoutedEventArgs e)
        {
            if (!Dialogs.Confirm(this,
                    "WARNING: This will delete ALL comics from the database!\n\n" +
                    "This action cannot be undone. Are you sure you want to continue?",
                    "Clear Database", MessageBoxImage.Warning, defaultNo: true))
                return;

            if (!Dialogs.Confirm(this,
                    "This is your last chance!\n\n" +
                    "All comic records will be permanently deleted from the database.\n" +
                    "Comic files and cover images will NOT be deleted.\n\n" +
                    "Continue with database clear?",
                    "Final Confirmation", MessageBoxImage.Exclamation, defaultNo: true))
                return;

            try
            {
                // A single DELETE (no need to load the rows first)
                int removedCount = _context.ComicBooks.ExecuteDelete();
                _context.ChangeTracker.Clear();

                _vm.ClearList();
                _thumbnails.ClearMemory();

                Dialogs.Info(this, $"Database cleared successfully!\n\n{removedCount} comic records removed.", "Database Cleared");
                await ReloadAfterChangeAsync();
            }
            catch (Exception ex)
            {
                Dialogs.Error(this, $"Error clearing database:\n{ex.Message}", "Error");
            }
        }

        private async void OptimizeDatabase_Click(object sender, RoutedEventArgs e)
        {
            if (!Dialogs.Confirm(this,
                    "This will optimize the database by:\n" +
                    "• Vacuuming to reclaim unused space\n" +
                    "• Rebuilding indexes for faster queries\n" +
                    "• Analyzing statistics for query optimization\n\n" +
                    "This may take a few moments. Continue?",
                    "Optimize Database"))
                return;

            var progressWindow = ShowProgressWindow("Optimize Database", "Optimizing database...");
            var progress = progressWindow.CreateProgress();
            string databasePath = _currentLibrary.DatabasePath;

            try
            {
                await Task.Run(() =>
                {
                    progress.Report("Optimizing database...");

                    // Own connection, so the UI context is never used from a worker thread
                    using var context = new ComicBookContext(databasePath);
                    var connection = context.Database.GetDbConnection();
                    connection.Open();

                    long QuerySize()
                    {
                        using var sizeCmd = connection.CreateCommand();
                        sizeCmd.CommandText = "SELECT page_count * page_size as size FROM pragma_page_count(), pragma_page_size();";
                        return Convert.ToInt64(sizeCmd.ExecuteScalar());
                    }

                    void Execute(string sql)
                    {
                        using var cmd = connection.CreateCommand();
                        cmd.CommandText = sql;
                        cmd.ExecuteNonQuery();
                    }

                    long sizeBefore = QuerySize();
                    progress.Report($"Database size before: {sizeBefore / 1024 / 1024} MB");

                    progress.Report("Running VACUUM...");
                    Execute("VACUUM;");
                    progress.Report("Running ANALYZE...");
                    Execute("ANALYZE;");
                    progress.Report("Rebuilding indexes...");
                    Execute("REINDEX;");

                    long sizeAfter = QuerySize();
                    progress.Report($"Database size after: {sizeAfter / 1024 / 1024} MB");
                    progress.Report($"Space reclaimed: {(sizeBefore - sizeAfter) / 1024 / 1024} MB");

                    connection.Close();
                    progress.Report("\nOptimization complete!");
                });

                progressWindow.SetComplete("Optimization complete");
            }
            catch (Exception ex)
            {
                progressWindow.UpdateProgress($"\nError: {ex.Message}");
                progressWindow.SetComplete("Optimization failed");
            }
        }

        private async void ClearCache_Click(object sender, RoutedEventArgs e)
        {
            int memoryCacheCount = _thumbnails.MemoryCount;
            long memoryCacheMB = _thumbnails.MemoryBytes / (1024 * 1024);
            var diskStats = _thumbnails.DiskCache.GetStatistics();

            if (!Dialogs.Confirm(this,
                    "This will clear both memory and disk caches:\n\n" +
                    "Memory Cache:\n" +
                    $"  • {memoryCacheCount} images cached\n" +
                    $"  • {memoryCacheMB} MB in use\n\n" +
                    "Disk Cache:\n" +
                    $"  • {diskStats.TotalFiles} thumbnail files\n" +
                    $"  • {diskStats.TotalSizeMB}\n\n" +
                    "Thumbnails will be regenerated when needed.\n\n" +
                    "Continue?",
                    "Clear All Caches"))
                return;

            try
            {
                _thumbnails.ClearMemory();
                await Task.Run(() => _thumbnails.DiskCache.ClearCache());

                Dialogs.Info(this,
                    "All caches cleared successfully!\n\n" +
                    $"Memory cache: {memoryCacheCount} images removed\n" +
                    $"Disk cache: {diskStats.TotalFiles} files removed ({diskStats.TotalSizeMB})",
                    "Caches Cleared");

                await RefreshAsync();
            }
            catch (Exception ex)
            {
                Dialogs.Error(this, $"Error clearing caches:\n{ex.Message}", "Error");
            }
        }

        private async void RebuildCache_Click(object sender, RoutedEventArgs e)
        {
            var coverPaths = await _context.ComicBooks
                .AsNoTracking()
                .Where(c => c.CoverImagePath != "")
                .Select(c => c.CoverImagePath)
                .Distinct()
                .ToListAsync();

            if (coverPaths.Count == 0)
            {
                Dialogs.Info(this, "No comics found in database.\n\nImport some comics first!", "Rebuild Cache");
                return;
            }

            if (!Dialogs.Confirm(this,
                    $"This will rebuild the thumbnail cache for all {coverPaths.Count} cover images.\n\n" +
                    "This process will:\n" +
                    "• Clear the disk cache\n" +
                    "• Pre-generate thumbnails at current zoom level\n" +
                    "• Save thumbnails to disk for faster loading\n\n" +
                    "This may take several minutes depending on collection size.\n\n" +
                    "Continue?",
                    "Rebuild Cache"))
                return;

            var progressWindow = ShowProgressWindow("Rebuild Cache", "Rebuilding thumbnail cache...");
            var progress = progressWindow.CreateProgress();

            try
            {
                // Only the disk cache is rebuilt; thumbnails already in memory are still valid
                progressWindow.UpdateProgress("Clearing disk cache...");
                await Task.Run(() => _thumbnails.DiskCache.ClearCache());

                progressWindow.UpdateProgress($"\nRebuilding cache for {coverPaths.Count} cover images...\n");

                var metrics = TileMetrics.Create(_vm.Zoom, VisualTreeHelper.GetDpi(this).DpiScaleX);
                int total = coverPaths.Count;
                int processed = 0, succeeded = 0, failed = 0;

                await Task.Run(() =>
                {
                    Parallel.ForEach(coverPaths, new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount }, coverPath =>
                    {
                        try
                        {
                            if (!File.Exists(coverPath))
                            {
                                Interlocked.Increment(ref failed);
                            }
                            else
                            {
                                // Decodes, resizes and writes the JPEG to the disk cache
                                using var thumbnail = _thumbnails.GenerateThumbnailBitmap(coverPath, metrics.ThumbPixelWidth, metrics.ThumbPixelHeight);
                                if (thumbnail != null)
                                    Interlocked.Increment(ref succeeded);
                                else
                                    Interlocked.Increment(ref failed);
                            }
                        }
                        catch (Exception ex)
                        {
                            Interlocked.Increment(ref failed);
                            DebugLogger.LogException($"Error caching thumbnail for {coverPath}", ex);
                        }

                        int done = Interlocked.Increment(ref processed);
                        if (done % 25 == 0 || done == total)
                        {
                            progress.Report($"Progress: {done}/{total} ({done * 100 / total}%) - {Volatile.Read(ref succeeded)} succeeded, {Volatile.Read(ref failed)} failed");
                        }
                    });
                });

                progressWindow.UpdateProgress("\n\nCache rebuild complete!");
                progressWindow.UpdateProgress($"Processed: {processed}");
                progressWindow.UpdateProgress($"Succeeded: {succeeded}");
                progressWindow.UpdateProgress($"Failed: {failed}");
                progressWindow.SetComplete("Cache rebuild complete");
            }
            catch (Exception ex)
            {
                progressWindow.UpdateProgress($"\nError: {ex.Message}");
                progressWindow.SetComplete("Cache rebuild failed");
            }
        }

        private async void UpdateFileHashes_Click(object sender, RoutedEventArgs e)
        {
            var allComics = _context.ComicBooks.ToList();
            if (allComics.Count == 0)
            {
                Dialogs.Info(this, "No comics found in database.\n\nImport some comics first!", "Update File Hashes");
                return;
            }

            // Only comics without a hash are processed (re-hashing the whole library reads every byte again)
            var comicsToHash = allComics
                .Where(c => string.IsNullOrEmpty(c.FileHash) && !string.IsNullOrEmpty(c.FilePath))
                .ToList();

            if (comicsToHash.Count == 0)
            {
                Dialogs.Info(this, "All comics already have file hashes.", "Update File Hashes");
                return;
            }

            if (!Dialogs.Confirm(this,
                    "This will compute file hashes for comics that do not have one yet.\n\n" +
                    $"Total comics: {allComics.Count}\n" +
                    $"Comics needing hash update: {comicsToHash.Count}\n\n" +
                    "File hashes are used for:\n" +
                    "• Duplicate detection\n" +
                    "• File integrity verification\n" +
                    "• Smart import operations\n\n" +
                    "This may take several minutes depending on collection size.\n\n" +
                    "Continue?",
                    "Update File Hashes"))
                return;

            var progressWindow = ShowProgressWindow("Update File Hashes", "Computing file hashes...");
            var progress = progressWindow.CreateProgress();

            try
            {
                progressWindow.UpdateProgress($"Updating file hashes for {comicsToHash.Count} comics...\n");

                int processed = 0, updated = 0, skipped = 0, failed = 0;

                // Hashing runs on worker threads; the tracked entities are only mutated (not saved) there
                await Task.Run(() =>
                {
                    foreach (var comic in comicsToHash)
                    {
                        processed++;

                        if (string.IsNullOrEmpty(comic.FilePath) || !File.Exists(comic.FilePath))
                        {
                            skipped++;
                            if (processed % 50 == 0)
                                progress.Report($"Progress: {processed}/{comicsToHash.Count} ({processed * 100 / comicsToHash.Count}%)");
                            continue;
                        }

                        try
                        {
                            comic.FileSize = new FileInfo(comic.FilePath).Length;
                            comic.FileHash = FileHashService.ComputeFileHash(comic.FilePath);
                            updated++;

                            if (processed % 10 == 0)
                                progress.Report($"Progress: {processed}/{comicsToHash.Count} ({processed * 100 / comicsToHash.Count}%) - {updated} updated, {skipped} skipped, {failed} failed");
                        }
                        catch (Exception ex)
                        {
                            failed++;
                            DebugLogger.LogException($"Error computing hash for {comic.Title} #{comic.IssueNumber} ({comic.FilePath})", ex);
                        }
                    }
                });

                progressWindow.UpdateProgress("\nSaving changes to database...");
                await _context.SaveChangesAsync();

                progressWindow.UpdateProgress("\n\nFile hash update complete!");
                progressWindow.UpdateProgress($"Processed: {processed}");
                progressWindow.UpdateProgress($"Updated: {updated}");
                progressWindow.UpdateProgress($"Skipped: {skipped}");
                progressWindow.UpdateProgress($"Failed: {failed}");
                progressWindow.SetComplete("File hash update complete");
            }
            catch (Exception ex)
            {
                progressWindow.UpdateProgress($"\nError: {ex.Message}");
                progressWindow.SetComplete("File hash update failed");
            }
        }
    }
}
