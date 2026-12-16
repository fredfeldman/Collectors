using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace MagazineCollector
{
    public partial class MainWindow : Window
    {
        private const int MaxCacheSize = 500;
        private const string AllPublishers = "(All Publishers)";
        private const string AllYears = "(All Years)";
        private const string AllCategories = "(All Categories)";

        private readonly MagazineContext _context;
        private AppSettings _settings;
        private int _thumbnailZoom = 100;
        private readonly bool _initialized;

        // Decoded cover thumbnails, keyed by path + decode width. UI thread only.
        private readonly Dictionary<string, ImageSource> _imageCache = new();
        private readonly Queue<string> _cacheOrder = new();
        private CancellationTokenSource? _coverLoadCts;

        private readonly DispatcherTimer _zoomDebounce;

        private enum ViewMode { AllMagazines, UniqueTitles }
        private ViewMode _currentViewMode = ViewMode.AllMagazines;
        private string? _currentTitleFilter;

        private bool _selectionMode;
        private readonly HashSet<int> _selectedMagazineIds = new();

        public MainWindow()
        {
            InitializeComponent();

            _context = new MagazineContext();
            _context.Database.EnsureCreated();
            EnsureSchemaUpdated();
            _settings = AppSettings.Load();

            DebugLogger.SetVerboseLogging(_settings.VerboseDebugLogging);

            _thumbnailZoom = Math.Clamp(_settings.ThumbnailZoomLevel, 50, 200);
            sliderZoom.Value = _thumbnailZoom;
            lblZoom.Text = $"{_thumbnailZoom}%";

            _zoomDebounce = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(250) };
            _zoomDebounce.Tick += ZoomDebounce_Tick;

            _initialized = true;

            LoadFilterOptions();
            LoadMagazines();
        }

        protected override void OnClosed(EventArgs e)
        {
            _coverLoadCts?.Cancel();
            _context.Dispose();
            base.OnClosed(e);
        }

        private void EnsureSchemaUpdated()
        {
            try
            {
                var connection = _context.Database.GetDbConnection();
                connection.Open();

                using var command = connection.CreateCommand();
                command.CommandText = "PRAGMA table_info(Magazines)";

                var existingColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        existingColumns.Add(reader.GetString(1));
                    }
                }

                var columnsToAdd = new Dictionary<string, string>
                {
                    { "FilePath", "TEXT NOT NULL DEFAULT ''" },
                    { "Category", "TEXT NOT NULL DEFAULT ''" },
                    { "Editor", "TEXT NOT NULL DEFAULT ''" },
                    { "PageCount", "INTEGER NOT NULL DEFAULT 0" },
                    { "Keywords", "TEXT NOT NULL DEFAULT ''" },
                    { "CoverPageIndex", "INTEGER NOT NULL DEFAULT 1" }
                };

                foreach (var column in columnsToAdd)
                {
                    if (!existingColumns.Contains(column.Key))
                    {
                        using var alterCommand = connection.CreateCommand();
                        alterCommand.CommandText = $"ALTER TABLE Magazines ADD COLUMN {column.Key} {column.Value}";
                        alterCommand.ExecuteNonQuery();
                        DebugLogger.Log($"Added column: {column.Key}");
                    }
                }

                connection.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating database schema: {ex.Message}",
                    "Database Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        #region Loading and display

        private void LoadMagazines()
        {
            if (_currentViewMode == ViewMode.UniqueTitles && _currentTitleFilter == null)
            {
                LoadUniqueTitles();
                return;
            }

            var query = _context.Magazines.AsQueryable();
            if (_currentTitleFilter != null)
            {
                query = query.Where(m => m.Title == _currentTitleFilter);
            }

            var magazines = query
                .OrderBy(m => m.Title)
                .ThenBy(m => m.Year)
                .ThenBy(m => m.IssueNumber)
                .ToList();

            ShowMagazines(magazines, "Your collection is empty. Add a magazine or import a folder of PDFs to get started.");
        }

        private void LoadUniqueTitles()
        {
            var uniqueTitles = _context.Magazines
                .GroupBy(m => m.Title)
                .Select(g => new
                {
                    Title = g.Key,
                    Count = g.Count(),
                    FirstMagazine = g.OrderBy(m => m.Year).ThenBy(m => m.IssueNumber).First()
                })
                .OrderBy(t => t.Title)
                .ToList();

            var tiles = uniqueTitles
                .Select(t => (TileBase)new TitleTile(t.FirstMagazine, t.Count, _thumbnailZoom))
                .ToList();

            int issueCount = uniqueTitles.Sum(t => t.Count);
            ShowTiles(tiles, $"{tiles.Count} title(s), {issueCount} issue(s)",
                "Your collection is empty. Add a magazine or import a folder of PDFs to get started.");
        }

        private void ShowMagazines(List<Magazine> magazines, string emptyMessage)
        {
            var tiles = magazines
                .Select(m => (TileBase)new MagazineTile(m, _thumbnailZoom, _selectionMode,
                    _selectedMagazineIds.Contains(m.Id), OnTileSelectionChanged))
                .ToList();

            ShowTiles(tiles, $"{tiles.Count} magazine(s)", emptyMessage);
        }

        private void ShowTiles(List<TileBase> tiles, string status, string emptyMessage)
        {
            tilesHost.ItemsSource = tiles;
            tilesScroller.ScrollToTop();
            lblStatus.Text = status;
            lblEmpty.Text = emptyMessage;
            lblEmpty.Visibility = tiles.Count == 0 ? Visibility.Visible : Visibility.Collapsed;

            LoadCoversAsync(tiles);
        }

        /// <summary>
        /// Decodes cover thumbnails on worker threads and assigns them as they arrive,
        /// so a large collection doesn't freeze the window. Any previous load is cancelled.
        /// </summary>
        private async void LoadCoversAsync(List<TileBase> tiles)
        {
            _coverLoadCts?.Cancel();
            var cts = new CancellationTokenSource();
            _coverLoadCts = cts;
            var token = cts.Token;

            double dpiScale = VisualTreeHelper.GetDpi(this).DpiScaleX;
            var pending = new List<(TileBase tile, string key, int decodeWidth)>();

            foreach (var tile in tiles)
            {
                if (string.IsNullOrEmpty(tile.CoverPath))
                    continue;

                int decodeWidth = (int)Math.Ceiling(tile.ImageWidth * dpiScale);
                string key = $"{tile.CoverPath}|{decodeWidth}";
                if (_imageCache.TryGetValue(key, out var cached))
                    tile.Cover = cached;
                else
                    pending.Add((tile, key, decodeWidth));
            }

            if (pending.Count == 0)
                return;

            try
            {
                await Task.Run(() =>
                {
                    var options = new ParallelOptions { MaxDegreeOfParallelism = 4, CancellationToken = token };
                    Parallel.ForEach(pending, options, item =>
                    {
                        var image = LoadThumbnail(item.tile.CoverPath, item.decodeWidth);
                        if (image == null)
                            return;

                        Dispatcher.InvokeAsync(() =>
                        {
                            if (token.IsCancellationRequested)
                                return;
                            AddToCache(item.key, image);
                            item.tile.Cover = image;
                        }, DispatcherPriority.Background);
                    });
                }, token);
            }
            catch (OperationCanceledException)
            {
                // A newer refresh superseded this load.
            }
        }

        private static ImageSource? LoadThumbnail(string path, int decodeWidth)
        {
            try
            {
                if (!File.Exists(path))
                    return null;

                var image = new BitmapImage();
                image.BeginInit();
                image.UriSource = new Uri(path);
                image.DecodePixelWidth = decodeWidth;
                image.CacheOption = BitmapCacheOption.OnLoad; // read fully so the file isn't locked
                image.CreateOptions = BitmapCreateOptions.IgnoreColorProfile;
                image.EndInit();
                image.Freeze();
                return image;
            }
            catch (Exception ex)
            {
                DebugLogger.LogException($"Loading cover image '{path}'", ex);
                return null;
            }
        }

        private void AddToCache(string key, ImageSource image)
        {
            if (_imageCache.ContainsKey(key))
                return;

            _imageCache[key] = image;
            _cacheOrder.Enqueue(key);
            while (_cacheOrder.Count > MaxCacheSize)
            {
                _imageCache.Remove(_cacheOrder.Dequeue());
            }
        }

        private void ClearImageCache()
        {
            _imageCache.Clear();
            _cacheOrder.Clear();
        }

        private void RemoveFromImageCache(string coverPath)
        {
            if (string.IsNullOrEmpty(coverPath))
                return;

            foreach (var key in _imageCache.Keys.Where(k => k.StartsWith(coverPath + "|", StringComparison.Ordinal)).ToList())
            {
                _imageCache.Remove(key);
            }
        }

        private void LoadFilterOptions()
        {
            var publishers = _context.Magazines
                .Where(m => !string.IsNullOrEmpty(m.Publisher))
                .Select(m => m.Publisher)
                .Distinct()
                .OrderBy(p => p)
                .ToList();
            cmbFilterPublisher.ItemsSource = publishers.Prepend(AllPublishers).ToList();
            cmbFilterPublisher.SelectedIndex = 0;

            var years = _context.Magazines
                .Where(m => m.Year > 0)
                .Select(m => m.Year)
                .Distinct()
                .OrderByDescending(y => y)
                .ToList();
            cmbFilterYear.ItemsSource = years.Select(y => y.ToString()).Prepend(AllYears).ToList();
            cmbFilterYear.SelectedIndex = 0;

            var categories = _context.Magazines
                .Where(m => !string.IsNullOrEmpty(m.Category))
                .Select(m => m.Category)
                .Distinct()
                .OrderBy(c => c)
                .ToList();
            cmbFilterCategory.ItemsSource = categories.Prepend(AllCategories).ToList();
            cmbFilterCategory.SelectedIndex = 0;
        }

        private bool HasFilters =>
            cmbFilterPublisher.SelectedIndex > 0 ||
            cmbFilterYear.SelectedIndex > 0 ||
            cmbFilterCategory.SelectedIndex > 0 ||
            !string.IsNullOrWhiteSpace(txtSearch.Text);

        private void RefreshDisplay()
        {
            if (HasFilters)
                ApplyFilters();
            else
                LoadMagazines();
        }

        private void ApplyFilters()
        {
            var query = _context.Magazines.AsQueryable();

            if (_currentTitleFilter != null)
            {
                query = query.Where(m => m.Title == _currentTitleFilter);
            }

            string searchText = txtSearch.Text.Trim().ToLower();
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                query = query.Where(m => m.Title.ToLower().Contains(searchText) ||
                                         m.Publisher.ToLower().Contains(searchText) ||
                                         m.Keywords.ToLower().Contains(searchText));
            }

            if (cmbFilterPublisher.SelectedIndex > 0)
            {
                string selectedPublisher = cmbFilterPublisher.SelectedItem?.ToString() ?? string.Empty;
                query = query.Where(m => m.Publisher == selectedPublisher);
            }

            if (cmbFilterYear.SelectedIndex > 0 &&
                int.TryParse(cmbFilterYear.SelectedItem?.ToString(), out int selectedYear))
            {
                query = query.Where(m => m.Year == selectedYear);
            }

            if (cmbFilterCategory.SelectedIndex > 0)
            {
                string selectedCategory = cmbFilterCategory.SelectedItem?.ToString() ?? string.Empty;
                query = query.Where(m => m.Category == selectedCategory);
            }

            var magazines = query
                .OrderBy(m => m.Title)
                .ThenBy(m => m.Year)
                .ThenBy(m => m.IssueNumber)
                .ToList();

            ShowMagazines(magazines, "No magazines match the selected filters.");
        }

        #endregion

        #region Tile interaction

        private static T? TileFrom<T>(object sender) where T : TileBase =>
            (sender as FrameworkElement)?.DataContext as T;

        private void MagazineTile_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (TileFrom<MagazineTile>(sender) is not { } tile)
                return;

            if (_selectionMode)
            {
                tile.IsSelected = !tile.IsSelected;
                e.Handled = true;
            }
            else if (e.ClickCount == 2)
            {
                OpenMagazineReader(tile.Magazine);
                e.Handled = true;
            }
        }

        private void TitleTile_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2 && TileFrom<TitleTile>(sender) is { } tile)
            {
                ViewTitle(tile.Title);
                e.Handled = true;
            }
        }

        private void OnTileSelectionChanged(MagazineTile tile)
        {
            if (tile.IsSelected)
                _selectedMagazineIds.Add(tile.Magazine.Id);
            else
                _selectedMagazineIds.Remove(tile.Magazine.Id);
            UpdateSelectionUI();
        }

        private void ReadMagazine_Click(object sender, RoutedEventArgs e)
        {
            if (TileFrom<MagazineTile>(sender) is { } tile)
                OpenMagazineReader(tile.Magazine);
        }

        private void OpenExternal_Click(object sender, RoutedEventArgs e)
        {
            if (TileFrom<MagazineTile>(sender) is { } tile)
                OpenMagazineExternal(tile.Magazine);
        }

        private void EditMagazine_Click(object sender, RoutedEventArgs e)
        {
            if (TileFrom<MagazineTile>(sender) is { } tile)
                EditMagazine(tile.Magazine);
        }

        private void DeleteMagazine_Click(object sender, RoutedEventArgs e)
        {
            if (TileFrom<MagazineTile>(sender) is { } tile)
                DeleteMagazine(tile.Magazine);
        }

        private void ViewTitle_Click(object sender, RoutedEventArgs e)
        {
            if (TileFrom<TitleTile>(sender) is { } tile)
                ViewTitle(tile.Title);
        }

        private void ViewTitle(string title)
        {
            _currentTitleFilter = title;
            btnBackToTitles.Visibility = Visibility.Visible;
            lblCurrentView.Text = $"Viewing: {title}";
            RefreshDisplay();
        }

        private void ClearTitleFilter()
        {
            _currentTitleFilter = null;
            btnBackToTitles.Visibility = Visibility.Collapsed;
            lblCurrentView.Text = string.Empty;
        }

        #endregion

        #region Magazine actions

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var window = new MagazineWindow { Owner = this };
            if (window.ShowDialog() == true)
            {
                _context.Magazines.Add(window.Magazine);
                _context.SaveChanges();
                LoadFilterOptions();
                RefreshDisplay();
            }
        }

        private void EditMagazine(Magazine magazine)
        {
            string oldCover = magazine.CoverImagePath;
            var window = new MagazineWindow(magazine) { Owner = this };
            if (window.ShowDialog() == true)
            {
                _context.SaveChanges();
                RemoveFromImageCache(oldCover);
                LoadFilterOptions();
                RefreshDisplay();
            }
        }

        private void OpenMagazineReader(Magazine magazine)
        {
            if (string.IsNullOrEmpty(magazine.FilePath) || !File.Exists(magazine.FilePath))
            {
                var result = MessageBox.Show(this,
                    "The PDF file could not be found. Would you like to locate it manually?",
                    "File Not Found",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result != MessageBoxResult.Yes)
                    return;

                var dialog = new OpenFileDialog
                {
                    Filter = "PDF Files|*.pdf|All Files|*.*",
                    Title = "Locate Magazine PDF"
                };

                if (dialog.ShowDialog(this) != true)
                    return;

                magazine.FilePath = dialog.FileName;
                _context.SaveChanges();
            }

            try
            {
                var viewer = new PdfViewerWindow(magazine.FilePath)
                {
                    Owner = this,
                    Title = $"{magazine.Title} #{magazine.IssueNumber}"
                };
                viewer.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Error opening PDF: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OpenMagazineExternal(Magazine magazine)
        {
            if (string.IsNullOrEmpty(magazine.FilePath) || !File.Exists(magazine.FilePath))
            {
                MessageBox.Show(this, "The PDF file could not be found.", "File Not Found",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = magazine.FilePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Error opening PDF in external viewer: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteMagazine(Magazine magazine)
        {
            var result = MessageBox.Show(this,
                $"Are you sure you want to delete {magazine.Title} #{magazine.IssueNumber}?",
                "Confirm Delete",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
                return;

            bool deletePdfFile = false;
            if (!string.IsNullOrEmpty(magazine.FilePath) && File.Exists(magazine.FilePath))
            {
                var deleteFileResult = MessageBox.Show(this,
                    $"Do you also want to delete the PDF file from disk?\n\n{magazine.FilePath}",
                    "Delete File?",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                deletePdfFile = deleteFileResult == MessageBoxResult.Yes;
            }

            RemoveFromImageCache(magazine.CoverImagePath);
            _selectedMagazineIds.Remove(magazine.Id);

            _context.Magazines.Remove(magazine);
            _context.SaveChanges();

            if (deletePdfFile)
            {
                try
                {
                    File.Delete(magazine.FilePath);
                    DebugLogger.Log($"Deleted PDF file: {magazine.FilePath}");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, $"Failed to delete PDF file:\n{ex.Message}", "Delete Error",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }

            LoadFilterOptions();
            RefreshDisplay();
        }

        #endregion

        #region Toolbar

        private void Search_Click(object sender, RoutedEventArgs e) => ApplyFilters();

        private void Search_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                ApplyFilters();
                e.Handled = true;
            }
        }

        private void ShowAll_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Clear();
            cmbFilterPublisher.SelectedIndex = 0;
            cmbFilterYear.SelectedIndex = 0;
            cmbFilterCategory.SelectedIndex = 0;
            ClearTitleFilter();
            LoadMagazines();
        }

        private void ViewMode_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!_initialized)
                return;

            _currentViewMode = cmbViewMode.SelectedIndex == 1 ? ViewMode.UniqueTitles : ViewMode.AllMagazines;
            ClearTitleFilter();
            RefreshDisplay();
        }

        private void BackToTitles_Click(object sender, RoutedEventArgs e)
        {
            ClearTitleFilter();
            RefreshDisplay();
        }

        private void Zoom_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (!_initialized)
                return;

            _thumbnailZoom = (int)Math.Round(sliderZoom.Value);
            lblZoom.Text = $"{_thumbnailZoom}%";

            // Rebuilding every tile on each slider tick is wasteful; wait for the drag to settle.
            _zoomDebounce.Stop();
            _zoomDebounce.Start();
        }

        private void ZoomDebounce_Tick(object? sender, EventArgs e)
        {
            _zoomDebounce.Stop();

            _settings.ThumbnailZoomLevel = _thumbnailZoom;
            _settings.Save();

            RefreshDisplay();
        }

        private void SelectMode_Click(object sender, RoutedEventArgs e)
        {
            SetSelectionMode(true);
            RefreshDisplay();
        }

        private void CancelSelection_Click(object sender, RoutedEventArgs e)
        {
            SetSelectionMode(false);
            RefreshDisplay();
        }

        private void SetSelectionMode(bool enabled)
        {
            _selectionMode = enabled;
            _selectedMagazineIds.Clear();

            var normal = enabled ? Visibility.Collapsed : Visibility.Visible;
            var selecting = enabled ? Visibility.Visible : Visibility.Collapsed;

            btnSelectMode.Visibility = normal;
            btnAdd.Visibility = normal;
            btnImport.Visibility = normal;

            btnBulkEdit.Visibility = selecting;
            btnCancelSelection.Visibility = selecting;
            lblSelectionCount.Visibility = selecting;

            UpdateSelectionUI();
        }

        private void BulkEdit_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedMagazineIds.Count == 0)
            {
                MessageBox.Show(this, "Please select at least one magazine to edit.", "No Selection",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var selectedMagazines = _context.Magazines
                .Where(m => _selectedMagazineIds.Contains(m.Id))
                .ToList();

            var window = new BulkEditWindow(selectedMagazines, _context) { Owner = this };
            if (window.ShowDialog() == true)
            {
                SetSelectionMode(false);
                LoadFilterOptions();
                RefreshDisplay();
            }
        }

        private void UpdateSelectionUI()
        {
            lblSelectionCount.Text = $"{_selectedMagazineIds.Count} magazine(s) selected";
            btnBulkEdit.IsEnabled = _selectedMagazineIds.Count > 0;
        }

        #endregion

        #region Import and covers

        private void Import_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFolderDialog { Title = "Select folder containing PDF magazines" };

            if (dialog.ShowDialog(this) == true)
                ImportMagazinesFromFolder(dialog.FolderName);
        }

        private void ImportMagazinesFromFolder(string folderPath)
        {
            try
            {
                var pdfFiles = Directory.GetFiles(folderPath, "*.pdf", SearchOption.AllDirectories);

                if (pdfFiles.Length == 0)
                {
                    MessageBox.Show(this, "No PDF files found in the selected folder.", "Import",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                var extractCovers = MessageBox.Show(this,
                    $"Found {pdfFiles.Length} PDF file(s).\n\n" +
                    "Would you like to automatically extract cover images?\n" +
                    "(This will take longer but create thumbnails for viewing)",
                    "Import Options",
                    MessageBoxButton.YesNoCancel,
                    MessageBoxImage.Question);

                if (extractCovers == MessageBoxResult.Cancel)
                    return;

                bool shouldExtractCovers = extractCovers == MessageBoxResult.Yes;
                string thumbnailCachePath = _settings.ThumbnailCachePath;

                // Look up existing paths once instead of querying per file.
                var existingPaths = new HashSet<string>(
                    _context.Magazines.Select(m => m.FilePath).ToList(),
                    StringComparer.OrdinalIgnoreCase);

                // PDFs are scanned and covers extracted on a worker thread; the DbContext
                // isn't thread-safe, so new rows are only collected there and saved below.
                var (imported, skipped, coversExtracted, newMagazines) = ProgressWindow.Run(this, "Importing Magazines", progress =>
                {
                    int imported = 0, skipped = 0, coversExtracted = 0;
                    var newMagazines = new List<Magazine>();

                    for (int i = 0; i < pdfFiles.Length; i++)
                    {
                        var pdfFile = pdfFiles[i];
                        string fileName = Path.GetFileNameWithoutExtension(pdfFile);
                        progress.Report(new ProgressInfo(i + 1, pdfFiles.Length, $"Importing: {fileName}"));

                        if (!existingPaths.Add(pdfFile))
                        {
                            skipped++;
                            continue;
                        }

                        var magazine = new Magazine
                        {
                            Title = fileName,
                            FilePath = pdfFile,
                            Year = DateTime.Now.Year
                        };

                        if (shouldExtractCovers)
                        {
                            progress.Report(new ProgressInfo(i + 1, pdfFiles.Length, $"Extracting cover: {fileName}"));
                            string? coverPath = PdfThumbnailExtractor.ExtractCoverImage(
                                pdfFile, thumbnailCachePath,
                                coverPageIndex: magazine.CoverPageIndex, maxWidth: 600, maxHeight: 900);

                            if (!string.IsNullOrEmpty(coverPath))
                            {
                                magazine.CoverImagePath = coverPath;
                                coversExtracted++;
                            }
                        }

                        newMagazines.Add(magazine);
                        imported++;
                    }

                    return (imported, skipped, coversExtracted, newMagazines);
                });

                SaveImported(newMagazines);

                string message = "Import complete!\n\n" +
                                 $"Imported: {imported}\n" +
                                 $"Skipped (already exists): {skipped}";
                if (shouldExtractCovers)
                    message += $"\nCovers extracted: {coversExtracted}";

                MessageBox.Show(this, message, "Import Complete", MessageBoxButton.OK, MessageBoxImage.Information);

                LoadFilterOptions();
                RefreshDisplay();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Error importing magazines: {ex.Message}", "Import Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SaveImported(List<Magazine> magazines)
        {
            if (magazines.Count == 0)
                return;

            try
            {
                _context.Magazines.AddRange(magazines);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                DebugLogger.LogException("Error saving imported magazines", ex);
                throw;
            }
        }

        private void ExtractCovers_Click(object sender, RoutedEventArgs e)
        {
            var magazinesWithoutCovers = _context.Magazines
                .Where(m => !string.IsNullOrEmpty(m.FilePath) && string.IsNullOrEmpty(m.CoverImagePath))
                .ToList();

            if (magazinesWithoutCovers.Count == 0)
            {
                MessageBox.Show(this, "All magazines already have cover images.", "Extract Covers",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var result = MessageBox.Show(this,
                $"Found {magazinesWithoutCovers.Count} magazine(s) without cover images.\n\n" +
                "Would you like to extract cover images from their PDF files?\n" +
                "This may take a few minutes.",
                "Extract Covers",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
                return;

            string thumbnailCachePath = _settings.ThumbnailCachePath;

            // Extraction runs off the UI thread; results are applied to the tracked entities afterwards.
            var jobs = magazinesWithoutCovers
                .Select(m => (m.FilePath, m.CoverPageIndex, Label: $"{m.Title} #{m.IssueNumber}"))
                .ToList();

            string?[] coverPaths = ProgressWindow.Run(this, "Extracting Covers", progress =>
            {
                var paths = new string?[jobs.Count];
                for (int i = 0; i < jobs.Count; i++)
                {
                    var job = jobs[i];
                    progress.Report(new ProgressInfo(i + 1, jobs.Count, $"Extracting: {job.Label}"));

                    if (File.Exists(job.FilePath))
                    {
                        paths[i] = PdfThumbnailExtractor.ExtractCoverImage(
                            job.FilePath, thumbnailCachePath,
                            coverPageIndex: job.CoverPageIndex, maxWidth: 600, maxHeight: 900);
                    }
                }
                return paths;
            });

            int successCount = 0;
            for (int i = 0; i < coverPaths.Length; i++)
            {
                if (!string.IsNullOrEmpty(coverPaths[i]))
                {
                    magazinesWithoutCovers[i].CoverImagePath = coverPaths[i]!;
                    successCount++;
                }
            }
            int failCount = coverPaths.Length - successCount;

            try
            {
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                DebugLogger.LogException("Error saving cover extractions", ex);
                MessageBox.Show(this, $"Error saving cover images: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }

            MessageBox.Show(this,
                "Cover extraction complete!\n\n" +
                $"Successfully extracted: {successCount}\n" +
                $"Failed: {failCount}",
                "Extraction Complete",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            ClearImageCache();
            RefreshDisplay();
        }

        #endregion

        #region Menu

        private void Preferences_Click(object sender, RoutedEventArgs e)
        {
            var window = new PreferencesWindow(_settings) { Owner = this };
            if (window.ShowDialog() == true)
            {
                _settings = AppSettings.Load();
                DebugLogger.SetVerboseLogging(_settings.VerboseDebugLogging);
            }
        }

        private void SmartImport_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(_settings.LibraryFolder))
            {
                var result = MessageBox.Show(this,
                    "Library folder is not configured.\n\n" +
                    "The Smart Import feature requires a library folder to be set up. " +
                    "Would you like to configure it now?",
                    "Library Folder Required",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result != MessageBoxResult.Yes)
                    return;

                Preferences_Click(sender, e);

                if (string.IsNullOrEmpty(_settings.LibraryFolder))
                    return;
            }

            var smartImport = new SmartImportWindow(_settings.LibraryFolder) { Owner = this };
            if (smartImport.ShowDialog() == true)
            {
                var importResult = MessageBox.Show(this,
                    "Files have been moved to your library.\n\n" +
                    "Would you like to scan the library folder now to add these magazines to your collection?",
                    "Scan Library",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (importResult == MessageBoxResult.Yes)
                    ImportMagazinesFromFolder(_settings.LibraryFolder);
            }
        }

        private void Exit_Click(object sender, RoutedEventArgs e) => Close();

        #endregion
    }
}
