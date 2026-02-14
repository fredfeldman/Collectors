using Microsoft.EntityFrameworkCore;
using SkiaSharp;

namespace ComicBookCollector
{
    public partial class Form1 : Form
    {
        private ComicBookContext _context;
        private AppSettings _settings;
        private int _thumbnailZoom = 100; // Percentage zoom level (50-300%)
        private Dictionary<string, Image> _imageCache = new Dictionary<string, Image>();
        private const int MAX_CACHE_SIZE = 100; // Maximum number of images to cache
        private Queue<string> _cacheAccessOrder = new Queue<string>(); // Track access order for LRU
        // Note: We don't dispose cached images during operation to avoid issues with shared references
        // They will be disposed when the form closes

        // View mode tracking
        private enum ViewMode { AllComics, UniqueSeries }
        private ViewMode _currentViewMode = ViewMode.AllComics;
        private string? _currentSeriesFilter = null;  // When viewing a specific series

        // Selection mode tracking
        private bool _selectionMode = false;
        private HashSet<int> _selectedComicIds = new HashSet<int>();

        public Form1()
        {
            InitializeComponent();
            _context = new ComicBookContext();
            _context.Database.EnsureCreated();
            EnsureSchemaUpdated();
            _settings = AppSettings.Load();

            // Load zoom level from settings
            _thumbnailZoom = _settings.ThumbnailZoomLevel;
            trackBarZoom.Value = _thumbnailZoom;
            lblZoom.Text = $"Zoom: {_thumbnailZoom}%";

            LoadFilterOptions();
            LoadComicBooks();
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
                    { "CoverDate", "TEXT NOT NULL DEFAULT ''" }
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

                connection.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating database schema: {ex.Message}", 
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LoadComicBooks()
        {
            // Suspend layout for better performance when adding many controls
            flowLayoutPanel.SuspendLayout();

            try
            {
                flowLayoutPanel.Controls.Clear();

                if (_currentViewMode == ViewMode.UniqueSeries && _currentSeriesFilter == null)
                {
                    // Show unique series view
                    LoadUniqueSeries();
                }
                else if (_currentSeriesFilter != null)
                {
                    // Show comics from a specific series
                    LoadSeriesComics(_currentSeriesFilter);
                }
                else
                {
                    // Show all comics (default)
                    var comicBooks = _context.ComicBooks.OrderBy(c => c.Title).ThenBy(c => c.IssueNumber).ToList();

                    // Force garbage collection before loading many images
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                    GC.Collect();

                    foreach (var comic in comicBooks)
                    {
                        var panel = CreateComicPanel(comic);
                        flowLayoutPanel.Controls.Add(panel);
                    }
                }
            }
            finally
            {
                flowLayoutPanel.ResumeLayout(true);
            }
        }

        private void LoadUniqueSeries()
        {
            // Group comics by title and get the first comic from each series
            var uniqueSeries = _context.ComicBooks
                .GroupBy(c => c.Title)
                .Select(g => new
                {
                    Title = g.Key,
                    Count = g.Count(),
                    FirstComic = g.OrderBy(c => c.IssueNumber).First()
                })
                .OrderBy(s => s.Title)
                .ToList();

            // Force garbage collection before loading many images
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            foreach (var series in uniqueSeries)
            {
                var panel = CreateSeriesPanel(series.FirstComic, series.Count);
                flowLayoutPanel.Controls.Add(panel);
            }
        }

        private void LoadSeriesComics(string seriesTitle)
        {
            // Load all comics from a specific series
            var comicBooks = _context.ComicBooks
                .Where(c => c.Title == seriesTitle)
                .OrderBy(c => c.IssueNumber)
                .ToList();

            // Force garbage collection before loading many images
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            foreach (var comic in comicBooks)
            {
                var panel = CreateComicPanel(comic);
                flowLayoutPanel.Controls.Add(panel);
            }
        }

        private void LoadFilterOptions()
        {
            // Load Publishers
            cmbFilterPublisher.Items.Clear();
            cmbFilterPublisher.Items.Add("(All Publishers)");
            var publishers = _context.ComicBooks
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
            var years = _context.ComicBooks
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
            var conditions = _context.ComicBooks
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

        private Panel CreateComicPanel(ComicBook comic)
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
                try
                {
                    // Create a cache key that includes the zoom level
                    string cacheKey = $"{comic.CoverImagePath}_{pictureWidth}x{pictureHeight}";

                    // Try to get from cache first
                    if (!_imageCache.TryGetValue(cacheKey, out var cachedImage))
                    {
                        // Load the image (with WebP support) and create a thumbnail version to save memory
                        var fullImage = LoadImageFromFile(comic.CoverImagePath);

                        if (fullImage != null)
                        {
                            try
                            {
                                // Create a thumbnail that fits within the picture box dimensions
                                int thumbWidth = pictureWidth;
                                int thumbHeight = pictureHeight;

                                // Calculate aspect-preserving dimensions
                                double widthRatio = (double)thumbWidth / fullImage.Width;
                                double heightRatio = (double)thumbHeight / fullImage.Height;
                                double ratio = Math.Min(widthRatio, heightRatio);

                                int newWidth = (int)(fullImage.Width * ratio);
                                int newHeight = (int)(fullImage.Height * ratio);

                                // Create the thumbnail bitmap
                                var thumbnail = new Bitmap(newWidth, newHeight);
                                using (var graphics = Graphics.FromImage(thumbnail))
                                {
                                    graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                                    graphics.DrawImage(fullImage, 0, 0, newWidth, newHeight);
                                }

                                cachedImage = thumbnail;
                                _imageCache[cacheKey] = cachedImage;
                            }
                            finally
                            {
                                fullImage.Dispose();
                            }

                            if (_settings.VerboseDebugLogging)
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
                        pictureBox.Image = cachedImage;
                    }
                    else
                    {
                        pictureBox.BackColor = Color.LightGray;
                    }
                }
                catch (Exception ex)
                {
                    DebugLogger.LogException($"Loading cover image for '{comic.Title} #{comic.IssueNumber}'", ex);
                    pictureBox.BackColor = Color.LightGray;
                }
            }
            else
            {
                if (_settings.VerboseDebugLogging && string.IsNullOrEmpty(comic.CoverImagePath))
                {
                    DebugLogger.Log($"No cover path for: {comic.Title} #{comic.IssueNumber}");
                }
                else if (_settings.VerboseDebugLogging)
                {
                    DebugLogger.Log($"Cover file not found: {comic.CoverImagePath}");
                }
                pictureBox.BackColor = Color.LightGray;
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

        private Panel CreateSeriesPanel(ComicBook representativeComic, int totalCount)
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

                    if (!_imageCache.TryGetValue(cacheKey, out var cachedImage))
                    {
                        var fullImage = LoadImageFromFile(representativeComic.CoverImagePath);

                        if (fullImage != null)
                        {
                            try
                            {
                                int thumbWidth = pictureWidth;
                                int thumbHeight = pictureHeight;

                                double widthRatio = (double)thumbWidth / fullImage.Width;
                                double heightRatio = (double)thumbHeight / fullImage.Height;
                                double ratio = Math.Min(widthRatio, heightRatio);

                                int newWidth = (int)(fullImage.Width * ratio);
                                int newHeight = (int)(fullImage.Height * ratio);

                                var thumbnail = new Bitmap(newWidth, newHeight);
                                using (var graphics = Graphics.FromImage(thumbnail))
                                {
                                    graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                                    graphics.DrawImage(fullImage, 0, 0, newWidth, newHeight);
                                }

                                cachedImage = thumbnail;
                                _imageCache[cacheKey] = cachedImage;
                            }
                            finally
                            {
                                fullImage.Dispose();
                            }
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

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var form = new ComicBookForm();
            if (form.ShowDialog() == DialogResult.OK && form.ComicBook != null)
            {
                _context.ComicBooks.Add(form.ComicBook);
                _context.SaveChanges();
                LoadFilterOptions();
                RefreshDisplay();
            }
        }

        private void EditComicBook(ComicBook comic)
        {
            var form = new ComicBookForm(comic);
            if (form.ShowDialog() == DialogResult.OK)
            {
                _context.SaveChanges();
                LoadFilterOptions();
                RefreshDisplay();
            }
        }

        private void OpenComicReader(ComicBook comic)
        {
            if (string.IsNullOrEmpty(comic.FilePath) || !File.Exists(comic.FilePath))
            {
                var result = MessageBox.Show(
                    "The comic file could not be found. Would you like to locate it manually?",
                    "File Not Found",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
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
            var metadataForm = new MetadataForm(comic);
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
                // Remove from cache if exists
                if (!string.IsNullOrEmpty(comic.CoverImagePath) && _imageCache.ContainsKey(comic.CoverImagePath))
                {
                    _imageCache[comic.CoverImagePath]?.Dispose();
                    _imageCache.Remove(comic.CoverImagePath);
                }

                _context.ComicBooks.Remove(comic);
                _context.SaveChanges();
                LoadFilterOptions();
                RefreshDisplay();
            }
        }

        private void RefreshDisplay()
        {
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

            // Clear cache when zoom changes to force reload at new size
            ClearImageCache();

            // Refresh the display with new sizes
            if (flowLayoutPanel.Controls.Count > 0)
            {
                RefreshDisplay();
            }
        }

        private void ClearImageCache()
        {
            foreach (var image in _imageCache.Values)
            {
                image?.Dispose();
            }
            _imageCache.Clear();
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
                progressForm.UpdateProgress("Adding to database...");

                int added = 0;
                int skipped = 0;

                // Database operations on UI thread
                foreach (var comic in comics)
                {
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
                        skipped++;
                    }
                }

                await _context.SaveChangesAsync();

                progressForm.UpdateProgress($"\nImport complete!");
                progressForm.UpdateProgress($"Added: {added}, Skipped (duplicates): {skipped}");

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
            var prefsForm = new PreferencesForm(_settings);
            if (prefsForm.ShowDialog() == DialogResult.OK)
            {
                _settings = AppSettings.Load();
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

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Clean up image cache
            ClearImageCache();

            _context.Dispose();
            base.OnFormClosing(e);
        }
    }
}
