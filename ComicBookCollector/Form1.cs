using Microsoft.EntityFrameworkCore;
using SkiaSharp;
using System.Reflection;

namespace ComicBookCollector
{
    public partial class Form1 : Form
    {
        private ComicBookContext _context = null!;
        private AppSettings _settings = null!;
        private GlobalAppSettings _globalSettings = null!;
        private LibraryConfig _currentLibrary = null!;
        private int _thumbnailZoom = 200; // Percentage zoom level (50-300%), default 200% for 4K displays
        private Dictionary<string, CachedImage> _imageCache = new Dictionary<string, CachedImage>();
        private const int MAX_CACHE_SIZE = 2000; // Maximum number of images to cache (large collections support)
        private const long MAX_CACHE_MEMORY_MB = 500; // Maximum memory for cache in MB
        private LinkedList<string> _cacheAccessOrder = new LinkedList<string>(); // Track access order for LRU
        private long _currentCacheMemoryBytes = 0; // Track current cache memory usage
        private CacheStatistics _cacheStats = new CacheStatistics();
        // Note: Cached images are managed with LRU eviction to handle large collections efficiently

        // Disk cache for persistent thumbnail storage (survives app restarts)
        private ThumbnailDiskCache _diskCache = null!;

        // Cache statistics tracking
        private class CacheStatistics
        {
            public int Hits { get; set; }
            public int Misses { get; set; }
            public int Evictions { get; set; }
            public double HitRate => (Hits + Misses) > 0 ? (double)Hits / (Hits + Misses) * 100 : 0;

            public void Reset()
            {
                Hits = 0;
                Misses = 0;
                Evictions = 0;
            }
        }

        // Cached image wrapper with metadata
        private class CachedImage
        {
            public Image Image { get; set; }
            public long MemorySize { get; set; }
            public LinkedListNode<string>? AccessNode { get; set; }
            public DateTime LastAccessed { get; set; }

            public CachedImage(Image image, long? preCalculatedMemorySize = null)
            {
                Image = image;
                // Use pre-calculated memory size if provided (avoids threading issues with parallel loading)
                MemorySize = preCalculatedMemorySize ?? CalculateImageMemorySize(image);
                LastAccessed = DateTime.Now;
            }

            private static long CalculateImageMemorySize(Image image)
            {
                // Estimate memory size: width * height * 4 bytes per pixel (ARGB)
                // Note: This can throw "Object is currently in use elsewhere" if called from wrong thread
                return image.Width * image.Height * 4;
            }
        }

        // View mode tracking
        private enum ViewMode { AllComics, UniqueSeries }
        private ViewMode _currentViewMode = ViewMode.AllComics;
        private string? _currentSeriesFilter = null;  // When viewing a specific series

        // Selection mode tracking
        private bool _selectionMode = false;
        private HashSet<int> _selectedComicIds = new HashSet<int>();

        // Pagination tracking
        private int _currentPage = 1;
        private int _pageSize = 24; // Default page size
        private int _totalPages = 1;
        private List<ComicBook> _allComics = new List<ComicBook>(); // Cache all comics for pagination

        // Page caching: Keep 3 pages in memory (previous, current, next) for instant navigation
        private Dictionary<int, List<Control>> _pageCache = new Dictionary<int, List<Control>>();
        private const int MAX_CACHED_PAGES = 3; // Keep previous, current, and next page cached
        private bool _isLoadingPages = false; // Prevent concurrent page loads
        private int _lastDisplayedPage = -1; // Track which page is currently visible for efficient toggling

        // True once _allComics holds the current query result (all comics, a series, or filtered results)
        private bool _comicListLoaded = false;

        // Unique-series view: issue count per series title (representative comics live in _allComics)
        private Dictionary<string, int> _seriesCounts = new Dictionary<string, int>();

        // Incremented whenever the grid is rebuilt; background prefetches from an older generation are discarded
        private int _viewGeneration = 0;
        private bool _isClosing = false;

        // Images currently assigned to a PictureBox (reference-counted). These are never evicted/disposed by the LRU.
        private readonly Dictionary<Image, int> _pinnedImages = new Dictionary<Image, int>(ReferenceEqualityComparer.Instance);

        // Shared UI resources (one instance instead of one per panel)
        private readonly Dictionary<(float Size, FontStyle Style), Font> _fonts = new Dictionary<(float, FontStyle), Font>();
        private ContextMenuStrip? _comicContextMenu;
        private ContextMenuStrip? _seriesContextMenu;
        private ToolStripMenuItem? _viewSeriesMenuItem;

        // Resize handling
        private System.Windows.Forms.Timer? _resizeTimer;
        private Size _lastSize;

        // Zoom slider debouncing
        private System.Windows.Forms.Timer? _zoomTimer;

        /// <summary>
        /// Parameterless constructor for designer support
        /// </summary>
        public Form1() : this(null!)
        {
            // This constructor is only called by the designer
            // The null! suppresses the nullable warning - it's safe because
            // InitializeComponent() doesn't use the library parameter
        }

        public Form1(LibraryConfig library)
        {
            InitializeComponent();

            // Designer-only mode: skip runtime initialization
            if (library == null)
            {
                // Set design-time defaults
                this.Text = "Comic Book Collector";
                return;
            }

            // Runtime initialization continues below
            // Start maximized
            this.WindowState = FormWindowState.Maximized;

            // Store the current library
            _currentLibrary = library;

            // Update the form title to show the library name
            this.Text = $"Comic Book Collector - {library.Name}";

            // Initialize context with library-specific database
            _context = new ComicBookContext(library.DatabasePath);
            _context.Database.EnsureCreated();
            EnsureSchemaUpdated();

            // PERFORMANCE: Update SQLite query planner statistics for better optimization
            try
            {
                _context.Database.ExecuteSqlRaw("ANALYZE");
                DebugLogger.Log("Database statistics updated (ANALYZE complete)");
            }
            catch (Exception ex)
            {
                DebugLogger.Log($"ANALYZE command failed: {ex.Message}");
            }

            // Load library-specific settings
            _settings = AppSettings.Load(library);

            // Load global settings (shared across all libraries)
            _globalSettings = GlobalAppSettings.Load();

            // Initialize disk cache in its own sub-folder. The thumbnail folder itself holds the
            // extracted cover images, which the cache's cleanup must never touch.
            _diskCache = new ThumbnailDiskCache(Path.Combine(library.ThumbnailCachePath, "DiskCache"));
            string legacyCacheDirectory = library.ThumbnailCachePath;
            Task.Run(() => ThumbnailDiskCache.DeleteLegacyEntries(legacyCacheDirectory));

            // Load zoom level from settings
            _thumbnailZoom = _settings.ThumbnailZoomLevel;
            trackBarZoom.Value = _thumbnailZoom;
            lblZoom.Text = $"Zoom: {_thumbnailZoom}%";

            // Calculate initial page size BEFORE loading comics
            CalculatePageSize();

            LoadFilterOptions();
            LoadComicBooks();

            // Set assembly version in status bar
            var version = Assembly.GetExecutingAssembly().GetName().Version;
            versionLabel.Text = $"v{version?.ToString() ?? "1.0.0.0"}";

            // Add mouse wheel event handler for page navigation
            flowLayoutPanel.MouseWheel += FlowLayoutPanel_MouseWheel;

            // Initialize resize timer for debouncing
            _resizeTimer = new System.Windows.Forms.Timer();
            _resizeTimer.Interval = 300; // 300ms delay after resize stops
            _resizeTimer.Tick += ResizeTimer_Tick;

            // Store initial size
            _lastSize = flowLayoutPanel.ClientSize;

            // Add resize event handler
            flowLayoutPanel.Resize += FlowLayoutPanel_Resize;

            // Zoom changes are applied once the slider stops moving
            _zoomTimer = new System.Windows.Forms.Timer { Interval = 250 };
            _zoomTimer.Tick += ZoomTimer_Tick;
        }

        private void Form1_KeyDown(object? sender, KeyEventArgs e)
        {
            // Handle keyboard navigation for pagination
            // Only process if we have multiple pages
            if (_totalPages <= 1) return;

            // Check if any text input control has focus (don't hijack typing)
            if (ActiveControl is TextBox || ActiveControl is ComboBox)
                return;

            switch (e.KeyCode)
            {
                case Keys.PageDown:
                    if (_currentPage < _totalPages)
                    {
                        NextPage();
                        e.Handled = true;
                    }
                    break;

                case Keys.PageUp:
                    if (_currentPage > 1)
                    {
                        PreviousPage();
                        e.Handled = true;
                    }
                    break;

                case Keys.Home:
                    if (_currentPage != 1)
                    {
                        FirstPage();
                        e.Handled = true;
                    }
                    break;

                case Keys.End:
                    if (_currentPage != _totalPages)
                    {
                        LastPage();
                        e.Handled = true;
                    }
                    break;
            }
        }

        private void FlowLayoutPanel_MouseWheel(object? sender, MouseEventArgs e)
        {
            // Only handle mouse wheel for page navigation if we have multiple pages
            if (_totalPages <= 1) return;

            // Check if we're at the top or bottom of the scroll
            // Only navigate pages when scrolled to the edge
            bool atTop = flowLayoutPanel.VerticalScroll.Value == flowLayoutPanel.VerticalScroll.Minimum;
            bool atBottom = flowLayoutPanel.VerticalScroll.Value >= flowLayoutPanel.VerticalScroll.Maximum - flowLayoutPanel.ClientSize.Height;

            // Mouse wheel up (positive delta) when at top = previous page
            if (e.Delta > 0 && atTop && _currentPage > 1)
            {
                PreviousPage();
                // Mark event as handled to prevent zoom trackbar from responding
                ((HandledMouseEventArgs)e).Handled = true;
            }
            // Mouse wheel down (negative delta) when at bottom = next page
            else if (e.Delta < 0 && atBottom && _currentPage < _totalPages)
            {
                NextPage();
                // Mark event as handled to prevent zoom trackbar from responding
                ((HandledMouseEventArgs)e).Handled = true;
            }
        }

        private void FlowLayoutPanel_Resize(object? sender, EventArgs e)
        {
            // Check if size actually changed significantly
            if (Math.Abs(flowLayoutPanel.ClientSize.Width - _lastSize.Width) < 50 &&
                Math.Abs(flowLayoutPanel.ClientSize.Height - _lastSize.Height) < 50)
            {
                return; // Ignore small size changes
            }

            // Stop and restart the timer on each resize event (debouncing)
            _resizeTimer?.Stop();
            _resizeTimer?.Start();
        }

        private void ResizeTimer_Tick(object? sender, EventArgs e)
        {
            // Stop the timer - resize has finished
            _resizeTimer?.Stop();

            // Update stored size
            _lastSize = flowLayoutPanel.ClientSize;

            // Only recalculate if we have comics loaded
            if (_allComics.Count == 0 && _currentViewMode == ViewMode.AllComics)
                return;

            DebugLogger.Log($"Resize detected: {_lastSize.Width}x{_lastSize.Height}");

            // Calculate new page size
            int oldPageSize = _pageSize;
            CalculatePageSize();

            // If page size changed significantly, refresh the display
            if (Math.Abs(_pageSize - oldPageSize) > 2) // Allow small tolerance
            {
                DebugLogger.Log($"Page size changed from {oldPageSize} to {_pageSize}, refreshing display");

                // Try to maintain viewing position by adjusting page number
                // Calculate which comic index the user is currently viewing (first comic on page)
                int currentFirstComicIndex = (_currentPage - 1) * oldPageSize;

                // Calculate which page that comic will be on with new page size
                int newPage = (currentFirstComicIndex / _pageSize) + 1;
                _currentPage = Math.Max(1, newPage);

                // Refresh the display with new page size
                LoadComicBooks();
            }
        }

        private void CalculatePageSize()
        {
            // Calculate how many thumbnails fit on screen based on zoom level
            int baseWidth = 180;
            int baseHeight = 280;

            int thumbnailWidth = (int)(baseWidth * _thumbnailZoom / 100.0) + 20; // Add margin
            int thumbnailHeight = (int)(baseHeight * _thumbnailZoom / 100.0) + 20; // Add margin

            // Get available space in flow layout panel
            int availableWidth = flowLayoutPanel.ClientSize.Width - 40; // Subtract padding
            int availableHeight = flowLayoutPanel.ClientSize.Height - 40;

            // Calculate how many fit per row and column
            int itemsPerRow = Math.Max(1, availableWidth / thumbnailWidth);
            int rowsPerPage = Math.Max(1, availableHeight / thumbnailHeight);

            // Calculate page size (ensure minimum of 12, maximum of 200)
            _pageSize = Math.Clamp(itemsPerRow * rowsPerPage, 12, 200);

            DebugLogger.Log($"Calculated page size: {_pageSize} ({itemsPerRow} per row × {rowsPerPage} rows) at {_thumbnailZoom}% zoom");
        }

        // ===== Grid helpers =====

        private (int Width, int Height) GetThumbnailSize() =>
            ((int)(160 * _thumbnailZoom / 100.0), (int)(220 * _thumbnailZoom / 100.0));

        private static string GetThumbnailCacheKey(string coverPath, int width, int height) =>
            $"{coverPath}_{width}x{height}";

        // The unique-series grid shows one representative comic per series
        private bool IsUniqueSeriesGrid => _currentViewMode == ViewMode.UniqueSeries && _currentSeriesFilter == null;

