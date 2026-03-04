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

        // Cache eviction optimization: Cache the set of in-use cache keys to avoid rebuilding on every thumbnail add
        private HashSet<string> _inUseCacheKeys = new HashSet<string>();
        private bool _inUseCacheKeysDirty = true; // Flag to rebuild cache when page cache changes

        // Resize handling
        private System.Windows.Forms.Timer? _resizeTimer;
        private Size _lastSize;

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

            // Initialize disk cache with library-specific path
            _diskCache = new ThumbnailDiskCache(library.ThumbnailCachePath);
            var diskCacheStats = _diskCache.GetStatistics();
            DebugLogger.Log($"Disk cache loaded: {diskCacheStats.TotalFiles} files ({diskCacheStats.TotalSizeMB})");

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

                // Clear page cache since page contents will change
                _pageCache.Clear();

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

        // Page caching methods for instant navigation
        private void CachePage(int pageNumber)
        {
            using var _ = PerformanceProfiler.Instance.Profile("Page.CachePage");

            if (pageNumber < 1 || pageNumber > _totalPages || _pageCache.ContainsKey(pageNumber))
                return;

            int skip = (pageNumber - 1) * _pageSize;
            var pageComics = _allComics.Skip(skip).Take(_pageSize).ToList();

            // Pre-load all thumbnails in parallel (much faster)
            PreloadPageThumbnails(pageComics);

            // Now create UI controls (thumbnails are already cached)
            var controls = new List<Control>(pageComics.Count); // Pre-size for efficiency
            int index = skip + 1;

            foreach (var comic in pageComics)
            {
                try
                {
                    var panel = CreateComicPanel(comic, index);
                    controls.Add(panel);
                }
                catch (Exception ex)
                {
                    DebugLogger.LogException($"Failed to create panel for comic #{index}: {comic.Title}", ex);
                }
                index++;
            }

            _pageCache[pageNumber] = controls;
            _inUseCacheKeysDirty = true; // Mark cache keys as needing rebuild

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

            // Clean up old pages outside the 3-page window
            CleanupPageCache(pageNumber);
        }

        // Pre-load thumbnails for a page in parallel (significant performance boost)
        private void PreloadPageThumbnails(List<ComicBook> comics)
        {
            using var _ = PerformanceProfiler.Instance.Profile("Page.PreloadThumbnails");

            int pictureWidth = (int)(160 * _thumbnailZoom / 100.0);
            int pictureHeight = (int)(220 * _thumbnailZoom / 100.0);

            // OPTIMIZED: Build list of comics needing thumbnails with cache key pre-computed
            var comicsToLoad = new List<(ComicBook Comic, string CacheKey)>();

            foreach (var comic in comics)
            {
                if (!string.IsNullOrEmpty(comic.CoverImagePath) && File.Exists(comic.CoverImagePath))
                {
                    string cacheKey = $"{comic.CoverImagePath}_{pictureWidth}x{pictureHeight}";
                    if (!_imageCache.ContainsKey(cacheKey))
                    {
                        comicsToLoad.Add((comic, cacheKey));
                    }
                }
            }

            if (comicsToLoad.Count == 0)
                return;

            // Load thumbnails in parallel (use all CPU cores)
            var loadedThumbnails = new System.Collections.Concurrent.ConcurrentBag<(string CacheKey, Image? Thumbnail, long MemorySize)>();

            Parallel.ForEach(comicsToLoad, new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount }, item =>
            {
                try
                {
                    var thumbnail = CreateThumbnailOptimized(item.Comic.CoverImagePath, pictureWidth, pictureHeight);
                    if (thumbnail != null)
                    {
                        long memorySize = thumbnail.Width * thumbnail.Height * 4;
                        loadedThumbnails.Add((item.CacheKey, thumbnail, memorySize));
                    }
                }
                catch (Exception ex)
                {
                    DebugLogger.LogException($"Error pre-loading thumbnail for {item.Comic.Title}", ex);
                }
            });

            // Add all loaded thumbnails to cache (on UI thread)
            foreach (var (cacheKey, thumbnail, memorySize) in loadedThumbnails)
            {
                if (thumbnail != null && !_imageCache.ContainsKey(cacheKey))
                {
                    // Pass pre-calculated memory size to avoid threading issues
                    var cachedWrapper = new CachedImage(thumbnail, memorySize);
                    EvictCacheIfNeeded(cachedWrapper.MemorySize);

                    var accessNode = _cacheAccessOrder.AddLast(cacheKey);
                    cachedWrapper.AccessNode = accessNode;
                    _imageCache[cacheKey] = cachedWrapper;
                    _currentCacheMemoryBytes += cachedWrapper.MemorySize;
                }
            }

            if (loadedThumbnails.Count > 0)
            {
                DebugLogger.Log($"Pre-loaded {loadedThumbnails.Count} thumbnails");
            }
        }

        private void CleanupPageCache(int currentPage)
        {
            // Keep only pages within the 3-page window: previous, current, next
            var pagesToKeep = new HashSet<int>
            {
                currentPage - 1,
                currentPage,
                currentPage + 1
            };

            var pagesToRemove = _pageCache.Keys.Where(p => !pagesToKeep.Contains(p)).ToList();

            foreach (var page in pagesToRemove)
            {
                DebugLogger.Log($"Disposing cached page {page}");

                // VISIBILITY OPTIMIZATION: Remove controls from FlowLayoutPanel before disposal
                foreach (var control in _pageCache[page])
                {
                    // Remove from FlowLayoutPanel
                    flowLayoutPanel.Controls.Remove(control);

                    // CRITICAL: Clear Image references from PictureBox controls before disposal
                    // This prevents "Parameter is not valid" exceptions when controls try to paint disposed images
                    foreach (Control child in control.Controls)
                    {
                        if (child is PictureBox pictureBox)
                        {
                            pictureBox.Image = null;
                        }
                    }

                    control.Dispose();
                }

                _pageCache.Remove(page);
                _inUseCacheKeysDirty = true; // Mark cache keys as needing rebuild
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
                    DebugLogger.Log($"Toggled visibility for page {pageNumber} ({controls.Count} comics)");
                }

                // Pre-cache adjacent pages in background (non-blocking)
                if (this.IsHandleCreated && !_isLoadingPages)
                {
                    _isLoadingPages = true;

                    // Use BeginInvoke for better async performance
                    Task.Run(() =>
                    {
                        try
                        {
                            // Cache previous page
                            if (pageNumber > 1 && !_pageCache.ContainsKey(pageNumber - 1))
                            {
                                try
                                {
                                    this.BeginInvoke(() => CachePage(pageNumber - 1));
                                }
                                catch { /* Silently skip if form is closing */ }
                            }

                            // Cache next page
                            if (pageNumber < _totalPages && !_pageCache.ContainsKey(pageNumber + 1))
                            {
                                try
                                {
                                    this.BeginInvoke(() => CachePage(pageNumber + 1));
                                }
                                catch { /* Silently skip if form is closing */ }
                            }
                        }
                        finally
                        {
                            _isLoadingPages = false;
                        }
                    });
                }
            }
            finally
            {
                flowLayoutPanel.ResumeLayout(true);
            }
        }

        private Image? LoadImageFromFile(string filePath)
        {
            try
            {
                string ext = Path.GetExtension(filePath).ToLower();

                if (ext == ".webp")
                {
                    // Use SkiaSharp for WebP
                    using var skBitmap = SKBitmap.Decode(filePath);
                    if (skBitmap == null)
                    {
                        DebugLogger.Log($"SkiaSharp failed to decode WebP: {filePath}");
                        return null;
                    }

                    // Convert SKBitmap to System.Drawing.Bitmap
                    var bitmap = new Bitmap(skBitmap.Width, skBitmap.Height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
                    var bmpData = bitmap.LockBits(
                        new Rectangle(0, 0, bitmap.Width, bitmap.Height),
                        System.Drawing.Imaging.ImageLockMode.WriteOnly,
                        bitmap.PixelFormat);

                    // Copy pixels from SKBitmap to Bitmap
                    IntPtr ptr = skBitmap.GetPixels();
                    int bytes = skBitmap.Width * skBitmap.Height * 4;
                    byte[] pixelData = new byte[bytes];
                    System.Runtime.InteropServices.Marshal.Copy(ptr, pixelData, 0, bytes);
                    System.Runtime.InteropServices.Marshal.Copy(pixelData, 0, bmpData.Scan0, bytes);

                    bitmap.UnlockBits(bmpData);
                    return bitmap;
                }
                else
                {
                    // Use standard Image.FromFile for other formats
                    return Image.FromFile(filePath);
                }
            }
            catch (Exception ex)
            {
                DebugLogger.LogException($"Error loading image from {filePath}", ex);
                return null;
            }
        }

        // Optimized thumbnail creation using SkiaSharp (faster than GDI+)
        // Now with disk cache support for persistent storage across app restarts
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

                // Disk cache miss - generate thumbnail
                using var skBitmap = SKBitmap.Decode(imagePath);
                if (skBitmap == null)
                    return null;

                // Calculate aspect-preserving dimensions
                double widthRatio = (double)targetWidth / skBitmap.Width;
                double heightRatio = (double)targetHeight / skBitmap.Height;
                double ratio = Math.Min(widthRatio, heightRatio);

                int newWidth = (int)(skBitmap.Width * ratio);
                int newHeight = (int)(skBitmap.Height * ratio);

                // Use SkiaSharp for fast, high-quality resizing
                var imageInfo = new SKImageInfo(newWidth, newHeight, SKColorType.Rgba8888, SKAlphaType.Premul);
                using var surface = SKSurface.Create(imageInfo);
                using var canvas = surface.Canvas;

                // Use high quality resize
                using var paint = new SKPaint
                {
                    FilterQuality = SKFilterQuality.High,
                    IsAntialias = true
                };

                canvas.Clear(SKColors.Transparent);
                canvas.DrawBitmap(skBitmap, SKRect.Create(newWidth, newHeight), paint);

                // Convert to System.Drawing.Bitmap
                using var image = surface.Snapshot();
                using var data = image.Encode(SKEncodedImageFormat.Png, 100);
                using var stream = new MemoryStream(data.ToArray());
                var thumbnail = Image.FromStream(stream);

                // Save to disk cache for next time (async to not block UI)
                Task.Run(() => _diskCache.SaveToCache(imagePath, targetWidth, targetHeight, thumbnail));

                return thumbnail;
            }
            catch (Exception ex)
            {
                DebugLogger.LogException($"Error creating optimized thumbnail from {imagePath}", ex);
                return null;
            }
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

        private void LoadComicBooks()
        {
            using var _ = PerformanceProfiler.Instance.Profile("Database.LoadComicBooks");

            // Suspend layout for better performance when adding many controls
            flowLayoutPanel.SuspendLayout();

            try
            {
                // ALWAYS clear FlowLayoutPanel when loading comics to prevent orphaned controls
                // This ensures a clean slate before pagination system takes over
                flowLayoutPanel.Controls.Clear();
                _lastDisplayedPage = -1; // Reset tracking when clearing all controls

                if (_currentViewMode == ViewMode.UniqueSeries && _currentSeriesFilter == null)
                {
                    // Show unique series view (not paginated, clear page cache)
                    _pageCache.Clear();
                    _inUseCacheKeysDirty = true;
                    LoadUniqueSeries();
                }
                else if (_currentSeriesFilter != null)
                {
                    // Show comics from a specific series (not paginated, clear page cache)
                    _pageCache.Clear();
                    _inUseCacheKeysDirty = true;
                    LoadSeriesComics(_currentSeriesFilter);
                }
                else
                {
                    // Show all comics with pagination using page cache
                    // Load all comics from database if not cached
                    if (_allComics.Count == 0 || _currentPage == 1)
                    {
                        using var __ = PerformanceProfiler.Instance.Profile("Database.QueryAllComics");

                        // Recalculate page size to ensure it's correct for current window dimensions
                        // (especially important on first load after import)
                        CalculatePageSize();

                        // OPTIMIZED: Use AsNoTracking() for read-only query (30-50% faster)
                        _allComics = _context.ComicBooks
                            .AsNoTracking()
                            .OrderBy(c => c.Title)
                            .ThenBy(c => c.IssueNumber)
                            .ToList();
                        _totalPages = (int)Math.Ceiling((double)_allComics.Count / _pageSize);

                        // Clear page cache when reloading all comics
                        _pageCache.Clear();
                        _inUseCacheKeysDirty = true;
                    }
                    else
                    {
                        // Recalculate total pages in case page size changed
                        _totalPages = (int)Math.Ceiling((double)_allComics.Count / _pageSize);
                    }

                    // Ensure current page is valid
                    _currentPage = Math.Clamp(_currentPage, 1, Math.Max(1, _totalPages));

                    // Update status bar immediately with pagination info
                    statusLabel.Text = $"Loading page {_currentPage} of {_totalPages}...";
                    Application.DoEvents(); // Update UI

                    // Show the current page using cache
                    int skip = (_currentPage - 1) * _pageSize;
                    int count = Math.Min(_pageSize, _allComics.Count - skip);

                    ShowCachedPage(_currentPage);

                    // Update status bar with pagination summary
                    string pageInfo = $"Page {_currentPage} of {_totalPages}";
                    string rangeInfo = $"Showing {skip + 1}-{Math.Min(skip + count, _allComics.Count)} of {_allComics.Count} comics";

                    // Update pagination label (always show total pages)
                    lblPageInfo.Text = $"Page {_currentPage} of {_totalPages}";
                    DebugLogger.Log($"Pagination: Page {_currentPage} of {_totalPages}, Page Size: {_pageSize}, Total Comics: {_allComics.Count}");

                    // Enable/disable pagination buttons
                    btnFirstPage.Enabled = _currentPage > 1;
                    btnPrevPage.Enabled = _currentPage > 1;
                    btnNextPage.Enabled = _currentPage < _totalPages;
                    btnLastPage.Enabled = _currentPage < _totalPages;

                    statusLabel.Text = $"{pageInfo} | {rangeInfo}";
                }
            }
            finally
            {
                flowLayoutPanel.ResumeLayout(true);
            }
        }

        private void LoadUniqueSeries()
        {
            using var _ = PerformanceProfiler.Instance.Profile("Database.LoadUniqueSeries");

            // Update status bar immediately
            statusLabel.Text = "Loading series...";
            Application.DoEvents();

            // OPTIMIZED: Use single optimized SQL query to get everything we need
            // This avoids the need for a second EF query and dictionary creation
            var connection = _context.Database.GetDbConnection();
            connection.Open();

            var seriesData = new List<(string Title, int Count, int FirstComicId)>();
            int totalComics = 0;

            try
            {
                // OPTIMIZED: Load minimal data and process in memory (fastest approach)
                // Simple SELECT with ORDER BY on indexed columns - no JOINs or subqueries
                using var command = connection.CreateCommand();
                command.CommandText = @"
                    SELECT Id, Title, IssueNumber
                    FROM ComicBooks
                    ORDER BY Title, IssueNumber";

                string? currentTitle = null;
                int count = 0;
                int? firstComicId = null;

                using (var profileQuery1 = PerformanceProfiler.Instance.Profile("Series.Query1_GroupByTitle"))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var id = reader.GetInt32(0);
                        var title = reader.GetString(1);

                        if (currentTitle != title)
                        {
                            // Save previous series
                            if (currentTitle != null && firstComicId.HasValue)
                            {
                                seriesData.Add((currentTitle, count, firstComicId.Value));
                            }

                            // Start new series
                            currentTitle = title;
                            count = 1;
                            firstComicId = id;
                        }
                        else
                        {
                            count++;
                        }
                    }

                    // Don't forget the last series
                    if (currentTitle != null && firstComicId.HasValue)
                    {
                        seriesData.Add((currentTitle, count, firstComicId.Value));
                    }
                }

                // Update status bar with count
                totalComics = seriesData.Sum(s => s.Count);
                statusLabel.Text = $"Loading {seriesData.Count} series ({totalComics} comics)...";
                Application.DoEvents();

                // Force garbage collection before loading many images
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();

                // Now load only the required first comics (in a single optimized query)
                var firstComicIds = seriesData.Select(s => s.FirstComicId).ToList();

                // Use raw SQL for faster loading - only get fields we need
                var firstComicsDict = new Dictionary<int, ComicBook>();

                using (var profileQuery2 = PerformanceProfiler.Instance.Profile("Series.Query2_LoadFirstComics"))
                {
                    using var comicCommand = connection.CreateCommand();
                    comicCommand.CommandText = $@"
                        SELECT Id, Title, IssueNumber, Publisher, Year, CoverImagePath
                        FROM ComicBooks
                        WHERE Id IN ({string.Join(",", firstComicIds)})";

                    using (var comicReader = comicCommand.ExecuteReader())
                    {
                        while (comicReader.Read())
                        {
                            var comic = new ComicBook
                            {
                                Id = comicReader.GetInt32(0),
                                Title = comicReader.GetString(1),
                                IssueNumber = comicReader.GetInt32(2),
                                Publisher = comicReader.GetString(3),
                                Year = comicReader.GetInt32(4),
                                CoverImagePath = comicReader.IsDBNull(5) ? "" : comicReader.GetString(5)
                            };
                            firstComicsDict[comic.Id] = comic;
                        }
                    }
                }

                // Create panels for each series
                using (var profilePanels = PerformanceProfiler.Instance.Profile("Series.CreatePanels"))
                {
                    // OPTIMIZATION: Suspend layout to prevent recalculation after each add
                    // This reduces 500 layout operations to 1, dramatically improving performance
                    flowLayoutPanel.SuspendLayout();
                    try
                    {
                        int index = 1;
                        foreach (var series in seriesData)
                        {
                            if (firstComicsDict.TryGetValue(series.FirstComicId, out var firstComic))
                            {
                                var panel = CreateSeriesPanel(firstComic, series.Count, index);
                                flowLayoutPanel.Controls.Add(panel);
                                index++;

                                // Update progress periodically (less frequently for speed)
                                if (index % 100 == 0)
                                {
                                    statusLabel.Text = $"Loading series: {index}/{seriesData.Count}...";
                                    Application.DoEvents();
                                }
                            }
                        }
                    }
                    finally
                    {
                        // Resume layout and perform single layout pass
                        flowLayoutPanel.ResumeLayout(true);
                    }
                }
            }
            finally
            {
                connection.Close();
            }

            // Update status bar with series count
            statusLabel.Text = $"Total Series: {seriesData.Count} | Total Comics: {totalComics}";

            // Update pagination label and disable buttons (not paginated in series view)
            lblPageInfo.Text = $"{seriesData.Count} series";
            btnFirstPage.Enabled = false;
            btnPrevPage.Enabled = false;
            btnNextPage.Enabled = false;
            btnLastPage.Enabled = false;
        }

        private void LoadSeriesComics(string seriesTitle)
        {
            // OPTIMIZED: Load all comics from a specific series with AsNoTracking()
            var comicBooks = _context.ComicBooks
                .AsNoTracking()
                .Where(c => c.Title == seriesTitle)
                .OrderBy(c => c.IssueNumber)
                .ToList();

            // Update status bar immediately
            statusLabel.Text = $"Loading {comicBooks.Count} comics from {seriesTitle}...";
            Application.DoEvents();

            // Force garbage collection before loading many images
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            int index = 1;
            foreach (var comic in comicBooks)
            {
                var panel = CreateComicPanel(comic, index);
                flowLayoutPanel.Controls.Add(panel);
                index++;

                // Update progress periodically
                if (index % 50 == 0)
                {
                    statusLabel.Text = $"Loading comics: {index}/{comicBooks.Count}...";
                    Application.DoEvents();
                }
            }

            // Update status bar with series count
            statusLabel.Text = $"Series: {seriesTitle} | Comics: {comicBooks.Count}";

            // Update pagination label and disable buttons (not paginated in single series view)
            lblPageInfo.Text = $"{comicBooks.Count} comics";
            btnFirstPage.Enabled = false;
            btnPrevPage.Enabled = false;
            btnNextPage.Enabled = false;
            btnLastPage.Enabled = false;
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

        private Panel CreateComicPanel(ComicBook comic, int index = 0)
        {
            using var _ = PerformanceProfiler.Instance.Profile("UI.CreateComicPanel");

            // Calculate sizes based on zoom level
            int baseWidth = 180;
            int baseHeight = 280;
            int basePictureWidth = 160;
            int basePictureHeight = 220;

            int panelWidth = (int)(baseWidth * _thumbnailZoom / 100.0);
            int panelHeight = (int)(baseHeight * _thumbnailZoom / 100.0);
            int pictureWidth = (int)(basePictureWidth * _thumbnailZoom / 100.0);
            int pictureHeight = (int)(basePictureHeight * _thumbnailZoom / 100.0);

            var panel = new Panel
            {
                Width = panelWidth,
                Height = panelHeight,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(10)
            };

            var pictureBox = new PictureBox
            {
                Width = pictureWidth,
                Height = pictureHeight,
                Location = new Point(10, 10),
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.FixedSingle
            };

            // Load cover image with caching
            if (!string.IsNullOrEmpty(comic.CoverImagePath) && File.Exists(comic.CoverImagePath))
            {
                using var __ = PerformanceProfiler.Instance.Profile("Image.LoadCoverImage");

                try
                {
                    // Create a cache key that includes the zoom level
                    string cacheKey = $"{comic.CoverImagePath}_{pictureWidth}x{pictureHeight}";
                    Image? cachedImage = null;

                    // Try to get from cache first with proper LRU tracking
                    if (_imageCache.TryGetValue(cacheKey, out var cachedImageWrapper))
                    {
                        using var ___ = PerformanceProfiler.Instance.Profile("Cache.ImageHit");

                        // Cache hit - update access order for true LRU
                        _cacheStats.Hits++;
                        UpdateCacheAccessOrder(cacheKey, cachedImageWrapper);
                        cachedImage = cachedImageWrapper.Image;

                        if (_globalSettings.VerboseDebugLogging)
                        {
                            DebugLogger.Log($"Cache hit for: {comic.Title} #{comic.IssueNumber} (Hit rate: {_cacheStats.HitRate:F1}%)");
                        }
                    }
                    else
                    {
                        using var ___ = PerformanceProfiler.Instance.Profile("Cache.ImageMiss");

                        // Cache miss - load and cache the image
                        _cacheStats.Misses++;

                        // Use optimized thumbnail creation (SkiaSharp is faster than GDI+)
                        using var ____ = PerformanceProfiler.Instance.Profile("Image.CreateThumbnail");

                        cachedImage = CreateThumbnailOptimized(comic.CoverImagePath, pictureWidth, pictureHeight);

                        if (cachedImage != null)
                        {
                            // Create cached image wrapper
                            var cachedWrapper = new CachedImage(cachedImage);

                            // Implement LRU cache eviction if cache is full (by count or memory)
                            EvictCacheIfNeeded(cachedWrapper.MemorySize);

                            // Add to cache with access tracking
                            var accessNode = _cacheAccessOrder.AddLast(cacheKey);
                            cachedWrapper.AccessNode = accessNode;
                            _imageCache[cacheKey] = cachedWrapper;
                            _currentCacheMemoryBytes += cachedWrapper.MemorySize;

                            if (_globalSettings.VerboseDebugLogging)
                            {
                                DebugLogger.Log($"Loaded and cached thumbnail: {comic.Title} #{comic.IssueNumber}");
                            }
                        }
                        else
                        {
                            DebugLogger.Log($"Failed to load cover image: {comic.CoverImagePath}");
                            pictureBox.BackColor = Color.LightGray;
                        }
                    }

                    // Set the image reference if we successfully loaded/cached it
                    if (cachedImage != null)
                    {
                        try
                        {
                            pictureBox.Image = cachedImage;
                        }
                        catch (Exception ex)
                        {
                            DebugLogger.LogException($"Failed to set PictureBox image for comic #{index}: {comic.Title}", ex);
                            pictureBox.BackColor = Color.LightGray;
                        }
                    }
                    else
                    {
                        pictureBox.BackColor = Color.LightGray;
                    }
                }
                catch (Exception ex)
                {
                    DebugLogger.LogException($"Loading cover image for '{comic.Title} #{comic.IssueNumber}' (comic #{index})", ex);
                    pictureBox.BackColor = Color.LightGray;
                }
            }
            else
            {
                if (_globalSettings.VerboseDebugLogging && string.IsNullOrEmpty(comic.CoverImagePath))
                {
                    DebugLogger.Log($"No cover path for: {comic.Title} #{comic.IssueNumber}");
                }
                else if (_globalSettings.VerboseDebugLogging)
                {
                    DebugLogger.Log($"Cover file not found: {comic.CoverImagePath}");
                }
                pictureBox.BackColor = Color.LightGray;

                // Add a placeholder label when no image
                var noImageLabel = new Label
                {
                    Text = "No\nImage",
                    TextAlign = ContentAlignment.MiddleCenter,
                    Dock = DockStyle.Fill,
                    ForeColor = Color.Gray,
                    Font = new Font("Segoe UI", 10, FontStyle.Bold)
                };
                pictureBox.Controls.Add(noImageLabel);
            }

            // Add error handling for potential GDI resource exhaustion
            if (pictureBox.Image == null && !string.IsNullOrEmpty(comic.CoverImagePath))
            {
                DebugLogger.Log($"WARNING: Failed to load image for comic #{index}: {comic.Title} #{comic.IssueNumber}");
                pictureBox.BackColor = Color.FromArgb(255, 230, 230); // Light red tint for errors
                var errorLabel = new Label
                {
                    Text = "⚠\nLoad\nError",
                    TextAlign = ContentAlignment.MiddleCenter,
                    Dock = DockStyle.Fill,
                    ForeColor = Color.DarkRed,
                    Font = new Font("Segoe UI", 8, FontStyle.Bold)
                };
                pictureBox.Controls.Add(errorLabel);
            }

            int labelY = pictureHeight + 15;
            int fontSize = Math.Max(7, (int)(9 * _thumbnailZoom / 100.0));

            var label = new Label
            {
                Text = $"{comic.Title} #{comic.IssueNumber}",
                Location = new Point(5, labelY),
                Width = panelWidth - 10,
                Height = panelHeight - labelY - 5,
                TextAlign = ContentAlignment.TopCenter,
                Font = new Font("Segoe UI", fontSize, FontStyle.Bold)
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
                    Font = new Font("Segoe UI", indexFontSize, FontStyle.Bold),
                    Padding = new Padding(4, 2, 4, 2),
                    TextAlign = ContentAlignment.MiddleCenter
                };
                panel.Controls.Add(indexLabel);
                indexLabel.BringToFront();
            }

            panel.Controls.Add(pictureBox);
            panel.Controls.Add(label);
            panel.Tag = comic;
            panel.Cursor = Cursors.Hand;

            // Add checkbox for selection mode
            if (_selectionMode)
            {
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

            var contextMenu = new ContextMenuStrip();
            var readItem = new ToolStripMenuItem("Read Comic");
            readItem.Click += (s, e) => OpenComicReader(comic);
            var metadataItem = new ToolStripMenuItem("View Metadata");
            metadataItem.Click += (s, e) => ShowMetadata(comic);
            var editItem = new ToolStripMenuItem("Edit");
            editItem.Click += (s, e) => EditComicBook(comic);
            var deleteItem = new ToolStripMenuItem("Delete");
            deleteItem.Click += (s, e) => DeleteComicBook(comic);
            contextMenu.Items.Add(readItem);
            contextMenu.Items.Add(metadataItem);
            contextMenu.Items.Add(new ToolStripSeparator());
            contextMenu.Items.Add(editItem);
            contextMenu.Items.Add(deleteItem);
            panel.ContextMenuStrip = contextMenu;

            return panel;
        }

        private Panel CreateSeriesPanel(ComicBook representativeComic, int totalCount, int index = 0)
        {
            // Calculate sizes based on zoom level
            int baseWidth = 180;
            int baseHeight = 280;
            int basePictureWidth = 160;
            int basePictureHeight = 220;

            int panelWidth = (int)(baseWidth * _thumbnailZoom / 100.0);
            int panelHeight = (int)(baseHeight * _thumbnailZoom / 100.0);
            int pictureWidth = (int)(basePictureWidth * _thumbnailZoom / 100.0);
            int pictureHeight = (int)(basePictureHeight * _thumbnailZoom / 100.0);

            var panel = new Panel
            {
                Width = panelWidth,
                Height = panelHeight,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(10),
                BackColor = Color.FromArgb(250, 250, 255) // Slight blue tint to distinguish series view
            };

            var pictureBox = new PictureBox
            {
                Width = pictureWidth,
                Height = pictureHeight,
                Location = new Point(10, 10),
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.FixedSingle
            };

            // Load cover image (same as comic panel)
            if (!string.IsNullOrEmpty(representativeComic.CoverImagePath) && File.Exists(representativeComic.CoverImagePath))
            {
                try
                {
                    string cacheKey = $"{representativeComic.CoverImagePath}_{pictureWidth}x{pictureHeight}";
                    Image? cachedImage = null;

                    // Try to get from cache first with proper LRU tracking
                    if (_imageCache.TryGetValue(cacheKey, out var cachedImageWrapper))
                    {
                        // Cache hit - update access order for true LRU
                        _cacheStats.Hits++;
                        UpdateCacheAccessOrder(cacheKey, cachedImageWrapper);
                        cachedImage = cachedImageWrapper.Image;
                    }
                    else
                    {
                        // Cache miss - load and cache the image
                        _cacheStats.Misses++;
                        // Use optimized thumbnail creation
                        cachedImage = CreateThumbnailOptimized(representativeComic.CoverImagePath, pictureWidth, pictureHeight);

                        if (cachedImage != null)
                        {
                            // Create cached image wrapper
                            var cachedWrapper = new CachedImage(cachedImage);

                            // Implement LRU cache eviction if cache is full (by count or memory)
                            EvictCacheIfNeeded(cachedWrapper.MemorySize);

                            // Add to cache with access tracking
                            var accessNode = _cacheAccessOrder.AddLast(cacheKey);
                            cachedWrapper.AccessNode = accessNode;
                            _imageCache[cacheKey] = cachedWrapper;
                            _currentCacheMemoryBytes += cachedWrapper.MemorySize;
                        }
                        else
                        {
                            pictureBox.BackColor = Color.LightGray;
                        }
                    }

                    if (cachedImage != null)
                    {
                        pictureBox.Image = cachedImage;
                    }
                    else
                    {
                        pictureBox.BackColor = Color.LightGray;
                    }
                }
                catch (Exception ex)
                {
                    DebugLogger.LogException($"Loading cover image for series '{representativeComic.Title}'", ex);
                    pictureBox.BackColor = Color.LightGray;
                }
            }
            else
            {
                pictureBox.BackColor = Color.LightGray;
            }

            int labelY = pictureHeight + 15;
            int fontSize = Math.Max(7, (int)(9 * _thumbnailZoom / 100.0));

            var label = new Label
            {
                Text = $"{representativeComic.Title}\n({totalCount} issue{(totalCount != 1 ? "s" : "")})",
                Location = new Point(5, labelY),
                Width = panelWidth - 10,
                Height = panelHeight - labelY - 5,
                TextAlign = ContentAlignment.TopCenter,
                Font = new Font("Segoe UI", fontSize, FontStyle.Bold)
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
                    Font = new Font("Segoe UI", indexFontSize, FontStyle.Bold),
                    Padding = new Padding(4, 2, 4, 2),
                    TextAlign = ContentAlignment.MiddleCenter
                };
                panel.Controls.Add(indexLabel);
                indexLabel.BringToFront();
            }

            panel.Controls.Add(pictureBox);
            panel.Controls.Add(label);
            panel.Tag = representativeComic.Title; // Store series title
            panel.Cursor = Cursors.Hand;

            // Double-click to view series
            panel.DoubleClick += (s, e) => ViewSeries(representativeComic.Title);
            pictureBox.DoubleClick += (s, e) => ViewSeries(representativeComic.Title);
            label.DoubleClick += (s, e) => ViewSeries(representativeComic.Title);

            var contextMenu = new ContextMenuStrip();
            var viewSeriesItem = new ToolStripMenuItem($"View Series ({totalCount} issues)");
            viewSeriesItem.Click += (s, e) => ViewSeries(representativeComic.Title);
            contextMenu.Items.Add(viewSeriesItem);

            var findMissingItem = new ToolStripMenuItem("Find Missing Issues");
            findMissingItem.Click += async (s, e) => await FindMissingIssuesAsync(representativeComic.Title);
            contextMenu.Items.Add(findMissingItem);

            panel.ContextMenuStrip = contextMenu;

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

            if (_allComics.Count == 0)
            {
                // No comics loaded, use full load
                LoadComicBooks();
                return;
            }

            // Show the cached page
            ShowCachedPage(_currentPage);

            // Update pagination UI elements
            int skip = (_currentPage - 1) * _pageSize;
            int count = Math.Min(_pageSize, _allComics.Count - skip);

            string pageInfo = $"Page {_currentPage} of {_totalPages}";
            string rangeInfo = $"Showing {skip + 1}-{Math.Min(skip + count, _allComics.Count)} of {_allComics.Count} comics";

            lblPageInfo.Text = pageInfo;
            statusLabel.Text = $"{pageInfo} | {rangeInfo}";

            // Enable/disable pagination buttons
            btnFirstPage.Enabled = _currentPage > 1;
            btnPrevPage.Enabled = _currentPage > 1;
            btnNextPage.Enabled = _currentPage < _totalPages;
            btnLastPage.Enabled = _currentPage < _totalPages;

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
                _context.SaveChanges();
                LoadFilterOptions();
                RefreshDisplay();
            }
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
                            _context.SaveChanges();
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
                            _context.SaveChanges();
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
            // Return the list of comics currently displayed (respecting filters)
            var query = _context.ComicBooks.AsQueryable();

            // Check if filters are applied
            bool hasFilters = cmbFilterPublisher.SelectedIndex > 0 ||
                             cmbFilterYear.SelectedIndex > 0 ||
                             cmbFilterCondition.SelectedIndex > 0 ||
                             !string.IsNullOrWhiteSpace(txtSearch.Text);

            if (hasFilters)
            {
                // Apply search text filter
                string searchText = txtSearch.Text.ToLower();
                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    query = query.Where(c => c.Title.ToLower().Contains(searchText) ||
                                            c.Publisher.ToLower().Contains(searchText));
                }

                // Apply publisher filter
                if (cmbFilterPublisher.SelectedIndex > 0)
                {
                    string selectedPublisher = cmbFilterPublisher.SelectedItem?.ToString() ?? string.Empty;
                    query = query.Where(c => c.Publisher == selectedPublisher);
                }

                // Apply year filter
                if (cmbFilterYear.SelectedIndex > 0)
                {
                    if (int.TryParse(cmbFilterYear.SelectedItem?.ToString(), out int selectedYear))
                    {
                        query = query.Where(c => c.Year == selectedYear);
                    }
                }

                // Apply condition filter
                if (cmbFilterCondition.SelectedIndex > 0)
                {
                    string selectedCondition = cmbFilterCondition.SelectedItem?.ToString() ?? string.Empty;
                    query = query.Where(c => c.Condition == selectedCondition);
                }
            }

            return query.OrderBy(c => c.Title).ThenBy(c => c.IssueNumber).ToList();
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
                // Remove all cached versions of this comic's cover (at different zoom levels)
                if (!string.IsNullOrEmpty(comic.CoverImagePath))
                {
                    // Clear memory cache
                    var cacheKeysToRemove = _imageCache.Keys
                        .Where(k => k.StartsWith(comic.CoverImagePath + "_"))
                        .ToList();

                    foreach (var key in cacheKeysToRemove)
                    {
                        if (_imageCache.TryGetValue(key, out var cachedImage))
                        {
                            _currentCacheMemoryBytes -= cachedImage.MemorySize;
                            cachedImage.Image?.Dispose();

                            // Remove from access order tracking
                            if (cachedImage.AccessNode != null)
                            {
                                _cacheAccessOrder.Remove(cachedImage.AccessNode);
                            }
                        }
                        _imageCache.Remove(key);
                    }

                    // Clear disk cache
                    _diskCache.InvalidateCacheForFile(comic.CoverImagePath);
                }

                _context.ComicBooks.Remove(comic);
                _context.SaveChanges();
                LoadFilterOptions();
                RefreshDisplay();
            }
        }

        private void RefreshDisplay()
        {
            // Reset to page 1 when refreshing display
            _currentPage = 1;
            _allComics.Clear(); // Force reload of comics
            _lastDisplayedPage = -1; // Reset last displayed page tracking

            // Clear page cache and remove all controls for clean refresh
            foreach (var pageControls in _pageCache.Values)
            {
                foreach (var control in pageControls)
                {
                    if (flowLayoutPanel.Controls.Contains(control))
                    {
                        flowLayoutPanel.Controls.Remove(control);
                    }
                    control.Dispose();
                }
            }
            _pageCache.Clear();
            _inUseCacheKeysDirty = true; // Mark cache keys as needing rebuild

            // Check if filters are applied
            bool hasFilters = cmbFilterPublisher.SelectedIndex > 0 ||
                             cmbFilterYear.SelectedIndex > 0 ||
                             cmbFilterCondition.SelectedIndex > 0 ||
                             !string.IsNullOrWhiteSpace(txtSearch.Text);

            if (hasFilters)
            {
                ApplyFilters();
            }
            else
            {
                LoadComicBooks();
            }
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
            LoadComicBooks();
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
            LoadComicBooks();
        }

        private void trackBarZoom_Scroll(object sender, EventArgs e)
        {
            _thumbnailZoom = trackBarZoom.Value;

            // Update the zoom label to show percentage
            lblZoom.Text = $"Zoom: {_thumbnailZoom}%";

            // Save zoom level to settings
            _settings.ThumbnailZoomLevel = _thumbnailZoom;
            _settings.Save();

            // Recalculate page size based on new zoom
            CalculatePageSize();

            // Clear both image cache and page cache when zoom changes to force reload at new size
            // Note: Disk cache remains intact and will provide thumbnails at new zoom level
            ClearImageCache();
            _pageCache.Clear();
            _inUseCacheKeysDirty = true; // Mark cache keys as needing rebuild after zoom change

            // Refresh the display with new sizes and page size
            if (flowLayoutPanel.Controls.Count > 0)
            {
                RefreshDisplay();
            }
        }

        private void UpdateCacheAccessOrder(string cacheKey, CachedImage cachedImage)
        {
            // Move to end of access list (most recently used)
            if (cachedImage.AccessNode != null)
            {
                _cacheAccessOrder.Remove(cachedImage.AccessNode);
            }

            var newNode = _cacheAccessOrder.AddLast(cacheKey);
            cachedImage.AccessNode = newNode;
            cachedImage.LastAccessed = DateTime.Now;
        }

        private void EvictCacheIfNeeded(long newImageMemorySize)
        {
            // Evict images until we have room for the new image
            long maxMemoryBytes = MAX_CACHE_MEMORY_MB * 1024 * 1024;

            // PERFORMANCE OPTIMIZATION: Only rebuild inUseCacheKeys when page cache changes
            // This prevents iterating through all cached controls (up to 72) for every thumbnail add
            if (_inUseCacheKeysDirty)
            {
                _inUseCacheKeys.Clear();

                int pictureWidth = (int)(160 * _thumbnailZoom / 100.0);
                int pictureHeight = (int)(220 * _thumbnailZoom / 100.0);

                foreach (var pageControls in _pageCache.Values)
                {
                    foreach (var control in pageControls)
                    {
                        if (!control.IsDisposed && control.Tag is ComicBook comic && !string.IsNullOrEmpty(comic.CoverImagePath))
                        {
                            string cacheKey = $"{comic.CoverImagePath}_{pictureWidth}x{pictureHeight}";
                            _inUseCacheKeys.Add(cacheKey);
                        }
                    }
                }

                _inUseCacheKeysDirty = false;
            }

            while (_imageCache.Count >= MAX_CACHE_SIZE || 
                   (_currentCacheMemoryBytes + newImageMemorySize) > maxMemoryBytes)
            {
                if (_cacheAccessOrder.First == null)
                    break;

                // Remove least recently used image (first in list)
                var oldestKey = _cacheAccessOrder.First.Value;

                // Skip evicting images that are currently in use by cached page controls
                if (_inUseCacheKeys.Contains(oldestKey))
                {
                    // Move to end to try next oldest
                    _cacheAccessOrder.RemoveFirst();
                    _cacheAccessOrder.AddLast(oldestKey);

                    // If we've cycled through all entries and all are in use, we need to break
                    // to avoid infinite loop (we'll exceed cache size temporarily)
                    if (_cacheAccessOrder.Last?.Value == oldestKey)
                    {
                        DebugLogger.Log($"Warning: Cache is full but all images are in use. Allowing temporary cache size increase.");
                        break;
                    }
                    continue;
                }

                _cacheAccessOrder.RemoveFirst();

                if (_imageCache.TryGetValue(oldestKey, out var oldCachedImage))
                {
                    _currentCacheMemoryBytes -= oldCachedImage.MemorySize;
                    oldCachedImage.Image?.Dispose();
                    _imageCache.Remove(oldestKey);
                    _cacheStats.Evictions++;

                    if (_globalSettings.VerboseDebugLogging)
                    {
                        DebugLogger.Log($"Evicted cache entry: {oldestKey} (Memory: {oldCachedImage.MemorySize / 1024}KB, Total cache: {_currentCacheMemoryBytes / (1024 * 1024)}MB)");
                    }
                }
            }
        }

        private void ClearImageCache()
        {
            // CRITICAL: Clear all PictureBox.Image references in cached pages first
            // This prevents "Parameter is not valid" exceptions when images are disposed
            foreach (var pageControls in _pageCache.Values)
            {
                foreach (var control in pageControls)
                {
                    if (!control.IsDisposed)
                    {
                        foreach (Control child in control.Controls)
                        {
                            if (child is PictureBox pictureBox)
                            {
                                pictureBox.Image = null;
                            }
                        }
                    }
                }
            }

            // Now safe to dispose cached images
            foreach (var cachedImage in _imageCache.Values)
            {
                cachedImage?.Image?.Dispose();
            }
            _imageCache.Clear();
            _cacheAccessOrder.Clear();
            _currentCacheMemoryBytes = 0;

            // Log final statistics before clearing
            if (_globalSettings.VerboseDebugLogging && (_cacheStats.Hits + _cacheStats.Misses) > 0)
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
            RefreshDisplay();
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

            RefreshDisplay();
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
            // Suspend layout for better performance
            flowLayoutPanel.SuspendLayout();

            try
            {
                flowLayoutPanel.Controls.Clear();

                var query = _context.ComicBooks.AsQueryable();

                // Apply series filter if viewing a specific series
                if (_currentSeriesFilter != null)
                {
                    query = query.Where(c => c.Title == _currentSeriesFilter);
                }

                // Apply search text filter
                string searchText = txtSearch.Text.ToLower();
                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    query = query.Where(c => c.Title.ToLower().Contains(searchText) ||
                                            c.Publisher.ToLower().Contains(searchText));
                }

                // Apply publisher filter
                if (cmbFilterPublisher.SelectedIndex > 0)
                {
                    string selectedPublisher = cmbFilterPublisher.SelectedItem?.ToString() ?? string.Empty;
                    query = query.Where(c => c.Publisher == selectedPublisher);
                }

                // Apply year filter
                if (cmbFilterYear.SelectedIndex > 0)
                {
                    if (int.TryParse(cmbFilterYear.SelectedItem?.ToString(), out int selectedYear))
                    {
                        query = query.Where(c => c.Year == selectedYear);
                    }
                }

                // Apply condition filter
                if (cmbFilterCondition.SelectedIndex > 0)
                {
                    string selectedCondition = cmbFilterCondition.SelectedItem?.ToString() ?? string.Empty;
                    query = query.Where(c => c.Condition == selectedCondition);
                }

                var comicBooks = query
                    .OrderBy(c => c.Title)
                    .ThenBy(c => c.IssueNumber)
                    .ToList();

                foreach (var comic in comicBooks)
                {
                    var panel = CreateComicPanel(comic);
                    flowLayoutPanel.Controls.Add(panel);
                }

                // Show result count
                if (comicBooks.Count == 0)
                {
                    var noResultsLabel = new Label
                    {
                        Text = "No comics match the selected filters.",
                        Font = new Font("Segoe UI", 12, FontStyle.Italic),
                        ForeColor = Color.Gray,
                        AutoSize = true,
                        Margin = new Padding(20)
                    };
                    flowLayoutPanel.Controls.Add(noResultsLabel);
                }
            }
            finally
            {
                flowLayoutPanel.ResumeLayout(true);
            }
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

                LoadComicBooks();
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

                LoadComicBooks();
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
                // Run the scan on background thread
                var importer = new CbrImporter(_settings);
                var comics = await importer.ScanFolderAsync(folderToScan, progress);

                progressForm.UpdateProgress($"\nFound {comics.Count} comic books.");
                progressForm.UpdateProgress("Checking for duplicates...");

                int added = 0;
                int skipped = 0;
                int duplicatesHash = 0;

                // Database operations on UI thread
                foreach (var comic in comics)
                {
                    // DUPLICATE CHECK: First check by file hash (fast and accurate)
                    ComicBook? duplicate = null;

                    if (!string.IsNullOrEmpty(comic.FileHash))
                    {
                        duplicate = await FileHashService.CheckForDuplicateAsync(comic.FilePath, _context);

                        if (duplicate != null)
                        {
                            progressForm.UpdateProgress($"Duplicate detected (hash match): {comic.Title} #{comic.IssueNumber} (same as #{duplicate.Id})");
                            duplicatesHash++;
                            skipped++;
                            continue;
                        }
                    }

                    // Fallback: Check by metadata (title, issue, publisher) for comics without hash
                    var existing = await _context.ComicBooks.FirstOrDefaultAsync(c =>
                        c.Title == comic.Title &&
                        c.IssueNumber == comic.IssueNumber &&
                        c.Publisher == comic.Publisher);

                    if (existing == null)
                    {
                        _context.ComicBooks.Add(comic);
                        added++;
                    }
                    else
                    {
                        progressForm.UpdateProgress($"Duplicate detected (metadata match): {comic.Title} #{comic.IssueNumber}");
                        skipped++;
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
                LoadComicBooks();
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
                // Clear all comics
                var allComics = _context.ComicBooks.ToList();
                _context.ComicBooks.RemoveRange(allComics);
                _context.SaveChanges();

                // Clear all caches
                _allComics.Clear();
                _pageCache.Clear();
                _inUseCacheKeysDirty = true; // Mark cache keys as needing rebuild
                ClearImageCache();

                MessageBox.Show(
                    $"Database cleared successfully!\n\n" +
                    $"{allComics.Count} comic records removed.",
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
                // Clear memory cache
                ClearImageCache();

                // Clear page cache
                foreach (var pageControls in _pageCache.Values)
                {
                    foreach (var control in pageControls)
                    {
                        if (flowLayoutPanel.Controls.Contains(control))
                        {
                            flowLayoutPanel.Controls.Remove(control);
                        }
                        control.Dispose();
                    }
                }
                _pageCache.Clear();
                _inUseCacheKeysDirty = true; // Mark cache keys as needing rebuild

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
            var allComicsForCache = _context.ComicBooks.ToList();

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
                $"This will rebuild the thumbnail cache for all {allComicsForCache.Count} comics.\n\n" +
                "This process will:\n" +
                "• Clear existing caches\n" +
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
                // Clear existing caches first
                progressForm.UpdateProgress("Clearing existing caches...");
                ClearImageCache();
                _diskCache.ClearCache();

                progressForm.UpdateProgress($"\nRebuilding cache for {allComicsForCache.Count} comics...\n");

                int pictureWidth = (int)(160 * _thumbnailZoom / 100.0);
                int pictureHeight = (int)(220 * _thumbnailZoom / 100.0);

                int processed = 0;
                int succeeded = 0;
                int failed = 0;

                await Task.Run(() =>
                {
                    foreach (var comic in allComicsForCache)
                    {
                        processed++;

                        if (string.IsNullOrEmpty(comic.CoverImagePath) || !File.Exists(comic.CoverImagePath))
                        {
                            if (processed % 50 == 0)
                            {
                                ((IProgress<string>)progress).Report($"Progress: {processed}/{allComicsForCache.Count} ({processed * 100 / allComicsForCache.Count}%)");
                            }
                            continue;
                        }

                        try
                        {
                            // Generate thumbnail
                            var thumbnail = CreateThumbnailOptimized(comic.CoverImagePath, pictureWidth, pictureHeight);

                            if (thumbnail != null)
                            {
                                thumbnail.Dispose(); // Already saved to disk by CreateThumbnailOptimized
                                succeeded++;
                            }
                            else
                            {
                                failed++;
                            }

                            // Update progress every 10 comics
                            if (processed % 10 == 0)
                            {
                                ((IProgress<string>)progress).Report($"Progress: {processed}/{allComicsForCache.Count} ({processed * 100 / allComicsForCache.Count}%) - {succeeded} succeeded, {failed} failed");
                            }
                        }
                        catch (Exception ex)
                        {
                            failed++;
                            DebugLogger.LogException($"Error caching thumbnail for {comic.Title} #{comic.IssueNumber}", ex);
                        }
                    }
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

            // Count how many comics need hash updates
            int needsUpdate = allComics.Count(c => string.IsNullOrEmpty(c.FileHash) && !string.IsNullOrEmpty(c.FilePath) && File.Exists(c.FilePath));

            var result = MessageBox.Show(
                $"This will compute file hashes for all comics in your collection.\n\n" +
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
                progressForm.UpdateProgress($"Updating file hashes for {allComics.Count} comics...\n");

                int processed = 0;
                int updated = 0;
                int skipped = 0;
                int failed = 0;

                await Task.Run(async () =>
                {
                    foreach (var comic in allComics)
                    {
                        processed++;

                        // Skip if no file path or file doesn't exist
                        if (string.IsNullOrEmpty(comic.FilePath) || !File.Exists(comic.FilePath))
                        {
                            skipped++;
                            if (processed % 50 == 0)
                            {
                                ((IProgress<string>)progress).Report($"Progress: {processed}/{allComics.Count} ({processed * 100 / allComics.Count}%)");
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
                                ((IProgress<string>)progress).Report($"Progress: {processed}/{allComics.Count} ({processed * 100 / allComics.Count}%) - {updated} updated, {skipped} skipped, {failed} failed");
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

            // Clean up image cache
            ClearImageCache();

            // Clean up page cache
            foreach (var page in _pageCache.Values)
            {
                foreach (var control in page)
                {
                    control.Dispose();
                }
            }
            _pageCache.Clear();

            _context.Dispose();
            base.OnFormClosing(e);
        }
    }
}