        private List<ComicBook> GetPageComics(int pageNumber)
        {
            int skip = (pageNumber - 1) * _pageSize;
            if (skip < 0 || skip >= _allComics.Count)
                return new List<ComicBook>();
            return _allComics.GetRange(skip, Math.Min(_pageSize, _allComics.Count - skip));
        }

        // Fonts are shared by all panels (they are not disposed with the labels that use them)
        private Font GetFont(float size, FontStyle style)
        {
            if (!_fonts.TryGetValue((size, style), out var font))
            {
                font = new Font("Segoe UI", size, style);
                _fonts[(size, style)] = font;
            }
            return font;
        }

        /// <summary>
        /// Removes and disposes every control in the grid and drops the page cache
        /// (all page-cache controls live in the grid). Disposing a panel unpins its thumbnail.
        /// </summary>
        private void ClearFlowPanel()
        {
            flowLayoutPanel.SuspendLayout();
            try
            {
                var controls = flowLayoutPanel.Controls.Cast<Control>().ToList();
                flowLayoutPanel.Controls.Clear();
                foreach (var control in controls)
                {
                    control.Dispose();
                }
            }
            finally
            {
                flowLayoutPanel.ResumeLayout(false);
            }

            foreach (var pageControls in _pageCache.Values)
            {
                foreach (var control in pageControls)
                {
                    if (!control.IsDisposed)
                        control.Dispose();
                }
            }

            _pageCache.Clear();
            _lastDisplayedPage = -1;
        }

        // ===== Thumbnail memory cache =====

        private void AssignThumbnail(PictureBox pictureBox, Image image)
        {
            pictureBox.Image = image;
            _pinnedImages[image] = _pinnedImages.TryGetValue(image, out int count) ? count + 1 : 1;
            pictureBox.Disposed += (s, e) => UnpinImage(image);
        }

        private void UnpinImage(Image image)
        {
            if (_pinnedImages.TryGetValue(image, out int count))
            {
                if (count <= 1)
                    _pinnedImages.Remove(image);
                else
                    _pinnedImages[image] = count - 1;
            }
        }

        /// <summary>
        /// Returns the thumbnail for a cover from the memory cache, creating it if needed. UI thread only.
        /// </summary>
        private Image? GetOrCreateThumbnail(string coverPath, int width, int height)
        {
            string cacheKey = GetThumbnailCacheKey(coverPath, width, height);

            if (_imageCache.TryGetValue(cacheKey, out var cachedWrapper))
            {
                _cacheStats.Hits++;
                UpdateCacheAccessOrder(cachedWrapper);
                return cachedWrapper.Image;
            }

            _cacheStats.Misses++;

            if (!File.Exists(coverPath))
                return null;

            using var _ = PerformanceProfiler.Instance.Profile("Image.CreateThumbnail");
            var image = CreateThumbnailOptimized(coverPath, width, height);
            return image == null ? null : AddToMemoryCache(cacheKey, image);
        }

        /// <summary>
        /// Adds a thumbnail to the memory cache and returns the image to use. If the key is already
        /// cached, the new image is disposed and the cached one is returned. UI thread only.
        /// </summary>
        private Image AddToMemoryCache(string cacheKey, Image image)
        {
            if (_imageCache.TryGetValue(cacheKey, out var existing))
            {
                if (!ReferenceEquals(existing.Image, image))
                    image.Dispose();
                return existing.Image;
            }

            var cachedWrapper = new CachedImage(image);
            EvictCacheIfNeeded(cachedWrapper.MemorySize);

            cachedWrapper.AccessNode = _cacheAccessOrder.AddLast(cacheKey);
            _imageCache[cacheKey] = cachedWrapper;
            _currentCacheMemoryBytes += cachedWrapper.MemorySize;
            return image;
        }

        // UI thread: which covers on these comics are not yet in the memory cache
        private List<(string Path, string Key)> GetMissingThumbnails(IEnumerable<ComicBook> comics, int width, int height)
        {
            var missing = new List<(string Path, string Key)>();
            var seen = new HashSet<string>();

            foreach (var comic in comics)
            {
                if (string.IsNullOrEmpty(comic.CoverImagePath))
                    continue;

                string cacheKey = GetThumbnailCacheKey(comic.CoverImagePath, width, height);
                if (!_imageCache.ContainsKey(cacheKey) && seen.Add(cacheKey))
                {
                    missing.Add((comic.CoverImagePath, cacheKey));
                }
            }

            return missing;
        }

        // Thread-safe: only touches the file system and the (thread-safe) disk cache
        private List<(string Key, Image Image)> LoadThumbnails(List<(string Path, string Key)> items, int width, int height)
        {
            using var _ = PerformanceProfiler.Instance.Profile("Page.PreloadThumbnails");

            var loaded = new System.Collections.Concurrent.ConcurrentBag<(string Key, Image Image)>();

            Parallel.ForEach(items, new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount }, item =>
            {
                try
                {
                    if (!File.Exists(item.Path))
                        return;

                    var thumbnail = CreateThumbnailOptimized(item.Path, width, height);
                    if (thumbnail != null)
                    {
                        loaded.Add((item.Key, thumbnail));
                    }
                }
                catch (Exception ex)
                {
                    DebugLogger.LogException($"Error pre-loading thumbnail for {item.Path}", ex);
                }
            });

            return loaded.ToList();
        }

        private void AddThumbnailsToCache(List<(string Key, Image Image)> loaded)
        {
            foreach (var (cacheKey, image) in loaded)
            {
                AddToMemoryCache(cacheKey, image);
            }

            if (loaded.Count > 0 && _globalSettings.VerboseDebugLogging)
            {
                DebugLogger.Log($"Pre-loaded {loaded.Count} thumbnails");
            }
        }

        // ===== Page cache =====

        // Page caching methods for instant navigation
        private void CachePage(int pageNumber)
        {
            using var _ = PerformanceProfiler.Instance.Profile("Page.CachePage");

            if (pageNumber < 1 || pageNumber > _totalPages || _pageCache.ContainsKey(pageNumber))
                return;

            var pageComics = GetPageComics(pageNumber);
            var (pictureWidth, pictureHeight) = GetThumbnailSize();

            // Load any thumbnails not already prefetched (in parallel)
            var missing = GetMissingThumbnails(pageComics, pictureWidth, pictureHeight);
            if (missing.Count > 0)
            {
                AddThumbnailsToCache(LoadThumbnails(missing, pictureWidth, pictureHeight));
            }

            // Now create UI controls (thumbnails are already cached)
            var controls = new List<Control>(pageComics.Count);
            int index = (pageNumber - 1) * _pageSize + 1;
            bool seriesGrid = IsUniqueSeriesGrid;

            foreach (var comic in pageComics)
            {
                try
                {
                    var panel = seriesGrid
                        ? CreateSeriesPanel(comic, _seriesCounts.TryGetValue(comic.Title, out int count) ? count : 1, index)
                        : CreateComicPanel(comic, index);
                    controls.Add(panel);
                }
                catch (Exception ex)
                {
                    DebugLogger.LogException($"Failed to create panel for #{index}: {comic.Title}", ex);
                }
                index++;
            }

            _pageCache[pageNumber] = controls;

            // VISIBILITY OPTIMIZATION: Add controls to FlowLayoutPanel immediately but hidden
            // This allows us to toggle visibility instead of Clear/AddRange later
            flowLayoutPanel.SuspendLayout();
            try
            {
                foreach (var control in controls)
                {
                    control.Visible = false; // Hidden by default
                    flowLayoutPanel.Controls.Add(control);
                }
            }
            finally
            {
                flowLayoutPanel.ResumeLayout(false); // Don't perform layout yet
            }

            DebugLogger.Log($"Cached page {pageNumber} with {controls.Count} controls");

            // Keep the window around the page the user is on (not around the page just cached)
            CleanupPageCache(_currentPage);
        }

        private void CleanupPageCache(int currentPage)
        {
            // Keep only pages within the 3-page window: previous, current, next
            var pagesToRemove = _pageCache.Keys.Where(p => Math.Abs(p - currentPage) > 1).ToList();

            foreach (var page in pagesToRemove)
            {
                DebugLogger.Log($"Disposing cached page {page}");

                flowLayoutPanel.SuspendLayout();
                try
                {
                    foreach (var control in _pageCache[page])
                    {
                        flowLayoutPanel.Controls.Remove(control);
                        control.Dispose(); // Disposing the PictureBox unpins its thumbnail
                    }
                }
                finally
                {
                    flowLayoutPanel.ResumeLayout(false);
                }

                _pageCache.Remove(page);
                if (_lastDisplayedPage == page)
                {
                    _lastDisplayedPage = -1;
                }
            }
        }

        private void ShowCachedPage(int pageNumber)
        {
            using var _ = PerformanceProfiler.Instance.Profile("Page.ShowCachedPage");

            if (pageNumber < 1 || pageNumber > _totalPages)
                return;

            // First, ensure the page is cached (do this BEFORE suspending layout)
            if (!_pageCache.ContainsKey(pageNumber))
            {
                CachePage(pageNumber);
            }

            if (!_pageCache.TryGetValue(pageNumber, out var controls))
            {
                DebugLogger.Log($"Warning: Page {pageNumber} not in cache after CachePage call");
                return;
            }

            flowLayoutPanel.SuspendLayout();

            try
            {
                using var __ = PerformanceProfiler.Instance.Profile("Page.ToggleVisibility");

                // OPTIMIZED: Use visibility toggling instead of Clear/AddRange
                if (_lastDisplayedPage != pageNumber)
                {
                    // Hide controls from previous page
                    if (_lastDisplayedPage > 0 && _pageCache.TryGetValue(_lastDisplayedPage, out var oldControls))
                    {
                        foreach (var control in oldControls)
                        {
                            control.Visible = false;
                        }
                    }

                    // Show controls from current page
                    foreach (var control in controls)
                    {
                        control.Visible = true;
                    }

                    _lastDisplayedPage = pageNumber;
                }
            }
            finally
            {
                flowLayoutPanel.ResumeLayout(true);
            }

            PrefetchAdjacentPages();
        }

        /// <summary>
        /// Decodes thumbnails for the pages next to the current one on a worker thread, then builds
        /// their (hidden) controls on the UI thread. Results from an outdated view are discarded.
        /// </summary>
        private async void PrefetchAdjacentPages()
        {
            if (_isLoadingPages || _isClosing || !IsHandleCreated || IsDisposed)
                return;

            _isLoadingPages = true;
            int generation = _viewGeneration;
            int startPage = _currentPage;

            try
            {
                var (pictureWidth, pictureHeight) = GetThumbnailSize();

                foreach (int page in new[] { startPage + 1, startPage - 1 })
                {
                    if (page < 1 || page > _totalPages || _pageCache.ContainsKey(page))
                        continue;

                    var missing = GetMissingThumbnails(GetPageComics(page), pictureWidth, pictureHeight);
                    if (missing.Count > 0)
                    {
                        var loaded = await Task.Run(() => LoadThumbnails(missing, pictureWidth, pictureHeight));

                        if (generation != _viewGeneration || _isClosing || IsDisposed)
                        {
                            foreach (var (_, image) in loaded)
                                image.Dispose();
                            return;
                        }

                        AddThumbnailsToCache(loaded);
                    }

                    // Build controls only if the page is still next to where the user is
                    if (Math.Abs(page - _currentPage) <= 1 && !_pageCache.ContainsKey(page))
                    {
                        CachePage(page);
                    }
                }
            }
            catch (Exception ex)
            {
                DebugLogger.LogException("Prefetching adjacent pages", ex);
            }
            finally
            {
                _isLoadingPages = false;
            }

            // The user may have moved on (or the grid was rebuilt) while we were busy: prefetch around the new page
            if (!_isClosing && !IsDisposed && (generation != _viewGeneration || _currentPage != startPage))
            {
                PrefetchAdjacentPages();
            }
        }

        // ===== Thumbnail generation (thread-safe) =====

        /// <summary>
        /// Returns a self-contained thumbnail: from the disk cache when possible, otherwise decoded,
        /// resized and written to the disk cache. Safe to call from any thread.
        /// </summary>
        private Image? CreateThumbnailOptimized(string imagePath, int targetWidth, int targetHeight)
        {
            try
            {
                // Try disk cache first (fastest path - no image processing needed)
                var cachedImage = _diskCache.TryGetFromCache(imagePath, targetWidth, targetHeight);
                if (cachedImage != null)
                {
                    return cachedImage;
                }

                using var resized = GenerateThumbnailBitmap(imagePath, targetWidth, targetHeight);
                return resized == null ? null : ImageHelpers.ToGdiBitmap(resized);
            }
            catch (Exception ex)
            {
                DebugLogger.LogException($"Error creating optimized thumbnail from {imagePath}", ex);
                return null;
            }
        }

        /// <summary>
        /// Decodes (with native downscaling), resizes, and saves the thumbnail to the disk cache as JPEG.
        /// Thread-safe. The caller disposes the returned bitmap.
        /// </summary>
        private SKBitmap? GenerateThumbnailBitmap(string imagePath, int targetWidth, int targetHeight)
        {
            var resized = ImageHelpers.DecodeScaledToFit(imagePath, targetWidth, targetHeight);
            if (resized == null)
                return null;

            // JPEG has no alpha channel: flatten onto white so transparent covers do not turn black
            var info = new SKImageInfo(resized.Width, resized.Height, SKColorType.Bgra8888, SKAlphaType.Premul);
            using (var surface = SKSurface.Create(info))
            {
                surface.Canvas.Clear(SKColors.White);
                surface.Canvas.DrawBitmap(resized, 0, 0);

                using var skImage = surface.Snapshot();
                using var data = skImage.Encode(SKEncodedImageFormat.Jpeg, 90);
                if (data != null)
                {
                    _diskCache.SaveToCache(imagePath, targetWidth, targetHeight, data.ToArray());
                }
            }

            return resized;
        }

        private void EnsureSchemaUpdated()
        {
            try
            {
                var connection = _context.Database.GetDbConnection();
                connection.Open();

                // Check existing columns
                using var command = connection.CreateCommand();
                command.CommandText = "PRAGMA table_info(ComicBooks)";

                var existingColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        existingColumns.Add(reader.GetString(1));
                    }
                }

                // Add missing columns
                var columnsToAdd = new Dictionary<string, string>
                {
                    { "FilePath", "TEXT NOT NULL DEFAULT ''" },
                    { "ComicVineId", "INTEGER NULL" },
                    { "Description", "TEXT NOT NULL DEFAULT ''" },
                    { "Writer", "TEXT NOT NULL DEFAULT ''" },
                    { "Artist", "TEXT NOT NULL DEFAULT ''" },
                    { "CoverDate", "TEXT NOT NULL DEFAULT ''" },
                    { "IssueName", "TEXT NOT NULL DEFAULT ''" },
                    { "SeriesName", "TEXT NOT NULL DEFAULT ''" },
                    { "VolumeId", "INTEGER NULL" },
                    { "Credits", "TEXT NOT NULL DEFAULT ''" },
                    { "CoverImageUrl", "TEXT NOT NULL DEFAULT ''" },
                    { "FileHash", "TEXT NOT NULL DEFAULT ''" },
                    { "FileSize", "INTEGER NOT NULL DEFAULT 0" }
                };

                foreach (var column in columnsToAdd)
                {
                    if (!existingColumns.Contains(column.Key))
                    {
                        using var alterCommand = connection.CreateCommand();
                        alterCommand.CommandText = $"ALTER TABLE ComicBooks ADD COLUMN {column.Key} {column.Value}";
                        alterCommand.ExecuteNonQuery();
                        DebugLogger.Log($"Added column: {column.Key}");
                    }
                }

                // PERFORMANCE OPTIMIZATION: Create indexes if they don't exist
                EnsureIndexesExist(connection);

                connection.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating database schema: {ex.Message}", 
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void EnsureIndexesExist(System.Data.Common.DbConnection connection)
        {
            // Check existing indexes
            var existingIndexes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using (var command = connection.CreateCommand())
            {
                command.CommandText = "SELECT name FROM sqlite_master WHERE type='index' AND tbl_name='ComicBooks'";
                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    existingIndexes.Add(reader.GetString(0));
                }
            }

            // Create performance-critical indexes
            var indexesToCreate = new Dictionary<string, string>
            {
                { "IX_ComicBooks_Title", "CREATE INDEX IF NOT EXISTS IX_ComicBooks_Title ON ComicBooks(Title)" },
                { "IX_ComicBooks_Title_IssueNumber", "CREATE INDEX IF NOT EXISTS IX_ComicBooks_Title_IssueNumber ON ComicBooks(Title, IssueNumber)" },
                { "IX_ComicBooks_Publisher", "CREATE INDEX IF NOT EXISTS IX_ComicBooks_Publisher ON ComicBooks(Publisher)" },
                { "IX_ComicBooks_Year", "CREATE INDEX IF NOT EXISTS IX_ComicBooks_Year ON ComicBooks(Year)" },
                { "IX_ComicBooks_Condition", "CREATE INDEX IF NOT EXISTS IX_ComicBooks_Condition ON ComicBooks(Condition)" }
            };

            foreach (var index in indexesToCreate)
            {
                if (!existingIndexes.Contains(index.Key))
                {
                    using var indexCommand = connection.CreateCommand();
                    indexCommand.CommandText = index.Value;
                    indexCommand.ExecuteNonQuery();
                    DebugLogger.Log($"Created index: {index.Key}");
                }
            }
        }

        /// <summary>
        /// Rebuilds the grid for the current page. The comic list is only queried when it is stale
        /// (_comicListLoaded == false); paging, resizing and zooming reuse the list already in memory.
        /// Every view (all comics, one series, filter results, unique series) is paginated.
        /// </summary>
        private void LoadComicBooks()
        {
            using var _ = PerformanceProfiler.Instance.Profile("Database.LoadComicBooks");

            // Dispose the old grid (and page cache) before building a new one
            ClearFlowPanel();
            _viewGeneration++;

            if (!_comicListLoaded)
            {
                statusLabel.Text = IsUniqueSeriesGrid ? "Loading series..." : "Loading comics...";
                statusLabel.GetCurrentParent()?.Refresh();

                if (IsUniqueSeriesGrid)
                {
                    LoadUniqueSeriesList();
                }
                else
                {
                    _seriesCounts.Clear();
                    _allComics = QueryComicsForGrid();
                }

                _comicListLoaded = true;
            }

            CalculatePageSize();
            _totalPages = Math.Max(1, (int)Math.Ceiling((double)_allComics.Count / _pageSize));
            _currentPage = Math.Clamp(_currentPage, 1, _totalPages);

            if (_allComics.Count == 0 && HasUiFilters)
            {
                flowLayoutPanel.Controls.Add(new Label
                {
                    Text = "No comics match the selected filters.",
                    Font = GetFont(12, FontStyle.Italic),
                    ForeColor = Color.Gray,
                    AutoSize = true,
                    Margin = new Padding(20)
                });
            }
            else
            {
                ShowCachedPage(_currentPage);
            }

            UpdatePaginationUI();
            DebugLogger.Log($"Pagination: Page {_currentPage} of {_totalPages}, Page Size: {_pageSize}, Items: {_allComics.Count}");
        }

        /// <summary>
        /// Forces the comic list to be re-queried (after the database changed), keeping the current page.
        /// </summary>
        private void ReloadComicList()
        {
            _comicListLoaded = false;
            LoadComicBooks();
        }

        private bool HasUiFilters =>
            cmbFilterPublisher.SelectedIndex > 0 ||
            cmbFilterYear.SelectedIndex > 0 ||
            cmbFilterCondition.SelectedIndex > 0 ||
            !string.IsNullOrWhiteSpace(txtSearch.Text);

        private static string EscapeLikePattern(string text) =>
            text.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");

        /// <summary>
        /// Applies the search box and filter combo boxes to a query.
        /// </summary>
        private IQueryable<ComicBook> ApplyUiFilters(IQueryable<ComicBook> query)
        {
            // SQLite LIKE is case-insensitive for ASCII, so no per-row lower() calls are needed
            string searchText = txtSearch.Text.Trim();
            if (searchText.Length > 0)
            {
                string pattern = "%" + EscapeLikePattern(searchText) + "%";
                query = query.Where(c => EF.Functions.Like(c.Title, pattern, "\\") ||
                                         EF.Functions.Like(c.Publisher, pattern, "\\"));
            }

            if (cmbFilterPublisher.SelectedIndex > 0)
            {
                string selectedPublisher = cmbFilterPublisher.SelectedItem?.ToString() ?? string.Empty;
                query = query.Where(c => c.Publisher == selectedPublisher);
            }

            if (cmbFilterYear.SelectedIndex > 0 &&
                int.TryParse(cmbFilterYear.SelectedItem?.ToString(), out int selectedYear))
            {
                query = query.Where(c => c.Year == selectedYear);
            }

            if (cmbFilterCondition.SelectedIndex > 0)
            {
                string selectedCondition = cmbFilterCondition.SelectedItem?.ToString() ?? string.Empty;
                query = query.Where(c => c.Condition == selectedCondition);
            }

            return query;
        }

        /// <summary>
        /// Comics for the paginated grid: the current series (if any) plus the UI filters.
        /// </summary>
        private List<ComicBook> QueryComicsForGrid()
        {
            using var _ = PerformanceProfiler.Instance.Profile("Database.QueryAllComics");

            IQueryable<ComicBook> query = _context.ComicBooks.AsNoTracking();

            if (_currentSeriesFilter != null)
            {
                string seriesTitle = _currentSeriesFilter;
                query = query.Where(c => c.Title == seriesTitle);
            }

            return ApplyUiFilters(query)
                .OrderBy(c => c.Title)
                .ThenBy(c => c.IssueNumber)
                .ToList();
        }

        /// <summary>
        /// Unique-series view: one representative comic (lowest issue) per title, plus issue counts.
        /// </summary>
        private void LoadUniqueSeriesList()
        {
            using var _ = PerformanceProfiler.Instance.Profile("Database.LoadUniqueSeries");

            var rows = ApplyUiFilters(_context.ComicBooks.AsNoTracking())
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

            var firstComics = _context.ComicBooks
                .AsNoTracking()
                .Where(c => firstIds.Contains(c.Id))
                .ToDictionary(c => c.Id);

            _allComics = firstIds
                .Where(firstComics.ContainsKey)
                .Select(id => firstComics[id])
                .ToList();
            _seriesCounts = counts;
        }

        private void UpdatePaginationUI()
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
            {
                rangeInfo += $" | Total Comics: {_seriesCounts.Values.Sum()}";
            }
            else if (_currentSeriesFilter != null)
            {
                rangeInfo = $"Series: {_currentSeriesFilter} | {rangeInfo}";
            }

            lblPageInfo.Text = pageInfo;
            statusLabel.Text = $"{pageInfo} | {rangeInfo}";

            btnFirstPage.Enabled = _currentPage > 1;
            btnPrevPage.Enabled = _currentPage > 1;
            btnNextPage.Enabled = _currentPage < _totalPages;
            btnLastPage.Enabled = _currentPage < _totalPages;
        }

        private void LoadFilterOptions()
        {
            // OPTIMIZED: Load all filter data in a single query to reduce database round-trips
            var allComics = _context.ComicBooks
                .AsNoTracking()
                .Select(c => new { c.Publisher, c.Year, c.Condition })
                .ToList();

            // Load Publishers
            cmbFilterPublisher.Items.Clear();
            cmbFilterPublisher.Items.Add("(All Publishers)");
            var publishers = allComics
                .Where(c => !string.IsNullOrEmpty(c.Publisher))
                .Select(c => c.Publisher)
                .Distinct()
                .OrderBy(p => p)
                .ToList();
            foreach (var publisher in publishers)
            {
                cmbFilterPublisher.Items.Add(publisher);
            }
            cmbFilterPublisher.SelectedIndex = 0;

            // Load Years
            cmbFilterYear.Items.Clear();
            cmbFilterYear.Items.Add("(All Years)");
            var years = allComics
                .Where(c => c.Year > 0)
                .Select(c => c.Year)
                .Distinct()
                .OrderByDescending(y => y)
                .ToList();
            foreach (var year in years)
            {
                cmbFilterYear.Items.Add(year.ToString());
            }
            cmbFilterYear.SelectedIndex = 0;

            // Load Conditions
            cmbFilterCondition.Items.Clear();
            cmbFilterCondition.Items.Add("(All Conditions)");
            var conditions = allComics
                .Where(c => !string.IsNullOrEmpty(c.Condition))
                .Select(c => c.Condition)
                .Distinct()
                .OrderBy(c => c)
                .ToList();
            foreach (var condition in conditions)
            {
                cmbFilterCondition.Items.Add(condition);
            }
            cmbFilterCondition.SelectedIndex = 0;
        }

        private sealed record SeriesInfo(string Title, int Count);

        private static T? FindPanelTag<T>(Control? control) where T : class
        {
            while (control != null)
            {
                if (control.Tag is T tag)
                    return tag;
                control = control.Parent;
            }
            return null;
        }

        // One context menu shared by every comic panel; the clicked panel is found via SourceControl
        private ContextMenuStrip GetComicContextMenu()
        {
            if (_comicContextMenu != null)
                return _comicContextMenu;

            var menu = new ContextMenuStrip();

            void AddItem(string text, Action<ComicBook> action)
            {
                var item = new ToolStripMenuItem(text);
                item.Click += (s, e) =>
                {
                    var comic = FindPanelTag<ComicBook>(menu.SourceControl);
                    if (comic != null)
                        action(comic);
                };
                menu.Items.Add(item);
            }

            AddItem("Read Comic", OpenComicReader);
            AddItem("View Metadata", ShowMetadata);
            menu.Items.Add(new ToolStripSeparator());
            AddItem("Edit", EditComicBook);
            AddItem("Delete", DeleteComicBook);

            _comicContextMenu = menu;
            return menu;
        }

        // One context menu shared by every series panel
        private ContextMenuStrip GetSeriesContextMenu()
        {
            if (_seriesContextMenu != null)
                return _seriesContextMenu;

            var menu = new ContextMenuStrip();

            _viewSeriesMenuItem = new ToolStripMenuItem("View Series");
            _viewSeriesMenuItem.Click += (s, e) =>
            {
                var series = FindPanelTag<SeriesInfo>(menu.SourceControl);
                if (series != null)
                    ViewSeries(series.Title);
            };
            menu.Items.Add(_viewSeriesMenuItem);

            var findMissingItem = new ToolStripMenuItem("Find Missing Issues");
            findMissingItem.Click += async (s, e) =>
            {
                var series = FindPanelTag<SeriesInfo>(menu.SourceControl);
                if (series != null)
                    await FindMissingIssuesAsync(series.Title);
            };
            menu.Items.Add(findMissingItem);

            menu.Opening += (s, e) =>
            {
                var series = FindPanelTag<SeriesInfo>(menu.SourceControl);
                if (series == null)
                {
                    e.Cancel = true;
                    return;
                }
                _viewSeriesMenuItem.Text = $"View Series ({series.Count} issues)";
            };

            _seriesContextMenu = menu;
            return menu;
        }

        /// <summary>
        /// Builds the common panel layout (cover, caption, index badge) shared by comic and series panels.
        /// </summary>
        private Panel CreatePanelShell(ComicBook comic, int index, string caption, bool seriesStyle,
            out PictureBox pictureBox, out Label label)
        {
            int panelWidth = (int)(180 * _thumbnailZoom / 100.0);
            int panelHeight = (int)(280 * _thumbnailZoom / 100.0);
            var (pictureWidth, pictureHeight) = GetThumbnailSize();

            var panel = new Panel
            {
                Width = panelWidth,
                Height = panelHeight,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(10)
            };

            if (seriesStyle)
            {
                panel.BackColor = Color.FromArgb(250, 250, 255); // Slight blue tint to distinguish series view
            }

            pictureBox = new PictureBox
            {
                Width = pictureWidth,
                Height = pictureHeight,
                Location = new Point(10, 10),
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.FixedSingle
            };

            SetPanelCover(pictureBox, comic, pictureWidth, pictureHeight, index, showPlaceholderText: !seriesStyle);

            int labelY = pictureHeight + 15;
            int fontSize = Math.Max(7, (int)(9 * _thumbnailZoom / 100.0));

            label = new Label
            {
                Text = caption,
                Location = new Point(5, labelY),
                Width = panelWidth - 10,
                Height = panelHeight - labelY - 5,
                TextAlign = ContentAlignment.TopCenter,
                Font = GetFont(fontSize, FontStyle.Bold)
            };

            // Add index number label overlay on thumbnail
            if (index > 0)
            {
                int indexFontSize = Math.Max(8, (int)(10 * _thumbnailZoom / 100.0));
                var indexLabel = new Label
                {
                    Text = index.ToString(),
                    Location = new Point(12, 12),
                    AutoSize = true,
                    BackColor = Color.FromArgb(200, 0, 0, 0),
                    ForeColor = Color.White,
                    Font = GetFont(indexFontSize, FontStyle.Bold),
                    Padding = new Padding(4, 2, 4, 2),
                    TextAlign = ContentAlignment.MiddleCenter
                };
                panel.Controls.Add(indexLabel);
                indexLabel.BringToFront();
            }

            panel.Controls.Add(pictureBox);
            panel.Controls.Add(label);
            panel.Cursor = Cursors.Hand;

            return panel;
        }

        private void SetPanelCover(PictureBox pictureBox, ComicBook comic, int pictureWidth, int pictureHeight, int index, bool showPlaceholderText)
        {
            if (!string.IsNullOrEmpty(comic.CoverImagePath))
            {
                using var _ = PerformanceProfiler.Instance.Profile("Image.LoadCoverImage");

                try
                {
                    var image = GetOrCreateThumbnail(comic.CoverImagePath, pictureWidth, pictureHeight);
                    if (image != null)
                    {
                        AssignThumbnail(pictureBox, image);
                        return;
                    }
                }
                catch (Exception ex)
                {
                    DebugLogger.LogException($"Loading cover image for '{comic.Title} #{comic.IssueNumber}' (#{index})", ex);
                }
            }

            pictureBox.BackColor = Color.LightGray;

            if (!showPlaceholderText)
                return;

            // Only touch the file system on the (rare) failure path
            bool coverMissing = string.IsNullOrEmpty(comic.CoverImagePath) || !File.Exists(comic.CoverImagePath);

            if (coverMissing)
            {
                if (_globalSettings.VerboseDebugLogging)
                {
                    DebugLogger.Log(string.IsNullOrEmpty(comic.CoverImagePath)
                        ? $"No cover path for: {comic.Title} #{comic.IssueNumber}"
                        : $"Cover file not found: {comic.CoverImagePath}");
                }

                pictureBox.Controls.Add(new Label
                {
                    Text = "No\nImage",
                    TextAlign = ContentAlignment.MiddleCenter,
                    Dock = DockStyle.Fill,
                    ForeColor = Color.Gray,
                    Font = GetFont(10, FontStyle.Bold)
                });
            }
            else
            {
                DebugLogger.Log($"WARNING: Failed to load image for #{index}: {comic.Title} #{comic.IssueNumber}");
                pictureBox.BackColor = Color.FromArgb(255, 230, 230); // Light red tint for errors
                pictureBox.Controls.Add(new Label
                {
                    Text = "⚠\nLoad\nError",
                    TextAlign = ContentAlignment.MiddleCenter,
                    Dock = DockStyle.Fill,
                    ForeColor = Color.DarkRed,
                    Font = GetFont(8, FontStyle.Bold)
                });
            }
        }

        private Panel CreateComicPanel(ComicBook comic, int index = 0)
        {
            using var _ = PerformanceProfiler.Instance.Profile("UI.CreateComicPanel");

            var panel = CreatePanelShell(comic, index, $"{comic.Title} #{comic.IssueNumber}", seriesStyle: false,
                out var pictureBox, out var label);
            panel.Tag = comic;

            if (_selectionMode)
            {
                int panelWidth = panel.Width;
                var checkbox = new CheckBox
                {
                    Location = new Point(panelWidth - 35, 10),
                    Size = new Size(25, 25),
                    Checked = _selectedComicIds.Contains(comic.Id),
                    Tag = comic.Id
                };
                checkbox.CheckedChanged += (s, e) =>
                {
                    if (checkbox.Checked)
                    {
                        _selectedComicIds.Add(comic.Id);
                    }
                    else
                    {
                        _selectedComicIds.Remove(comic.Id);
                    }
                    UpdateSelectionUI();
                };
                panel.Controls.Add(checkbox);

                // In selection mode, click selects instead of opening reader
                panel.Click += (s, e) => { checkbox.Checked = !checkbox.Checked; };
                pictureBox.Click += (s, e) => { checkbox.Checked = !checkbox.Checked; };
                label.Click += (s, e) => { checkbox.Checked = !checkbox.Checked; };
            }
            else
            {
                panel.DoubleClick += (s, e) => OpenComicReader(comic);
                pictureBox.DoubleClick += (s, e) => OpenComicReader(comic);
                label.DoubleClick += (s, e) => OpenComicReader(comic);
            }

            panel.ContextMenuStrip = GetComicContextMenu();

            return panel;
        }

        private Panel CreateSeriesPanel(ComicBook representativeComic, int totalCount, int index = 0)
        {
            string caption = $"{representativeComic.Title}\n({totalCount} issue{(totalCount != 1 ? "s" : "")})";
            var panel = CreatePanelShell(representativeComic, index, caption, seriesStyle: true,
                out var pictureBox, out var label);

            string seriesTitle = representativeComic.Title;
            panel.Tag = new SeriesInfo(seriesTitle, totalCount);

            // Double-click to view series
            panel.DoubleClick += (s, e) => ViewSeries(seriesTitle);
            pictureBox.DoubleClick += (s, e) => ViewSeries(seriesTitle);
            label.DoubleClick += (s, e) => ViewSeries(seriesTitle);

            panel.ContextMenuStrip = GetSeriesContextMenu();

            return panel;
        }

        private void ViewSeries(string seriesTitle)
        {
            _currentSeriesFilter = seriesTitle;
            btnBackToSeries.Visible = true;
            lblCurrentView.Text = $"Viewing: {seriesTitle}";
            RefreshDisplay();
        }

        private async Task FindMissingIssuesAsync(string seriesTitle)
        {
            try
            {
                // Check if ComicVine API key is configured
                if (string.IsNullOrWhiteSpace(_globalSettings.ComicVineApiKey))
                {
                    MessageBox.Show(
                        "ComicVine API key is not configured.\n\n" +
                        "Please set your API key in Tools > Preferences to use this feature.",
                        "API Key Required",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                // Get all comics from this series
                var ownedComics = _context.ComicBooks
                    .Where(c => c.Title == seriesTitle)
                    .OrderBy(c => c.IssueNumber)
                    .ToList();

                if (ownedComics.Count == 0)
                {
                    MessageBox.Show(
                        $"No comics found for series: {seriesTitle}",
                        "No Comics",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                // Check if we have a VolumeId stored
                var comicWithVolumeId = ownedComics.FirstOrDefault(c => c.VolumeId.HasValue);
                int? volumeId = comicWithVolumeId?.VolumeId;

                if (!volumeId.HasValue)
                {
                    // No VolumeId stored, ask user to search for the series on ComicVine
                    var result = MessageBox.Show(
                        $"This series doesn't have ComicVine volume information yet.\n\n" +
                        $"Would you like to search ComicVine for \"{seriesTitle}\" to link it?",
                        "Volume Not Linked",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (result != DialogResult.Yes)
                        return;

                    // Search ComicVine for the series
                    var comicVineService = new ComicVineService(_globalSettings.ComicVineApiKey);
                    var searchResults = await comicVineService.SearchIssuesAsync(seriesTitle, 20);

                    if (searchResults.Count == 0)
                    {
                        MessageBox.Show(
                            $"No results found on ComicVine for \"{seriesTitle}\".\n\n" +
                            "Try searching from the metadata form for individual issues to link the volume.",
                            "No Results",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                        return;
                    }

                    // Get the VolumeId from the first result (user can correct this later)
                    volumeId = searchResults[0].Volume?.Id;

                    if (!volumeId.HasValue)
                    {
                        MessageBox.Show(
                            "Could not determine ComicVine Volume ID from search results.",
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                        return;
                    }

                    // Ask user to confirm the volume
                    var volumeName = searchResults[0].Volume?.Name ?? seriesTitle;
                    var publisher = searchResults[0].Volume?.Publisher?.Name ?? "Unknown";
                    var startYear = searchResults[0].Volume?.StartYear ?? "Unknown";

                    var confirmResult = MessageBox.Show(
                        $"Found ComicVine volume:\n\n" +
                        $"Name: {volumeName}\n" +
                        $"Publisher: {publisher}\n" +
                        $"Start Year: {startYear}\n" +
                        $"Volume ID: {volumeId}\n\n" +
                        "Is this the correct series?",
                        "Confirm Volume",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (confirmResult != DialogResult.Yes)
                        return;

                    // Save VolumeId to all comics in this series
                    foreach (var comic in ownedComics)
                    {
                        comic.VolumeId = volumeId;
                    }
                    _context.SaveChanges();

                    DebugLogger.Log($"Linked series '{seriesTitle}' to ComicVine Volume ID: {volumeId}");
                }

                // Show progress
                statusLabel.Text = $"Querying ComicVine for all issues in {seriesTitle}...";
                Application.DoEvents();

                // Get all issues from ComicVine
                var comicVineService2 = new ComicVineService(_globalSettings.ComicVineApiKey);
                var allIssues = await comicVineService2.GetAllIssuesInVolumeAsync(volumeId.Value);

                if (allIssues.Count == 0)
                {
                    MessageBox.Show(
                        $"No issues found on ComicVine for Volume ID: {volumeId}",
                        "No Issues",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    statusLabel.Text = "Ready";
                    return;
                }

                DebugLogger.Log($"Found {allIssues.Count} issues on ComicVine for '{seriesTitle}' (Volume {volumeId})");

                // Show the missing issues form
                var missingIssuesForm = new MissingIssuesForm(seriesTitle, ownedComics, allIssues);
                missingIssuesForm.ShowDialog();

                statusLabel.Text = "Ready";
            }
            catch (Exception ex)
            {
                DebugLogger.LogException($"Finding missing issues for '{seriesTitle}'", ex);
                MessageBox.Show(
                    $"Error finding missing issues:\n\n{ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                statusLabel.Text = "Ready";
            }
        }

        private void GoToPage(int pageNumber)
        {
            if (pageNumber < 1 || pageNumber > _totalPages) return;

            _currentPage = pageNumber;
            ShowPageQuick();
        }

        private void NextPage()
        {
            if (_currentPage < _totalPages)
            {
                _currentPage++;
                ShowPageQuick();
            }
        }

        private void PreviousPage()
        {
            if (_currentPage > 1)
            {
                _currentPage--;
                ShowPageQuick();
            }
        }

        private void FirstPage()
        {
            if (_currentPage != 1)
            {
                _currentPage = 1;
                ShowPageQuick();
            }
        }

        private void LastPage()
        {
            if (_currentPage != _totalPages)
            {
                _currentPage = _totalPages;
                ShowPageQuick();
            }
        }

        private void ShowPageQuick()
        {
            using var _ = PerformanceProfiler.Instance.Profile("Navigation.ShowPageQuick");

            // Optimized method for instant page navigation using cache
            // This bypasses the full LoadComicBooks() process for speed

            if (!_comicListLoaded)
            {
                // No comics loaded, use full load
                LoadComicBooks();
                return;
            }

            // Show the cached page
            ShowCachedPage(_currentPage);
            UpdatePaginationUI();

            DebugLogger.Log($"Quick page navigation to page {_currentPage}");
        }

        private void btnFirstPage_Click(object sender, EventArgs e)
        {
            FirstPage();
        }

        private void btnPrevPage_Click(object sender, EventArgs e)
        {
            PreviousPage();
        }

        private void btnNextPage_Click(object sender, EventArgs e)
        {
            NextPage();
        }

        private void btnLastPage_Click(object sender, EventArgs e)
        {
            LastPage();
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            var form = new ComicBookForm(_currentLibrary.Id);
            if (form.ShowDialog() == DialogResult.OK && form.ComicBook != null)
            {
                // Check for hash-based duplicate if file exists
                if (!string.IsNullOrEmpty(form.ComicBook.FilePath) && 
                    !string.IsNullOrEmpty(form.ComicBook.FileHash))
                {
                    var duplicate = await FileHashService.CheckForDuplicateAsync(
                        form.ComicBook.FilePath, _context);

                    if (duplicate != null)
                    {
                        var result = MessageBox.Show(
                            $"This file appears to be a duplicate of:\n\n" +
                            $"{duplicate.Title} #{duplicate.IssueNumber}\n" +
                            $"Publisher: {duplicate.Publisher}\n" +
                            $"File: {duplicate.FilePath}\n\n" +
                            "Do you want to add it anyway?",
                            "Duplicate Detected",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Warning);

                        if (result != DialogResult.Yes)
                            return;
                    }
                }

                _context.ComicBooks.Add(form.ComicBook);
                _context.SaveChanges();
                LoadFilterOptions();
                RefreshDisplay();
            }
        }

        private void EditComicBook(ComicBook comic)
        {
            var form = new ComicBookForm(_currentLibrary.Id, comic);
            if (form.ShowDialog() == DialogResult.OK)
            {
                SaveComic(comic);
                LoadFilterOptions();
                RefreshDisplay();
            }
        }

        /// <summary>
        /// Saves a comic that may be detached (grid comics are loaded with AsNoTracking).
        /// </summary>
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

        private void OpenComicReader(ComicBook comic)
        {
            if (string.IsNullOrEmpty(comic.FilePath))
            {
                MessageBox.Show(
                    "The comic file path is not set.",
                    "Missing Path",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // Check if FilePath points to a directory (folder) or file (archive)
            bool isFolder = Directory.Exists(comic.FilePath);
            bool isFile = File.Exists(comic.FilePath);

            if (!isFolder && !isFile)
            {
                var result = MessageBox.Show(
                    "The comic file or folder could not be found. Would you like to locate it manually?",
                    "Not Found",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    // Show appropriate dialog based on what we think it should be
                    // If path has an extension, it's likely a file
                    if (Path.HasExtension(comic.FilePath))
                    {
                        using var dialog = new OpenFileDialog
                        {
                            Filter = "Comic Files|*.cbr;*.cbz|All Files|*.*",
                            Title = "Locate Comic File"
                        };

                        if (dialog.ShowDialog() == DialogResult.OK)
                        {
                            comic.FilePath = dialog.FileName;
                            SaveComic(comic);
                        }
                        else
                        {
                            return;
                        }
                    }
                    else
                    {
                        using var dialog = new FolderBrowserDialog
                        {
                            Description = "Locate Comic Folder",
                            UseDescriptionForTitle = true
                        };

                        if (dialog.ShowDialog() == DialogResult.OK)
                        {
                            comic.FilePath = dialog.SelectedPath;
                            SaveComic(comic);
                        }
                        else
                        {
                            return;
                        }
                    }
                }
                else
                {
                    return;
                }
            }

            // Get the current list of displayed comics and find the index
            var currentComics = GetCurrentlyDisplayedComics();
            int comicIndex = currentComics.FindIndex(c => c.Id == comic.Id);

            var readerForm = new ComicReaderForm(comic, currentComics, comicIndex);
            readerForm.ShowDialog();
        }

        private List<ComicBook> GetCurrentlyDisplayedComics()
        {
            // The grid's list already holds exactly what is displayed (series and filters applied)
            if (_comicListLoaded && !IsUniqueSeriesGrid)
            {
                return new List<ComicBook>(_allComics);
            }

            // Unique-series view: every comic matching the filters
            return ApplyUiFilters(_context.ComicBooks.AsNoTracking())
                .OrderBy(c => c.Title)
                .ThenBy(c => c.IssueNumber)
                .ToList();
        }

        private void ShowMetadata(ComicBook comic)
        {
            var metadataForm = new MetadataForm(comic, _currentLibrary.Id);
            metadataForm.ShowDialog();
        }

        private void DeleteComicBook(ComicBook comic)
        {
            var result = MessageBox.Show(
                $"Are you sure you want to delete {comic.Title} #{comic.IssueNumber}?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Cached thumbnails are left alone: they are keyed by cover path + size + timestamp,
                // so they can never be shown for a different image, and the LRU ages them out.
                var entity = _context.ComicBooks.Local.FirstOrDefault(c => c.Id == comic.Id) ?? comic;
                _context.ComicBooks.Remove(entity);
                _context.SaveChanges();
                LoadFilterOptions();
                RefreshDisplay();
            }
        }

        private void RefreshDisplay()
        {
            // Re-query the list (filters and series are applied by the query) and show page 1
            _currentPage = 1;
            ReloadComicList();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            cmbFilterPublisher.SelectedIndex = 0;
            cmbFilterYear.SelectedIndex = 0;
            cmbFilterCondition.SelectedIndex = 0;
            _currentSeriesFilter = null;
            btnBackToSeries.Visible = false;
            lblCurrentView.Text = string.Empty;
            RefreshDisplay();
        }

        private void btnViewMode_Click(object sender, EventArgs e)
        {
            // Toggle between All Comics and Unique Series
            if (_currentViewMode == ViewMode.AllComics)
            {
                _currentViewMode = ViewMode.UniqueSeries;
                btnViewMode.Text = "View: Series";
                _currentSeriesFilter = null;
                btnBackToSeries.Visible = false;
                lblCurrentView.Text = string.Empty;
            }
            else
            {
                _currentViewMode = ViewMode.AllComics;
                btnViewMode.Text = "View: All Comics";
                _currentSeriesFilter = null;
                btnBackToSeries.Visible = false;
                lblCurrentView.Text = string.Empty;
            }

            RefreshDisplay();
        }

        private void btnBackToSeries_Click(object sender, EventArgs e)
        {
            // Go back to unique series view
            _currentSeriesFilter = null;
            btnBackToSeries.Visible = false;
            lblCurrentView.Text = string.Empty;
            RefreshDisplay();
        }

        private void btnApplyFilters_Click(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void btnClearFilters_Click(object sender, EventArgs e)
        {
            cmbFilterPublisher.SelectedIndex = 0;
            cmbFilterYear.SelectedIndex = 0;
            cmbFilterCondition.SelectedIndex = 0;
            txtSearch.Clear();
            RefreshDisplay();
        }

        private void trackBarZoom_Scroll(object sender, EventArgs e)
        {
            // Only update the label while the slider moves; the rebuild runs once it settles
            lblZoom.Text = $"Zoom: {trackBarZoom.Value}%";
            _zoomTimer?.Stop();
            _zoomTimer?.Start();
        }

        private void ZoomTimer_Tick(object? sender, EventArgs e)
        {
            _zoomTimer?.Stop();

            if (trackBarZoom.Value == _thumbnailZoom)
                return;

            // Keep the first visible item on screen across the zoom change
            int firstItemIndex = (_currentPage - 1) * _pageSize;

            _thumbnailZoom = trackBarZoom.Value;

            // Save zoom level to this library's settings
            _settings.ThumbnailZoomLevel = _thumbnailZoom;
            _settings.Save(_currentLibrary.Id);

            // Thumbnails at the old size are no longer needed. The disk cache keeps them for next time.
            ClearImageCache();

            CalculatePageSize();
            _currentPage = firstItemIndex / _pageSize + 1;

            // The comic list itself is unchanged, so rebuild the grid without re-querying
            if (_comicListLoaded)
            {
                LoadComicBooks();
            }
        }

        private void UpdateCacheAccessOrder(CachedImage cachedImage)
        {
            // Move the existing node to the end of the access list (most recently used)
            var node = cachedImage.AccessNode;
            if (node != null && node.List == _cacheAccessOrder)
            {
                _cacheAccessOrder.Remove(node);
                _cacheAccessOrder.AddLast(node);
            }
            cachedImage.LastAccessed = DateTime.Now;
        }

        private void EvictCacheIfNeeded(long newImageMemorySize)
        {
            long maxMemoryBytes = MAX_CACHE_MEMORY_MB * 1024 * 1024;

            // Walk from least to most recently used, evicting entries that no panel is showing.
            // Pinned (displayed) images are skipped in place, so their LRU position is untouched,
            // and the walk ends when the cache fits or every remaining entry is in use.
            var node = _cacheAccessOrder.First;
            while (node != null &&
                   (_imageCache.Count >= MAX_CACHE_SIZE || _currentCacheMemoryBytes + newImageMemorySize > maxMemoryBytes))
            {
                var next = node.Next;
                string cacheKey = node.Value;

                if (_imageCache.TryGetValue(cacheKey, out var cached) && _pinnedImages.ContainsKey(cached.Image))
                {
                    node = next;
                    continue;
                }

                _cacheAccessOrder.Remove(node);

                if (cached != null)
                {
                    _currentCacheMemoryBytes -= cached.MemorySize;
                    cached.Image.Dispose();
                    _imageCache.Remove(cacheKey);
                    _cacheStats.Evictions++;

                    if (_globalSettings.VerboseDebugLogging)
                    {
                        DebugLogger.Log($"Evicted cache entry: {cacheKey} (Memory: {cached.MemorySize / 1024}KB, Total cache: {_currentCacheMemoryBytes / (1024 * 1024)}MB)");
                    }
                }

                node = next;
            }
        }

        /// <summary>
        /// Disposes the whole grid (so no control still shows a cached image) and then every cached image.
        /// </summary>
        private void ClearImageCache()
        {
            ClearFlowPanel();

            foreach (var cachedImage in _imageCache.Values)
            {
                cachedImage.Image.Dispose();
            }
            _imageCache.Clear();
            _cacheAccessOrder.Clear();
            _pinnedImages.Clear();
            _currentCacheMemoryBytes = 0;

            // Log final statistics before clearing
            if (_globalSettings != null && _globalSettings.VerboseDebugLogging && (_cacheStats.Hits + _cacheStats.Misses) > 0)
            {
                DebugLogger.Log($"Cache statistics before clear - Hits: {_cacheStats.Hits}, Misses: {_cacheStats.Misses}, Hit rate: {_cacheStats.HitRate:F1}%, Evictions: {_cacheStats.Evictions}");
            }

            _cacheStats.Reset();
        }

        private void btnSelectMode_Click(object sender, EventArgs e)
        {
            _selectionMode = true;
            _selectedComicIds.Clear();

            // Hide normal buttons, show selection buttons
            btnSelectMode.Visible = false;
            btnAdd.Visible = false;
            btnImport.Visible = false;
            btnRelink.Visible = false;
            btnOrganize.Visible = false;
            btnCreateArchive.Visible = false;

            btnBulkEdit.Visible = true;
            btnCancelSelection.Visible = true;
            lblSelectionCount.Visible = true;

            UpdateSelectionUI();
            LoadComicBooks(); // Rebuild panels with checkboxes; the comic list is unchanged
        }

        private void btnCancelSelection_Click(object sender, EventArgs e)
        {
            _selectionMode = false;
            _selectedComicIds.Clear();

            // Restore normal buttons
            btnSelectMode.Visible = true;
            btnAdd.Visible = true;
            btnImport.Visible = true;
            btnRelink.Visible = true;
            btnOrganize.Visible = true;
            btnCreateArchive.Visible = true;

            btnBulkEdit.Visible = false;
            btnCancelSelection.Visible = false;
            lblSelectionCount.Visible = false;

            LoadComicBooks(); // Rebuild panels without checkboxes; the comic list is unchanged
        }

        private void btnBulkEdit_Click(object sender, EventArgs e)
        {
            if (_selectedComicIds.Count == 0)
            {
                MessageBox.Show("Please select at least one comic to edit.", "No Selection", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var selectedComics = _context.ComicBooks
                .Where(c => _selectedComicIds.Contains(c.Id))
                .ToList();

            using var bulkEditForm = new BulkEditForm(selectedComics, _context);
            if (bulkEditForm.ShowDialog() == DialogResult.OK)
            {
                // Exit selection mode and refresh
                btnCancelSelection_Click(sender, e);
                LoadFilterOptions();
                RefreshDisplay();
            }
        }

        private void UpdateSelectionUI()
        {
            lblSelectionCount.Text = $"{_selectedComicIds.Count} comic(s) selected";
            btnBulkEdit.Enabled = _selectedComicIds.Count > 0;
        }

        private void ApplyFilters()
        {
            // Filters are applied by the paginated grid query
            RefreshDisplay();
        }

        private async void btnRelink_Click(object sender, EventArgs e)
        {
            // Select folder to scan for comic files
            using var dialog = new FolderBrowserDialog
            {
                Description = "Select folder containing CBR/CBZ files to re-link",
                UseDescriptionForTitle = true
            };

            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            string folderPath = dialog.SelectedPath;

            // Get all comics from database that have empty or invalid file paths
            var comicsNeedingRelink = _context.ComicBooks
                .ToList()
                .Where(c => string.IsNullOrEmpty(c.FilePath) || !File.Exists(c.FilePath))
                .ToList();

            if (comicsNeedingRelink.Count == 0)
            {
                MessageBox.Show(
                    "All comics already have valid file paths!",
                    "Re-link Files",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show(
                $"Found {comicsNeedingRelink.Count} comic(s) that need file paths.\n\n" +
                $"This will scan the selected folder and attempt to match files to comics based on title and issue number.\n\n" +
                "Continue?",
                "Re-link Files",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            var progressForm = new ImportProgressForm();
            var progress = new Progress<string>(msg => progressForm.UpdateProgress(msg));

            progressForm.Show();

            try
            {
                // Get all CBR/CBZ files in the folder
                var comicFiles = Directory.GetFiles(folderPath, "*.cbr", SearchOption.AllDirectories)
                    .Concat(Directory.GetFiles(folderPath, "*.cbz", SearchOption.AllDirectories))
                    .ToList();

                progressForm.UpdateProgress($"Found {comicFiles.Count} comic files in folder.");
                progressForm.UpdateProgress($"Attempting to match {comicsNeedingRelink.Count} comics...\n");

                int matched = 0;
                int notMatched = 0;

                await Task.Run(() =>
                {
                    foreach (var comic in comicsNeedingRelink)
                    {
                        ((IProgress<string>)progress).Report($"Matching: {comic.Title} #{comic.IssueNumber}");

                        // Try to find a matching file
                        var matchedFile = FindMatchingFile(comic, comicFiles);

                        if (matchedFile != null)
                        {
                            comic.FilePath = matchedFile;
                            matched++;
                            ((IProgress<string>)progress).Report($"  ✓ Matched to: {Path.GetFileName(matchedFile)}");
                        }
                        else
                        {
                            notMatched++;
                            ((IProgress<string>)progress).Report($"  ✗ No match found");
                        }
                    }
                });

                await _context.SaveChangesAsync();

                progressForm.UpdateProgress($"\n\nRe-linking complete!");
                progressForm.UpdateProgress($"Matched: {matched}");
                progressForm.UpdateProgress($"Not matched: {notMatched}");

                progressForm.SetComplete();

                // Wait for user to close the progress form
                await Task.Run(() =>
                {
                    while (progressForm.Visible)
                    {
                        Thread.Sleep(100);
                    }
                });

                ReloadComicList();
            }
            catch (Exception ex)
            {
                progressForm.UpdateProgress($"\nError: {ex.Message}");
                progressForm.SetComplete();
            }
        }

        private string? FindMatchingFile(ComicBook comic, List<string> filePaths)
        {
            // Normalize the comic title for comparison
            string normalizedTitle = NormalizeForMatching(comic.Title);
            string issueStr = comic.IssueNumber.ToString().PadLeft(3, '0'); // e.g., "001"

            foreach (var filePath in filePaths)
            {
                string fileName = Path.GetFileNameWithoutExtension(filePath);
                string normalizedFileName = NormalizeForMatching(fileName);

                // Check if the file name contains the title
                if (normalizedFileName.Contains(normalizedTitle))
                {
                    // Check if it contains the issue number in various formats
                    if (normalizedFileName.Contains($"#{comic.IssueNumber}") ||
                        normalizedFileName.Contains($"#{issueStr}") ||
                        normalizedFileName.Contains($" {comic.IssueNumber} ") ||
                        normalizedFileName.Contains($" {issueStr} ") ||
                        normalizedFileName.Contains($"_{issueStr}_") ||
                        normalizedFileName.Contains($"-{issueStr}-") ||
                        normalizedFileName.Contains($"issue{comic.IssueNumber}") ||
                        normalizedFileName.Contains($"issue{issueStr}"))
                    {
                        return filePath;
                    }
                }
            }

            return null;
        }

        private string NormalizeForMatching(string text)
        {
            // Convert to lowercase and remove special characters for better matching
            return text.ToLower()
                .Replace("-", " ")
                .Replace("_", " ")
                .Replace(".", " ")
                .Replace(":", "")
                .Replace("'", "")
                .Replace("\"", "")
                .Trim();
        }

        private async void btnOrganize_Click(object sender, EventArgs e)
        {
            // Select target folder where organized structure will be created
            using var dialog = new FolderBrowserDialog
            {
                Description = "Select folder where organized comic library will be created",
                UseDescriptionForTitle = true
            };

            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            string targetFolder = dialog.SelectedPath;

            // Get all comics that have valid file paths
            var comicsWithFiles = _context.ComicBooks
                .ToList()
                .Where(c => !string.IsNullOrEmpty(c.FilePath) && File.Exists(c.FilePath))
                .ToList();

            if (comicsWithFiles.Count == 0)
            {
                MessageBox.Show(
                    "No comics with valid file paths found.\n\nUse 'Re-link Files' or 'Import CBR/CBZ' to add file paths first.",
                    "Organize Files",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            // Group by title/series
            var seriesGroups = comicsWithFiles
                .GroupBy(c => SanitizeFolderName(c.Title))
                .OrderBy(g => g.Key)
                .ToList();

            var result = MessageBox.Show(
                $"Found {comicsWithFiles.Count} comic(s) across {seriesGroups.Count} series.\n\n" +
                $"This will:\n" +
                $"• Create a folder for each series in: {targetFolder}\n" +
                $"• Move comic files into their respective series folders\n" +
                $"• Update file paths in the database\n" +
                $"• Optionally move cover images\n\n" +
                "Continue?",
                "Organize Files",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            // Ask about moving cover images
            var moveCoverResult = MessageBox.Show(
                "Do you also want to move cover images to the series folders?",
                "Move Cover Images",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (moveCoverResult == DialogResult.Cancel)
                return;

            bool moveCoverImages = moveCoverResult == DialogResult.Yes;

            var progressForm = new ImportProgressForm();
            var progress = new Progress<string>(msg => progressForm.UpdateProgress(msg));

            progressForm.Show();

            try
            {
                int movedFiles = 0;
                int movedCovers = 0;
                int errors = 0;

                await Task.Run(() =>
                {
                    foreach (var seriesGroup in seriesGroups)
                    {
                        string seriesName = seriesGroup.Key;
                        var comicsInSeries = seriesGroup.ToList();

                        ((IProgress<string>)progress).Report($"\n[{seriesName}] - {comicsInSeries.Count} issue(s)");

                        // Create series folder
                        string seriesFolderPath = Path.Combine(targetFolder, seriesName);
                        Directory.CreateDirectory(seriesFolderPath);

                        foreach (var comic in comicsInSeries)
                        {
                            try
                            {
                                // Move comic file
                                if (!string.IsNullOrEmpty(comic.FilePath) && File.Exists(comic.FilePath))
                                {
                                    string fileName = Path.GetFileName(comic.FilePath);
                                    string newFilePath = Path.Combine(seriesFolderPath, fileName);

                                    // If file already exists at destination, create unique name
                                    if (File.Exists(newFilePath) && !newFilePath.Equals(comic.FilePath, StringComparison.OrdinalIgnoreCase))
                                    {
                                        string fileNameWithoutExt = Path.GetFileNameWithoutExtension(fileName);
                                        string extension = Path.GetExtension(fileName);
                                        int counter = 1;
                                        while (File.Exists(newFilePath))
                                        {
                                            newFilePath = Path.Combine(seriesFolderPath, $"{fileNameWithoutExt}_{counter}{extension}");
                                            counter++;
                                        }
                                    }

                                    // Only move if source and destination are different
                                    if (!newFilePath.Equals(comic.FilePath, StringComparison.OrdinalIgnoreCase))
                                    {
                                        File.Move(comic.FilePath, newFilePath);
                                        comic.FilePath = newFilePath;
                                        movedFiles++;
                                        ((IProgress<string>)progress).Report($"  ✓ Moved: {fileName}");
                                    }
                                    else
                                    {
                                        ((IProgress<string>)progress).Report($"  → Already in place: {fileName}");
                                    }
                                }

                                // Move cover image if requested
                                if (moveCoverImages && !string.IsNullOrEmpty(comic.CoverImagePath) && File.Exists(comic.CoverImagePath))
                                {
                                    string coverFileName = Path.GetFileName(comic.CoverImagePath);
                                    string newCoverPath = Path.Combine(seriesFolderPath, coverFileName);

                                    // If cover already exists at destination, create unique name
                                    if (File.Exists(newCoverPath) && !newCoverPath.Equals(comic.CoverImagePath, StringComparison.OrdinalIgnoreCase))
                                    {
                                        string fileNameWithoutExt = Path.GetFileNameWithoutExtension(coverFileName);
                                        string extension = Path.GetExtension(coverFileName);
                                        int counter = 1;
                                        while (File.Exists(newCoverPath))
                                        {
                                            newCoverPath = Path.Combine(seriesFolderPath, $"{fileNameWithoutExt}_{counter}{extension}");
                                            counter++;
                                        }
                                    }

                                    // Only move if source and destination are different
                                    if (!newCoverPath.Equals(comic.CoverImagePath, StringComparison.OrdinalIgnoreCase))
                                    {
                                        File.Move(comic.CoverImagePath, newCoverPath);
                                        comic.CoverImagePath = newCoverPath;
                                        movedCovers++;
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                errors++;
                                ((IProgress<string>)progress).Report($"  ✗ Error: {comic.Title} #{comic.IssueNumber} - {ex.Message}");
                            }
                        }
                    }
                });

                // Save all path changes to database
                await _context.SaveChangesAsync();

                progressForm.UpdateProgress($"\n\nOrganization complete!");
                progressForm.UpdateProgress($"Comic files moved: {movedFiles}");
                if (moveCoverImages)
                    progressForm.UpdateProgress($"Cover images moved: {movedCovers}");
                if (errors > 0)
                    progressForm.UpdateProgress($"Errors: {errors}");

                progressForm.SetComplete();

                // Wait for user to close the progress form
                await Task.Run(() =>
                {
                    while (progressForm.Visible)
                    {
                        Thread.Sleep(100);
                    }
                });

                ReloadComicList();
            }
            catch (Exception ex)
            {
                progressForm.UpdateProgress($"\nError: {ex.Message}");
                progressForm.SetComplete();
            }
        }

        private string SanitizeFolderName(string name)
        {
            // Remove invalid characters from folder name
            char[] invalidChars = Path.GetInvalidFileNameChars();
            string sanitized = name;

            foreach (char c in invalidChars)
            {
                sanitized = sanitized.Replace(c, '_');
            }

            // Also replace some problematic characters
            sanitized = sanitized
                .Replace(":", " -")
                .Replace("?", "")
                .Replace("*", "")
                .Replace("\"", "'")
                .Replace("<", "(")
                .Replace(">", ")")
                .Replace("|", "-");

            // Trim and limit length
            sanitized = sanitized.Trim();
            if (sanitized.Length > 100)
                sanitized = sanitized.Substring(0, 100).Trim();

            return sanitized;
        }

        private void btnCreateArchive_Click(object sender, EventArgs e)
        {
            using var form = new FolderToArchiveForm(_settings);
            if (form.ShowDialog() == DialogResult.OK)
            {
                // Add the created comic to the collection if it was created
                if (form.CreatedComicBook != null)
                {
                    _context.ComicBooks.Add(form.CreatedComicBook);
                    _context.SaveChanges();
                    LoadFilterOptions();
                    RefreshDisplay();

                    MessageBox.Show(
                        $"Archive created and added to collection!\n\n" +
                        $"Title: {form.CreatedComicBook.Title} #{form.CreatedComicBook.IssueNumber}",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
        }

        private async void btnImport_Click(object sender, EventArgs e)
        {
            string folderToScan = _settings.LibraryFolder;

            if (string.IsNullOrEmpty(folderToScan) || !Directory.Exists(folderToScan))
            {
                using var dialog = new FolderBrowserDialog
                {
                    Description = "Select folder containing CBR/CBZ files",
                    UseDescriptionForTitle = true
                };

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                folderToScan = dialog.SelectedPath;
            }

            var progressForm = new ImportProgressForm();
            var progress = new Progress<string>(msg => progressForm.UpdateProgress(msg));

            // Show the form non-modally
            progressForm.Show();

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

                // Run the scan on background thread; files already in the library are not re-processed
                var importer = new CbrImporter(_settings);
                var comics = await importer.ScanFolderAsync(folderToScan, progress, existingPaths);

                progressForm.UpdateProgress($"\nFound {comics.Count} new comic books.");
                progressForm.UpdateProgress("Checking for duplicates...");

                int added = 0;
                int skipped = 0;
                int duplicatesHash = 0;

                foreach (var comic in comics)
                {
                    // DUPLICATE CHECK: file hash (computed once during the scan) + size
                    if (!string.IsNullOrEmpty(comic.FileHash) &&
                        existingByHash.TryGetValue((comic.FileSize, comic.FileHash), out int duplicateId))
                    {
                        string sameAs = duplicateId > 0 ? $"same as #{duplicateId}" : "duplicate within this import";
                        progressForm.UpdateProgress($"Duplicate detected (hash match): {comic.Title} #{comic.IssueNumber} ({sameAs})");
                        duplicatesHash++;
                        skipped++;
                        continue;
                    }

                    // Fallback: metadata match (title, issue, publisher)
                    if (!existingMetadata.Add((comic.Title, comic.IssueNumber, comic.Publisher)))
                    {
                        progressForm.UpdateProgress($"Duplicate detected (metadata match): {comic.Title} #{comic.IssueNumber}");
                        skipped++;
                        continue;
                    }

                    _context.ComicBooks.Add(comic);
                    added++;

                    // Also catch duplicates within this import batch
                    if (!string.IsNullOrEmpty(comic.FileHash))
                    {
                        existingByHash.TryAdd((comic.FileSize, comic.FileHash), 0);
                    }
                }

                await _context.SaveChangesAsync();

                progressForm.UpdateProgress($"\nImport complete!");
                progressForm.UpdateProgress($"Added: {added}");
                progressForm.UpdateProgress($"Skipped (hash duplicates): {duplicatesHash}");
                progressForm.UpdateProgress($"Skipped (metadata duplicates): {skipped - duplicatesHash}");

                progressForm.SetComplete();

                // Wait for user to close the progress form
                await Task.Run(() =>
                {
                    while (progressForm.Visible)
                    {
                        Thread.Sleep(100);
                    }
                });

                LoadFilterOptions();
                ReloadComicList();
            }
            catch (Exception ex)
            {
                progressForm.UpdateProgress($"\nError: {ex.Message}");
                progressForm.SetComplete();
            }
        }

        private void preferencesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var prefsForm = new PreferencesForm(_settings, _currentLibrary.Id);
            if (prefsForm.ShowDialog() == DialogResult.OK)
            {
                _settings = AppSettings.Load(_currentLibrary);
                _globalSettings = GlobalAppSettings.Load();
            }
        }

        private void switchLibraryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Load the library manager
            var libraryManager = LibraryManager.Load();

            // Show library selection dialog
            using (var librarySelectionForm = new LibrarySelectionForm(libraryManager))
            {
                if (librarySelectionForm.ShowDialog() == DialogResult.OK && librarySelectionForm.SelectedLibrary != null)
                {
                    // If user selected a different library, restart the form with new library
                    if (librarySelectionForm.SelectedLibrary.Id != _currentLibrary.Id)
                    {
                        // Create and show new form with selected library
                        var newForm = new Form1(librarySelectionForm.SelectedLibrary);
                        newForm.Show();

                        // Close current form (this will trigger OnFormClosing to clean up resources)
                        this.Close();
                    }
                }
            }
        }

        private void viewDebugLogToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string logPath = DebugLogger.GetLogFilePath();

            if (!File.Exists(logPath))
            {
                MessageBox.Show(
                    "Debug log file does not exist yet.\n\nThe log will be created when comics are loaded.",
                    "Debug Log",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            try
            {
                // Open the log file with the default text editor
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = logPath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to open log file:\n{ex.Message}\n\nLog file location:\n{logPath}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void viewPerformanceProfileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var report = PerformanceProfiler.Instance.GetReport();

            // Create a form to display the profile
            var profileForm = new Form
            {
                Text = "Performance Profile Report",
                Size = new Size(1000, 700),
                StartPosition = FormStartPosition.CenterParent
            };

            var textBox = new TextBox
            {
                Multiline = true,
                ScrollBars = ScrollBars.Both,
                Dock = DockStyle.Fill,
                Font = new Font("Consolas", 9),
                Text = report,
                ReadOnly = true,
                WordWrap = false
            };

            var panel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 50
            };

            var btnReset = new Button
            {
                Text = "Reset Profile",
                Location = new Point(10, 10),
                Width = 120
            };
            btnReset.Click += (s, ev) =>
            {
                var result = MessageBox.Show(
                    "This will clear all profiling data. Continue?",
                    "Reset Profile",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    PerformanceProfiler.Instance.Reset();
                    textBox.Text = PerformanceProfiler.Instance.GetReport();
                    MessageBox.Show("Profile data reset.", "Reset Complete", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };

            var btnExport = new Button
            {
                Text = "Export to File",
                Location = new Point(140, 10),
                Width = 120
            };
            btnExport.Click += (s, ev) =>
            {
                using var dialog = new SaveFileDialog
                {
                    Filter = "Text Files|*.txt|All Files|*.*",
                    Title = "Export Performance Profile",
                    FileName = $"PerformanceProfile_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
                };

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        File.WriteAllText(dialog.FileName, report);
                        MessageBox.Show($"Profile exported to:\n{dialog.FileName}", 
                            "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception exception)
                    {
                        MessageBox.Show($"Failed to export profile:\n{exception.Message}", 
                            "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            };

            var btnRefresh = new Button
            {
                Text = "Refresh",
                Location = new Point(270, 10),
                Width = 120
            };
            btnRefresh.Click += (s, ev) =>
            {
                textBox.Text = PerformanceProfiler.Instance.GetReport();
            };

            var chkEnableProfile = new CheckBox
            {
                Text = "Enable Profiling",
                Location = new Point(400, 15),
                Width = 150,
                Checked = PerformanceProfiler.Instance.Enabled
            };
            chkEnableProfile.CheckedChanged += (s, ev) =>
            {
                PerformanceProfiler.Instance.Enabled = chkEnableProfile.Checked;
            };

            var chkOutputToDebug = new CheckBox
            {
                Text = "Output to Debug",
                Location = new Point(560, 15),
                Width = 150,
                Checked = PerformanceProfiler.Instance.OutputToDebug
            };
            chkOutputToDebug.CheckedChanged += (s, ev) =>
            {
                PerformanceProfiler.Instance.OutputToDebug = chkOutputToDebug.Checked;
            };

            var btnWriteToDebug = new Button
            {
                Text = "Write to Debug",
                Location = new Point(720, 10),
                Width = 120
            };
            btnWriteToDebug.Click += (s, ev) =>
            {
                PerformanceProfiler.Instance.WriteReportToDebug();
                MessageBox.Show("Performance report written to Debug output.\n\nView it in Visual Studio's Output window (Debug).", 
                    "Written to Debug", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            panel.Controls.Add(btnReset);
            panel.Controls.Add(btnExport);
            panel.Controls.Add(btnRefresh);
            panel.Controls.Add(chkEnableProfile);
            panel.Controls.Add(chkOutputToDebug);
            panel.Controls.Add(btnWriteToDebug);

            profileForm.Controls.Add(textBox);
            profileForm.Controls.Add(panel);

            profileForm.ShowDialog();
        }

        private void manageThumbnailCacheToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var stats = _diskCache.GetStatistics();

            var cacheForm = new Form
            {
                Text = "Thumbnail Disk Cache Manager",
                Size = new Size(600, 400),
                StartPosition = FormStartPosition.CenterParent
            };

            var infoPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 180,
                Padding = new Padding(20)
            };

            var lblTitle = new Label
            {
                Text = "Disk Cache Statistics",
                Location = new Point(20, 20),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                AutoSize = true
            };

            var lblFileCount = new Label
            {
                Text = $"Cached Files: {stats.TotalFiles:N0}",
                Location = new Point(20, 60),
                Font = new Font("Segoe UI", 10),
                AutoSize = true
            };

            var lblSize = new Label
            {
                Text = $"Cache Size: {stats.TotalSizeMB} / {stats.MaxSizeMB}",
                Location = new Point(20, 85),
                Font = new Font("Segoe UI", 10),
                AutoSize = true
            };

            var lblUsage = new Label
            {
                Text = $"Usage: {stats.UsagePercent:F1}%",
                Location = new Point(20, 110),
                Font = new Font("Segoe UI", 10),
                AutoSize = true
            };

            var lblLocation = new Label
            {
                Text = $"Location: {stats.CacheDirectory}",
                Location = new Point(20, 135),
                Font = new Font("Segoe UI", 9),
                AutoSize = true,
                MaximumSize = new Size(540, 0)
            };

            infoPanel.Controls.Add(lblTitle);
            infoPanel.Controls.Add(lblFileCount);
            infoPanel.Controls.Add(lblSize);
            infoPanel.Controls.Add(lblUsage);
            infoPanel.Controls.Add(lblLocation);

            var buttonPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 60
            };

            var btnOpenFolder = new Button
            {
                Text = "Open Cache Folder",
                Location = new Point(20, 15),
                Width = 150,
                Height = 30
            };
            btnOpenFolder.Click += (s, ev) =>
            {
                try
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = stats.CacheDirectory,
                        UseShellExecute = true
                    });
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to open folder:\n{ex.Message}", 
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            var btnRefresh = new Button
            {
                Text = "Refresh Stats",
                Location = new Point(180, 15),
                Width = 120,
                Height = 30
            };
            btnRefresh.Click += (s, ev) =>
            {
                var newStats = _diskCache.GetStatistics();
                lblFileCount.Text = $"Cached Files: {newStats.TotalFiles:N0}";
                lblSize.Text = $"Cache Size: {newStats.TotalSizeMB} / {newStats.MaxSizeMB}";
                lblUsage.Text = $"Usage: {newStats.UsagePercent:F1}%";
            };

            var btnClearCache = new Button
            {
                Text = "Clear Cache",
                Location = new Point(310, 15),
                Width = 120,
                Height = 30,
                BackColor = Color.FromArgb(255, 220, 220)
            };
            btnClearCache.Click += (s, ev) =>
            {
                var result = MessageBox.Show(
                    $"This will delete all {stats.TotalFiles} cached thumbnails ({stats.TotalSizeMB}).\n\n" +
                    "Thumbnails will be regenerated on next view.\n\nContinue?",
                    "Clear Thumbnail Cache",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    _diskCache.ClearCache();

                    var newStats = _diskCache.GetStatistics();
                    lblFileCount.Text = $"Cached Files: {newStats.TotalFiles:N0}";
                    lblSize.Text = $"Cache Size: {newStats.TotalSizeMB} / {newStats.MaxSizeMB}";
                    lblUsage.Text = $"Usage: {newStats.UsagePercent:F1}%";

                    MessageBox.Show("Cache cleared successfully!", "Cache Cleared", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };

            var btnClose = new Button
            {
                Text = "Close",
                Location = new Point(440, 15),
                Width = 120,
                Height = 30
            };
            btnClose.Click += (s, ev) => cacheForm.Close();

            buttonPanel.Controls.Add(btnOpenFolder);
            buttonPanel.Controls.Add(btnRefresh);
            buttonPanel.Controls.Add(btnClearCache);
            buttonPanel.Controls.Add(btnClose);

            var descriptionPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20)
            };

            var lblDescription = new Label
            {
                Text = "The disk cache stores pre-generated thumbnails to dramatically improve loading times. " +
                       "Thumbnails are automatically cached when first viewed and reused on subsequent app launches.\n\n" +
                       "Cache files are automatically invalidated when source images are modified. " +
                       "The cache uses LRU (Least Recently Used) eviction when the size limit is reached.\n\n" +
                       "Benefits:\n" +
                       "• Instant loading on app restart\n" +
                       "• No regeneration needed for existing thumbnails\n" +
                       "• Automatic cleanup when size limit exceeded",
                Location = new Point(20, 10),
                MaximumSize = new Size(540, 0),
                AutoSize = true,
                Font = new Font("Segoe UI", 9)
            };

            descriptionPanel.Controls.Add(lblDescription);

            cacheForm.Controls.Add(descriptionPanel);
            cacheForm.Controls.Add(infoPanel);
            cacheForm.Controls.Add(buttonPanel);

            cacheForm.ShowDialog();
        }

        private async void validateComicsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var comicsToValidate = GetCurrentlyDisplayedComics();

            if (comicsToValidate.Count == 0)
            {
                MessageBox.Show(
                    "No comics to validate. Import some comics first!",
                    "No Comics",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show(
                $"This will validate {comicsToValidate.Count} comic file(s) and check for issues that may prevent them from displaying.\n\n" +
                "This may take a few minutes depending on the number and size of comics.\n\n" +
                "Continue?",
                "Validate Comic Files",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            var progressForm = new ImportProgressForm();
            var progress = new Progress<string>(msg => progressForm.UpdateProgress(msg));

            progressForm.Show();

            try
            {
                var validationResults = new List<ComicValidationResult>();

                progressForm.UpdateProgress($"Validating {comicsToValidate.Count} comic files...\n");

                await Task.Run(() =>
                {
                    int current = 0;
                    foreach (var comic in comicsToValidate)
                    {
                        current++;
                        ((IProgress<string>)progress).Report($"[{current}/{comicsToValidate.Count}] Validating: {comic.Title} #{comic.IssueNumber}");

                        var validationResult = ComicValidator.ValidateComic(comic);
                        validationResults.Add(validationResult);

                        if (!validationResult.IsValid)
                        {
                            ((IProgress<string>)progress).Report($"  ✗ ERRORS: {string.Join(", ", validationResult.Issues)}");
                        }
                        else if (validationResult.Warnings.Any())
                        {
                            ((IProgress<string>)progress).Report($"  ⚠ {validationResult.Warnings.Count} warning(s)");
                        }
                        else
                        {
                            ((IProgress<string>)progress).Report($"  ✓ OK");
                        }
                    }
                });

                int validCount = validationResults.Count(r => r.IsValid && r.Warnings.Count == 0);
                int warningCount = validationResults.Count(r => r.IsValid && r.Warnings.Count > 0);
                int errorCount = validationResults.Count(r => !r.IsValid);

                progressForm.UpdateProgress($"\n\nValidation Complete!");
                progressForm.UpdateProgress($"✓ Perfect: {validCount}");
                progressForm.UpdateProgress($"⚠ With warnings: {warningCount}");
                progressForm.UpdateProgress($"✗ With errors: {errorCount}");

                progressForm.SetComplete();

                // Wait for user to close the progress form
                await Task.Run(() =>
                {
                    while (progressForm.Visible)
                    {
                        Thread.Sleep(100);
                    }
                });

                // Show detailed results
                var resultsForm = new ValidationResultsForm(validationResults);
                resultsForm.ShowDialog();
            }
            catch (Exception ex)
            {
                progressForm.UpdateProgress($"\nError: {ex.Message}");
                progressForm.SetComplete();
            }
        }

        private void clearDatabaseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "WARNING: This will delete ALL comics from the database!\n\n" +
                "This action cannot be undone. Are you sure you want to continue?",
                "Clear Database",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (result != DialogResult.Yes)
                return;

            // Double confirmation
            var confirm = MessageBox.Show(
                "This is your last chance!\n\n" +
                "All comic records will be permanently deleted from the database.\n" +
                "Comic files and cover images will NOT be deleted.\n\n" +
                "Continue with database clear?",
                "Final Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Exclamation,
                MessageBoxDefaultButton.Button2);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                // Clear all comics with a single DELETE (no need to load them first)
                int removedCount = _context.ComicBooks.ExecuteDelete();
                _context.ChangeTracker.Clear();

                // Clear all caches
                _allComics.Clear();
                ClearImageCache();

                MessageBox.Show(
                    $"Database cleared successfully!\n\n" +
                    $"{removedCount} comic records removed.",
                    "Database Cleared",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadFilterOptions();
                RefreshDisplay();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error clearing database:\n{ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void optimizeDatabaseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "This will optimize the database by:\n" +
                "• Vacuuming to reclaim unused space\n" +
                "• Rebuilding indexes for faster queries\n" +
                "• Analyzing statistics for query optimization\n\n" +
                "This may take a few moments. Continue?",
                "Optimize Database",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            var progressForm = new ImportProgressForm();
            var progress = new Progress<string>(msg => progressForm.UpdateProgress(msg));

            progressForm.Show();

            try
            {
                await Task.Run(() =>
                {
                    ((IProgress<string>)progress).Report("Optimizing database...");

                    var connection = _context.Database.GetDbConnection();
                    connection.Open();

                    // Get database size before optimization
                    using var sizeCmd = connection.CreateCommand();
                    sizeCmd.CommandText = "SELECT page_count * page_size as size FROM pragma_page_count(), pragma_page_size();";
                    long sizeBefore = (long)sizeCmd.ExecuteScalar();

                    ((IProgress<string>)progress).Report($"Database size before: {sizeBefore / 1024 / 1024} MB");

                    // Vacuum to reclaim space
                    ((IProgress<string>)progress).Report("Running VACUUM...");
                    using var vacuumCmd = connection.CreateCommand();
                    vacuumCmd.CommandText = "VACUUM;";
                    vacuumCmd.ExecuteNonQuery();

                    // Analyze for query optimization
                    ((IProgress<string>)progress).Report("Running ANALYZE...");
                    using var analyzeCmd = connection.CreateCommand();
                    analyzeCmd.CommandText = "ANALYZE;";
                    analyzeCmd.ExecuteNonQuery();

                    // Reindex
                    ((IProgress<string>)progress).Report("Rebuilding indexes...");
                    using var reindexCmd = connection.CreateCommand();
                    reindexCmd.CommandText = "REINDEX;";
                    reindexCmd.ExecuteNonQuery();

                    // Get database size after optimization
                    using var sizeCmd2 = connection.CreateCommand();
                    sizeCmd2.CommandText = "SELECT page_count * page_size as size FROM pragma_page_count(), pragma_page_size();";
                    long sizeAfter = (long)sizeCmd2.ExecuteScalar();

                    ((IProgress<string>)progress).Report($"Database size after: {sizeAfter / 1024 / 1024} MB");
                    ((IProgress<string>)progress).Report($"Space reclaimed: {(sizeBefore - sizeAfter) / 1024 / 1024} MB");

                    connection.Close();

                    ((IProgress<string>)progress).Report("\nOptimization complete!");
                });

                progressForm.SetComplete();

                await Task.Run(() =>
                {
                    while (progressForm.Visible)
                    {
                        Thread.Sleep(100);
                    }
                });
            }
            catch (Exception ex)
            {
                progressForm.UpdateProgress($"\nError: {ex.Message}");
                progressForm.SetComplete();
            }
        }

        private void clearCacheToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Calculate current cache sizes
            int memoryCacheCount = _imageCache.Count;
            long memoryCacheMB = _currentCacheMemoryBytes / (1024 * 1024);
            var diskStats = _diskCache.GetStatistics();

            var result = MessageBox.Show(
                "This will clear both memory and disk caches:\n\n" +
                $"Memory Cache:\n" +
                $"  • {memoryCacheCount} images cached\n" +
                $"  • {memoryCacheMB} MB in use\n\n" +
                $"Disk Cache:\n" +
                $"  • {diskStats.TotalFiles} thumbnail files\n" +
                $"  • {diskStats.TotalSizeMB}\n\n" +
                "Thumbnails will be regenerated when needed.\n\n" +
                "Continue?",
                "Clear All Caches",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                // Clear memory cache (this also disposes the grid and page cache)
                ClearImageCache();

                // Clear disk cache
                _diskCache.ClearCache();

                MessageBox.Show(
                    "All caches cleared successfully!\n\n" +
                    $"Memory cache: {memoryCacheCount} images removed\n" +
                    $"Disk cache: {diskStats.TotalFiles} files removed\n" +
                    $"Total space freed: {memoryCacheMB + diskStats.TotalFiles * 0.1} MB (estimated)",
                    "Caches Cleared",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // Refresh display to rebuild caches
                RefreshDisplay();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error clearing caches:\n{ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void rebuildCacheToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var allComicsForCache = _context.ComicBooks
                .AsNoTracking()
                .Where(c => c.CoverImagePath != "")
                .Select(c => c.CoverImagePath)
                .Distinct()
                .ToList();

            if (allComicsForCache.Count == 0)
            {
                MessageBox.Show(
                    "No comics found in database.\n\nImport some comics first!",
                    "Rebuild Cache",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show(
                $"This will rebuild the thumbnail cache for all {allComicsForCache.Count} cover images.\n\n" +
                "This process will:\n" +
                "• Clear the disk cache\n" +
                "• Pre-generate thumbnails at current zoom level\n" +
                "• Save thumbnails to disk for faster loading\n\n" +
                "This may take several minutes depending on collection size.\n\n" +
                "Continue?",
                "Rebuild Cache",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            var progressForm = new ImportProgressForm();
            var progress = new Progress<string>(msg => progressForm.UpdateProgress(msg));

            progressForm.Show();

            try
            {
                // Only the disk cache is rebuilt; thumbnails already in memory are still valid
                progressForm.UpdateProgress("Clearing disk cache...");
                _diskCache.ClearCache();

                progressForm.UpdateProgress($"\nRebuilding cache for {allComicsForCache.Count} cover images...\n");

                var (pictureWidth, pictureHeight) = GetThumbnailSize();
                int total = allComicsForCache.Count;

                int processed = 0;
                int succeeded = 0;
                int failed = 0;
                IProgress<string> progressReporter = progress;

                await Task.Run(() =>
                {
                    Parallel.ForEach(allComicsForCache, new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount }, coverPath =>
                    {
                        try
                        {
                            if (!File.Exists(coverPath))
                            {
                                Interlocked.Increment(ref failed);
                            }
                            else
                            {
                                // Decodes, resizes and writes the JPEG to the disk cache (no GDI+ image needed)
                                using var thumbnail = GenerateThumbnailBitmap(coverPath, pictureWidth, pictureHeight);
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
                            progressReporter.Report($"Progress: {done}/{total} ({done * 100 / total}%) - {Volatile.Read(ref succeeded)} succeeded, {Volatile.Read(ref failed)} failed");
                        }
                    });
                });

                progressForm.UpdateProgress($"\n\nCache rebuild complete!");
                progressForm.UpdateProgress($"Processed: {processed}");
                progressForm.UpdateProgress($"Succeeded: {succeeded}");
                progressForm.UpdateProgress($"Failed: {failed}");

                progressForm.SetComplete();

                await Task.Run(() =>
                {
                    while (progressForm.Visible)
                    {
                        Thread.Sleep(100);
                    }
                });
            }
            catch (Exception ex)
            {
                progressForm.UpdateProgress($"\nError: {ex.Message}");
                progressForm.SetComplete();
            }
        }

        private async void updateFileHashesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var allComics = _context.ComicBooks.ToList();

            if (allComics.Count == 0)
            {
                MessageBox.Show(
                    "No comics found in database.\n\nImport some comics first!",
                    "Update File Hashes",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            // Only comics without a hash are processed (re-hashing the whole library reads every byte again)
            var comicsToHash = allComics
                .Where(c => string.IsNullOrEmpty(c.FileHash) && !string.IsNullOrEmpty(c.FilePath))
                .ToList();
            int needsUpdate = comicsToHash.Count;

            if (needsUpdate == 0)
            {
                MessageBox.Show(
                    "All comics already have file hashes.",
                    "Update File Hashes",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show(
                $"This will compute file hashes for comics that do not have one yet.\n\n" +
                $"Total comics: {allComics.Count}\n" +
                $"Comics needing hash update: {needsUpdate}\n\n" +
                "File hashes are used for:\n" +
                "• Duplicate detection\n" +
                "• File integrity verification\n" +
                "• Smart import operations\n\n" +
                "This may take several minutes depending on collection size.\n\n" +
                "Continue?",
                "Update File Hashes",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            var progressForm = new ImportProgressForm();
            var progress = new Progress<string>(msg => progressForm.UpdateProgress(msg));

            progressForm.Show();

            try
            {
                progressForm.UpdateProgress($"Updating file hashes for {comicsToHash.Count} comics...\n");

                int processed = 0;
                int updated = 0;
                int skipped = 0;
                int failed = 0;

                await Task.Run(async () =>
                {
                    foreach (var comic in comicsToHash)
                    {
                        processed++;

                        // Skip if no file path or file doesn't exist
                        if (string.IsNullOrEmpty(comic.FilePath) || !File.Exists(comic.FilePath))
                        {
                            skipped++;
                            if (processed % 50 == 0)
                            {
                                ((IProgress<string>)progress).Report($"Progress: {processed}/{comicsToHash.Count} ({processed * 100 / comicsToHash.Count}%)");
                            }
                            continue;
                        }

                        try
                        {
                            // Compute file hash
                            var fileInfo = new FileInfo(comic.FilePath);
                            comic.FileSize = fileInfo.Length;
                            comic.FileHash = await FileHashService.ComputeFileHashAsync(comic.FilePath);
                            updated++;

                            // Update progress every 10 comics
                            if (processed % 10 == 0)
                            {
                                ((IProgress<string>)progress).Report($"Progress: {processed}/{comicsToHash.Count} ({processed * 100 / comicsToHash.Count}%) - {updated} updated, {skipped} skipped, {failed} failed");
                            }
                        }
                        catch (Exception ex)
                        {
                            failed++;
                            DebugLogger.LogException($"Error computing hash for {comic.Title} #{comic.IssueNumber} ({comic.FilePath})", ex);
                        }
                    }
                });

                // Save all changes to database
                progressForm.UpdateProgress("\nSaving changes to database...");
                await Task.Run(() => _context.SaveChanges());

                progressForm.UpdateProgress($"\n\nFile hash update complete!");
                progressForm.UpdateProgress($"Processed: {processed}");
                progressForm.UpdateProgress($"Updated: {updated}");
                progressForm.UpdateProgress($"Skipped: {skipped}");
                progressForm.UpdateProgress($"Failed: {failed}");

                progressForm.SetComplete();

                await Task.Run(() =>
                {
                    while (progressForm.Visible)
                    {
                        Thread.Sleep(100);
                    }
                });
            }
            catch (Exception ex)
            {
                progressForm.UpdateProgress($"\nError: {ex.Message}");
                progressForm.SetComplete();
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _isClosing = true;

            // Log final cache statistics
            if (_cacheStats.Hits + _cacheStats.Misses > 0)
            {
                DebugLogger.Log($"Final cache statistics - Hits: {_cacheStats.Hits}, Misses: {_cacheStats.Misses}, Hit rate: {_cacheStats.HitRate:F1}%, Evictions: {_cacheStats.Evictions}");
                DebugLogger.Log($"Peak cache memory usage: {_currentCacheMemoryBytes / (1024 * 1024)}MB");
            }

            // Clean up resize timer
            if (_resizeTimer != null)
            {
                _resizeTimer.Stop();
                _resizeTimer.Dispose();
                _resizeTimer = null;
            }

            if (_zoomTimer != null)
            {
                _zoomTimer.Stop();
                _zoomTimer.Dispose();
                _zoomTimer = null;
            }

            // Invalidate any in-flight prefetch, then dispose the grid, page cache and image cache
            _viewGeneration++;
            ClearImageCache();

            // Shared UI resources (safe to dispose now that no control uses them)
            _comicContextMenu?.Dispose();
            _seriesContextMenu?.Dispose();
            foreach (var font in _fonts.Values)
            {
                font.Dispose();
            }
            _fonts.Clear();

            _context.Dispose();
            base.OnFormClosing(e);
        }
    }
}
