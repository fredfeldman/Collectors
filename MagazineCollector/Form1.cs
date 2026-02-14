using Microsoft.EntityFrameworkCore;

namespace MagazineCollector
{
    public partial class Form1 : Form
    {
        private MagazineContext _context;
        private AppSettings _settings;
        private int _thumbnailZoom = 100;
        private Dictionary<string, Image> _imageCache = new Dictionary<string, Image>();
        private const int MAX_CACHE_SIZE = 100;
        private Queue<string> _cacheAccessOrder = new Queue<string>();

        private enum ViewMode { AllMagazines, UniqueTitles }
        private ViewMode _currentViewMode = ViewMode.AllMagazines;
        private string? _currentTitleFilter = null;

        private bool _selectionMode = false;
        private HashSet<int> _selectedMagazineIds = new HashSet<int>();

        public Form1()
        {
            InitializeComponent();
            _context = new MagazineContext();
            _context.Database.EnsureCreated();
            EnsureSchemaUpdated();
            _settings = AppSettings.Load();

            DebugLogger.SetVerboseLogging(_settings.VerboseDebugLogging);

            _thumbnailZoom = _settings.ThumbnailZoomLevel;
            trackBarZoom.Value = _thumbnailZoom;
            lblZoom.Text = $"Zoom: {_thumbnailZoom}%";

            // Start maximized
            this.WindowState = FormWindowState.Maximized;

            LoadFilterOptions();
            LoadMagazines();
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
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LoadMagazines()
        {
            flowLayoutPanel.SuspendLayout();

            try
            {
                flowLayoutPanel.Controls.Clear();

                if (_currentViewMode == ViewMode.UniqueTitles && _currentTitleFilter == null)
                {
                    LoadUniqueTitles();
                }
                else if (_currentTitleFilter != null)
                {
                    LoadTitleMagazines(_currentTitleFilter);
                }
                else
                {
                    var magazines = _context.Magazines.OrderBy(m => m.Title).ThenBy(m => m.Year).ThenBy(m => m.IssueNumber).ToList();

                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                    GC.Collect();

                    foreach (var magazine in magazines)
                    {
                        var panel = CreateMagazinePanel(magazine);
                        flowLayoutPanel.Controls.Add(panel);
                    }
                }
            }
            finally
            {
                flowLayoutPanel.ResumeLayout(true);
            }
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

            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            foreach (var title in uniqueTitles)
            {
                var panel = CreateTitlePanel(title.FirstMagazine, title.Count);
                flowLayoutPanel.Controls.Add(panel);
            }
        }

        private void LoadTitleMagazines(string title)
        {
            var magazines = _context.Magazines
                .Where(m => m.Title == title)
                .OrderBy(m => m.Year)
                .ThenBy(m => m.IssueNumber)
                .ToList();

            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            foreach (var magazine in magazines)
            {
                var panel = CreateMagazinePanel(magazine);
                flowLayoutPanel.Controls.Add(panel);
            }
        }

        private void LoadFilterOptions()
        {
            cmbFilterPublisher.Items.Clear();
            cmbFilterPublisher.Items.Add("(All Publishers)");
            var publishers = _context.Magazines
                .Where(m => !string.IsNullOrEmpty(m.Publisher))
                .Select(m => m.Publisher)
                .Distinct()
                .OrderBy(p => p)
                .ToList();
            foreach (var publisher in publishers)
            {
                cmbFilterPublisher.Items.Add(publisher);
            }
            cmbFilterPublisher.SelectedIndex = 0;

            cmbFilterYear.Items.Clear();
            cmbFilterYear.Items.Add("(All Years)");
            var years = _context.Magazines
                .Where(m => m.Year > 0)
                .Select(m => m.Year)
                .Distinct()
                .OrderByDescending(y => y)
                .ToList();
            foreach (var year in years)
            {
                cmbFilterYear.Items.Add(year.ToString());
            }
            cmbFilterYear.SelectedIndex = 0;

            cmbFilterCategory.Items.Clear();
            cmbFilterCategory.Items.Add("(All Categories)");
            var categories = _context.Magazines
                .Where(m => !string.IsNullOrEmpty(m.Category))
                .Select(m => m.Category)
                .Distinct()
                .OrderBy(c => c)
                .ToList();
            foreach (var category in categories)
            {
                cmbFilterCategory.Items.Add(category);
            }
            cmbFilterCategory.SelectedIndex = 0;
        }

        private Panel CreateMagazinePanel(Magazine magazine)
        {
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

            if (!string.IsNullOrEmpty(magazine.CoverImagePath) && File.Exists(magazine.CoverImagePath))
            {
                try
                {
                    string cacheKey = $"{magazine.CoverImagePath}_{pictureWidth}x{pictureHeight}";

                    if (!_imageCache.TryGetValue(cacheKey, out var cachedImage))
                    {
                        var fullImage = Image.FromFile(magazine.CoverImagePath);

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

                            DebugLogger.Log($"Loaded and cached thumbnail: {magazine.Title} #{magazine.IssueNumber}");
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
                    DebugLogger.LogException($"Loading cover image for '{magazine.Title} #{magazine.IssueNumber}'", ex);
                    pictureBox.BackColor = Color.LightGray;
                }
            }
            else
            {
                pictureBox.BackColor = Color.LightGray;
            }

            int labelY = pictureHeight + 15;
            int fontSize = Math.Max(7, (int)(9 * _thumbnailZoom / 100.0));

            string dateText = magazine.Month > 0 ? $"{magazine.Month}/{magazine.Year}" : magazine.Year.ToString();
            var label = new Label
            {
                Text = $"{magazine.Title}\n#{magazine.IssueNumber} ({dateText})",
                Location = new Point(5, labelY),
                Width = panelWidth - 10,
                Height = panelHeight - labelY - 5,
                TextAlign = ContentAlignment.TopCenter,
                Font = new Font("Segoe UI", fontSize, FontStyle.Bold)
            };

            panel.Controls.Add(pictureBox);
            panel.Controls.Add(label);
            panel.Tag = magazine;
            panel.Cursor = Cursors.Hand;

            if (_selectionMode)
            {
                var checkbox = new CheckBox
                {
                    Location = new Point(panelWidth - 35, 10),
                    Size = new Size(25, 25),
                    Checked = _selectedMagazineIds.Contains(magazine.Id),
                    Tag = magazine.Id
                };
                checkbox.CheckedChanged += (s, e) =>
                {
                    if (checkbox.Checked)
                    {
                        _selectedMagazineIds.Add(magazine.Id);
                    }
                    else
                    {
                        _selectedMagazineIds.Remove(magazine.Id);
                    }
                    UpdateSelectionUI();
                };
                panel.Controls.Add(checkbox);

                panel.Click += (s, e) => { checkbox.Checked = !checkbox.Checked; };
                pictureBox.Click += (s, e) => { checkbox.Checked = !checkbox.Checked; };
                label.Click += (s, e) => { checkbox.Checked = !checkbox.Checked; };
            }
            else
            {
                panel.DoubleClick += (s, e) => OpenMagazineReader(magazine);
                pictureBox.DoubleClick += (s, e) => OpenMagazineReader(magazine);
                label.DoubleClick += (s, e) => OpenMagazineReader(magazine);
            }

            var contextMenu = new ContextMenuStrip();
            var readItem = new ToolStripMenuItem("Read Magazine");
            readItem.Click += (s, e) => OpenMagazineReader(magazine);
            var openExternalItem = new ToolStripMenuItem("Open in External Viewer");
            openExternalItem.Click += (s, e) => OpenMagazineExternal(magazine);
            var editItem = new ToolStripMenuItem("Edit");
            editItem.Click += (s, e) => EditMagazine(magazine);
            var deleteItem = new ToolStripMenuItem("Delete");
            deleteItem.Click += (s, e) => DeleteMagazine(magazine);
            contextMenu.Items.Add(readItem);
            contextMenu.Items.Add(openExternalItem);
            contextMenu.Items.Add(new ToolStripSeparator());
            contextMenu.Items.Add(editItem);
            contextMenu.Items.Add(deleteItem);
            panel.ContextMenuStrip = contextMenu;

            return panel;
        }

        private Panel CreateTitlePanel(Magazine representativeMagazine, int totalCount)
        {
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
                BackColor = Color.FromArgb(250, 255, 250)
            };

            var pictureBox = new PictureBox
            {
                Width = pictureWidth,
                Height = pictureHeight,
                Location = new Point(10, 10),
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.FixedSingle
            };

            if (!string.IsNullOrEmpty(representativeMagazine.CoverImagePath) && File.Exists(representativeMagazine.CoverImagePath))
            {
                try
                {
                    string cacheKey = $"{representativeMagazine.CoverImagePath}_{pictureWidth}x{pictureHeight}";

                    if (!_imageCache.TryGetValue(cacheKey, out var cachedImage))
                    {
                        var fullImage = Image.FromFile(representativeMagazine.CoverImagePath);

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
                    DebugLogger.LogException($"Loading cover image for title '{representativeMagazine.Title}'", ex);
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
                Text = $"{representativeMagazine.Title}\n({totalCount} issue{(totalCount != 1 ? "s" : "")})",
                Location = new Point(5, labelY),
                Width = panelWidth - 10,
                Height = panelHeight - labelY - 5,
                TextAlign = ContentAlignment.TopCenter,
                Font = new Font("Segoe UI", fontSize, FontStyle.Bold)
            };

            panel.Controls.Add(pictureBox);
            panel.Controls.Add(label);
            panel.Tag = representativeMagazine.Title;
            panel.Cursor = Cursors.Hand;

            panel.DoubleClick += (s, e) => ViewTitle(representativeMagazine.Title);
            pictureBox.DoubleClick += (s, e) => ViewTitle(representativeMagazine.Title);
            label.DoubleClick += (s, e) => ViewTitle(representativeMagazine.Title);

            var contextMenu = new ContextMenuStrip();
            var viewTitleItem = new ToolStripMenuItem($"View Title ({totalCount} issues)");
            viewTitleItem.Click += (s, e) => ViewTitle(representativeMagazine.Title);
            contextMenu.Items.Add(viewTitleItem);
            panel.ContextMenuStrip = contextMenu;

            return panel;
        }

        private void ViewTitle(string title)
        {
            _currentTitleFilter = title;
            btnBackToTitles.Visible = true;
            lblCurrentView.Text = $"Viewing: {title}";
            RefreshDisplay();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var form = new MagazineForm();
            if (form.ShowDialog() == DialogResult.OK && form.Magazine != null)
            {
                _context.Magazines.Add(form.Magazine);
                _context.SaveChanges();
                LoadFilterOptions();
                RefreshDisplay();
            }
        }

        private void EditMagazine(Magazine magazine)
        {
            var form = new MagazineForm(magazine);
            if (form.ShowDialog() == DialogResult.OK)
            {
                _context.SaveChanges();
                LoadFilterOptions();
                RefreshDisplay();
            }
        }

        private void OpenMagazineReader(Magazine magazine)
        {
            if (string.IsNullOrEmpty(magazine.FilePath) || !File.Exists(magazine.FilePath))
            {
                var result = MessageBox.Show(
                    "The PDF file could not be found. Would you like to locate it manually?",
                    "File Not Found",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    using var dialog = new OpenFileDialog
                    {
                        Filter = "PDF Files|*.pdf|All Files|*.*",
                        Title = "Locate Magazine PDF"
                    };

                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        magazine.FilePath = dialog.FileName;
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

            try
            {
                // Open PDF in integrated viewer
                using var pdfViewer = new PdfViewerForm(magazine.FilePath);
                pdfViewer.Text = $"{magazine.Title} #{magazine.IssueNumber}";
                pdfViewer.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening PDF: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OpenMagazineExternal(Magazine magazine)
        {
            if (string.IsNullOrEmpty(magazine.FilePath) || !File.Exists(magazine.FilePath))
            {
                MessageBox.Show("The PDF file could not be found.", "File Not Found",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                MessageBox.Show($"Error opening PDF in external viewer: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteMagazine(Magazine magazine)
        {
            var result = MessageBox.Show(
                $"Are you sure you want to delete {magazine.Title} #{magazine.IssueNumber}?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Ask if the user wants to delete the PDF file from disk
                bool deletePdfFile = false;
                if (!string.IsNullOrEmpty(magazine.FilePath) && File.Exists(magazine.FilePath))
                {
                    var deleteFileResult = MessageBox.Show(
                        $"Do you also want to delete the PDF file from disk?\n\n{magazine.FilePath}",
                        "Delete File?",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    deletePdfFile = (deleteFileResult == DialogResult.Yes);
                }

                // Clean up cover image cache
                if (!string.IsNullOrEmpty(magazine.CoverImagePath) && _imageCache.ContainsKey(magazine.CoverImagePath))
                {
                    _imageCache[magazine.CoverImagePath]?.Dispose();
                    _imageCache.Remove(magazine.CoverImagePath);
                }

                // Remove from database
                _context.Magazines.Remove(magazine);
                _context.SaveChanges();

                // Delete PDF file if requested
                if (deletePdfFile)
                {
                    try
                    {
                        File.Delete(magazine.FilePath);
                        DebugLogger.Log($"Deleted PDF file: {magazine.FilePath}");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            $"Failed to delete PDF file:\n{ex.Message}",
                            "Delete Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                    }
                }

                LoadFilterOptions();
                RefreshDisplay();
            }
        }

        private void RefreshDisplay()
        {
            bool hasFilters = cmbFilterPublisher.SelectedIndex > 0 ||
                             cmbFilterYear.SelectedIndex > 0 ||
                             cmbFilterCategory.SelectedIndex > 0 ||
                             !string.IsNullOrWhiteSpace(txtSearch.Text);

            if (hasFilters)
            {
                ApplyFilters();
            }
            else
            {
                LoadMagazines();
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
            cmbFilterCategory.SelectedIndex = 0;
            _currentTitleFilter = null;
            btnBackToTitles.Visible = false;
            lblCurrentView.Text = string.Empty;
            LoadMagazines();
        }

        private void btnViewMode_Click(object sender, EventArgs e)
        {
            if (_currentViewMode == ViewMode.AllMagazines)
            {
                _currentViewMode = ViewMode.UniqueTitles;
                btnViewMode.Text = "View: Titles";
                _currentTitleFilter = null;
                btnBackToTitles.Visible = false;
                lblCurrentView.Text = string.Empty;
            }
            else
            {
                _currentViewMode = ViewMode.AllMagazines;
                btnViewMode.Text = "View: All Magazines";
                _currentTitleFilter = null;
                btnBackToTitles.Visible = false;
                lblCurrentView.Text = string.Empty;
            }

            RefreshDisplay();
        }

        private void btnBackToTitles_Click(object sender, EventArgs e)
        {
            _currentTitleFilter = null;
            btnBackToTitles.Visible = false;
            lblCurrentView.Text = string.Empty;
            RefreshDisplay();
        }

        private void trackBarZoom_Scroll(object sender, EventArgs e)
        {
            _thumbnailZoom = trackBarZoom.Value;
            lblZoom.Text = $"Zoom: {_thumbnailZoom}%";

            _settings.ThumbnailZoomLevel = _thumbnailZoom;
            _settings.Save();

            ClearImageCache();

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
            _selectedMagazineIds.Clear();

            btnSelectMode.Visible = false;
            btnAdd.Visible = false;
            btnImport.Visible = false;

            btnBulkEdit.Visible = true;
            btnCancelSelection.Visible = true;
            lblSelectionCount.Visible = true;

            UpdateSelectionUI();
            RefreshDisplay();
        }

        private void btnCancelSelection_Click(object sender, EventArgs e)
        {
            _selectionMode = false;
            _selectedMagazineIds.Clear();

            btnSelectMode.Visible = true;
            btnAdd.Visible = true;
            btnImport.Visible = true;

            btnBulkEdit.Visible = false;
            btnCancelSelection.Visible = false;
            lblSelectionCount.Visible = false;

            RefreshDisplay();
        }

        private void btnBulkEdit_Click(object sender, EventArgs e)
        {
            if (_selectedMagazineIds.Count == 0)
            {
                MessageBox.Show("Please select at least one magazine to edit.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var selectedMagazines = _context.Magazines
                .Where(m => _selectedMagazineIds.Contains(m.Id))
                .ToList();

            using var bulkEditForm = new BulkEditForm(selectedMagazines, _context);
            if (bulkEditForm.ShowDialog() == DialogResult.OK)
            {
                btnCancelSelection_Click(sender, e);
                LoadFilterOptions();
                RefreshDisplay();
            }
        }

        private void UpdateSelectionUI()
        {
            lblSelectionCount.Text = $"{_selectedMagazineIds.Count} magazine(s) selected";
            btnBulkEdit.Enabled = _selectedMagazineIds.Count > 0;
        }

        private void ApplyFilters()
        {
            flowLayoutPanel.SuspendLayout();

            try
            {
                flowLayoutPanel.Controls.Clear();

                var query = _context.Magazines.AsQueryable();

                if (_currentTitleFilter != null)
                {
                    query = query.Where(m => m.Title == _currentTitleFilter);
                }

                string searchText = txtSearch.Text.ToLower();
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

                if (cmbFilterYear.SelectedIndex > 0)
                {
                    if (int.TryParse(cmbFilterYear.SelectedItem?.ToString(), out int selectedYear))
                    {
                        query = query.Where(m => m.Year == selectedYear);
                    }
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

                foreach (var magazine in magazines)
                {
                    var panel = CreateMagazinePanel(magazine);
                    flowLayoutPanel.Controls.Add(panel);
                }

                if (magazines.Count == 0)
                {
                    var noResultsLabel = new Label
                    {
                        Text = "No magazines match the selected filters.",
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

        private void btnImport_Click(object sender, EventArgs e)
        {
            using var dialog = new FolderBrowserDialog
            {
                Description = "Select folder containing PDF magazines",
                ShowNewFolderButton = false
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                ImportMagazinesFromFolder(dialog.SelectedPath);
            }
        }

        private void ImportMagazinesFromFolder(string folderPath)
        {
            try
            {
                var pdfFiles = Directory.GetFiles(folderPath, "*.pdf", SearchOption.AllDirectories);

                if (pdfFiles.Length == 0)
                {
                    MessageBox.Show("No PDF files found in the selected folder.", "Import",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var extractCovers = MessageBox.Show(
                    $"Found {pdfFiles.Length} PDF file(s).\n\n" +
                    "Would you like to automatically extract cover images?\n" +
                    "(This will take longer but create thumbnails for viewing)",
                    "Import Options",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question);

                if (extractCovers == DialogResult.Cancel)
                    return;

                bool shouldExtractCovers = extractCovers == DialogResult.Yes;

                // Show progress form for import
                using var progressForm = new Form
                {
                    Text = "Importing Magazines",
                    Width = 500,
                    Height = 200,
                    FormBorderStyle = FormBorderStyle.FixedDialog,
                    StartPosition = FormStartPosition.CenterParent,
                    MaximizeBox = false,
                    MinimizeBox = false
                };

                var progressLabel = new Label
                {
                    Text = "Importing...",
                    Location = new Point(20, 20),
                    AutoSize = true,
                    Font = new Font("Segoe UI", 10F)
                };

                var progressBar = new ProgressBar
                {
                    Location = new Point(20, 50),
                    Width = 440,
                    Height = 30,
                    Maximum = pdfFiles.Length
                };

                var detailsLabel = new Label
                {
                    Text = "",
                    Location = new Point(20, 90),
                    Width = 440,
                    Height = 40,
                    Font = new Font("Segoe UI", 9F)
                };

                progressForm.Controls.Add(progressLabel);
                progressForm.Controls.Add(progressBar);
                progressForm.Controls.Add(detailsLabel);

                // Ensure the form handle is created before starting the background task
                var handle = progressForm.Handle;

                int imported = 0;
                int skipped = 0;
                int coversExtracted = 0;

                Task.Run(() =>
                {
                    for (int i = 0; i < pdfFiles.Length; i++)
                    {
                        var pdfFile = pdfFiles[i];
                        string fileName = Path.GetFileNameWithoutExtension(pdfFile);

                        progressForm.Invoke((Action)(() =>
                        {
                            progressBar.Value = i + 1;
                            progressLabel.Text = $"Processing {i + 1} of {pdfFiles.Length}...";
                            detailsLabel.Text = $"Importing: {fileName}";
                        }));

                        if (!_context.Magazines.Any(m => m.FilePath == pdfFile))
                        {
                            var magazine = new Magazine
                            {
                                Title = fileName,
                                FilePath = pdfFile,
                                Year = DateTime.Now.Year
                            };

                            // Extract cover if requested
                            if (shouldExtractCovers)
                            {
                                try
                                {
                                    progressForm.Invoke((Action)(() =>
                                    {
                                        detailsLabel.Text = $"Extracting cover: {fileName}";
                                    }));

                                    string? coverPath = PdfThumbnailExtractor.ExtractCoverImage(
                                        pdfFile,
                                        _settings.ThumbnailCachePath,
                                        coverPageIndex: magazine.CoverPageIndex,
                                        maxWidth: 600,
                                        maxHeight: 900);

                                    if (!string.IsNullOrEmpty(coverPath))
                                    {
                                        magazine.CoverImagePath = coverPath;
                                        coversExtracted++;
                                    }
                                }
                                catch (Exception ex)
                                {
                                    DebugLogger.LogException($"Failed to extract cover during import: {pdfFile}", ex);
                                }
                            }

                            _context.Magazines.Add(magazine);
                            imported++;
                        }
                        else
                        {
                            skipped++;
                        }
                    }

                    try
                    {
                        _context.SaveChanges();
                    }
                    catch (Exception ex)
                    {
                        DebugLogger.LogException("Error saving imported magazines", ex);
                    }

                    progressForm.Invoke((Action)(() =>
                    {
                        progressForm.Close();

                        string message = $"Import complete!\n\n" +
                                       $"Imported: {imported}\n" +
                                       $"Skipped (already exists): {skipped}";

                        if (shouldExtractCovers)
                        {
                            message += $"\nCovers extracted: {coversExtracted}";
                        }

                        MessageBox.Show(message, "Import Complete",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        this.Invoke((Action)(() =>
                        {
                            LoadFilterOptions();
                            RefreshDisplay();
                        }));
                    }));
                });

                progressForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error importing magazines: {ex.Message}", "Import Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPreferences_Click(object sender, EventArgs e)
        {
            using var preferencesForm = new PreferencesForm(_settings);
            if (preferencesForm.ShowDialog() == DialogResult.OK)
            {
                _settings = AppSettings.Load();
                DebugLogger.SetVerboseLogging(_settings.VerboseDebugLogging);
            }
        }

        private void smartImportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Check if library folder is configured
            if (string.IsNullOrEmpty(_settings.LibraryFolder))
            {
                var result = MessageBox.Show(
                    "Library folder is not configured.\n\n" +
                    "The Smart Import feature requires a library folder to be set up. " +
                    "Would you like to configure it now?",
                    "Library Folder Required",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    using var preferencesForm = new PreferencesForm(_settings);
                    if (preferencesForm.ShowDialog() == DialogResult.OK)
                    {
                        _settings = AppSettings.Load();
                    }

                    if (string.IsNullOrEmpty(_settings.LibraryFolder))
                    {
                        return;
                    }
                }
                else
                {
                    return;
                }
            }

            // Open Smart Import form
            using var smartImportForm = new SmartImportForm(_settings.LibraryFolder);
            if (smartImportForm.ShowDialog() == DialogResult.OK)
            {
                // Files have been imported, now import them into the database
                var importResult = MessageBox.Show(
                    "Files have been moved to your library.\n\n" +
                    "Would you like to scan the library folder now to add these magazines to your collection?",
                    "Scan Library",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (importResult == DialogResult.Yes)
                {
                    ImportMagazinesFromFolder(_settings.LibraryFolder);
                }
            }
        }

        private void extractCoversToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Find magazines without cover images
            var magazinesWithoutCovers = _context.Magazines
                .Where(m => !string.IsNullOrEmpty(m.FilePath) && string.IsNullOrEmpty(m.CoverImagePath))
                .ToList();

            if (magazinesWithoutCovers.Count == 0)
            {
                MessageBox.Show("All magazines already have cover images.", "Extract Covers",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show(
                $"Found {magazinesWithoutCovers.Count} magazine(s) without cover images.\n\n" +
                "Would you like to extract cover images from their PDF files?\n" +
                "This may take a few minutes.",
                "Extract Covers",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            // Show progress form
            using var progressForm = new Form
            {
                Text = "Extracting Covers",
                Width = 500,
                Height = 200,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var progressLabel = new Label
            {
                Text = "Preparing...",
                Location = new Point(20, 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 10F)
            };

            var progressBar = new ProgressBar
            {
                Location = new Point(20, 50),
                Width = 440,
                Height = 30,
                Maximum = magazinesWithoutCovers.Count
            };

            var detailsLabel = new Label
            {
                Text = "",
                Location = new Point(20, 90),
                Width = 440,
                Height = 40,
                Font = new Font("Segoe UI", 9F)
            };

            progressForm.Controls.Add(progressLabel);
            progressForm.Controls.Add(progressBar);
            progressForm.Controls.Add(detailsLabel);

            // Ensure the form handle is created before starting the background task
            var handle = progressForm.Handle;

            // Process in background
            Task.Run(() =>
            {
                int successCount = 0;
                int failCount = 0;

                for (int i = 0; i < magazinesWithoutCovers.Count; i++)
                {
                    var magazine = magazinesWithoutCovers[i];

                    progressForm.Invoke((Action)(() =>
                    {
                        progressBar.Value = i + 1;
                        progressLabel.Text = $"Processing {i + 1} of {magazinesWithoutCovers.Count}...";
                        detailsLabel.Text = $"Extracting: {magazine.Title} #{magazine.IssueNumber}";
                    }));

                    if (File.Exists(magazine.FilePath))
                    {
                        try
                        {
                            string? coverPath = PdfThumbnailExtractor.ExtractCoverImage(
                                magazine.FilePath,
                                _settings.ThumbnailCachePath,
                                coverPageIndex: magazine.CoverPageIndex,
                                maxWidth: 600,
                                maxHeight: 900);

                            if (!string.IsNullOrEmpty(coverPath))
                            {
                                magazine.CoverImagePath = coverPath;
                                successCount++;
                            }
                            else
                            {
                                failCount++;
                            }
                        }
                        catch (Exception ex)
                        {
                            DebugLogger.LogException($"Failed to extract cover for '{magazine.Title}'", ex);
                            failCount++;
                        }
                    }
                    else
                    {
                        failCount++;
                    }
                }

                // Save changes
                try
                {
                    _context.SaveChanges();
                }
                catch (Exception ex)
                {
                    DebugLogger.LogException("Error saving cover extractions", ex);
                }

                // Close progress form and show results
                progressForm.Invoke((Action)(() =>
                {
                    progressForm.Close();

                    MessageBox.Show(
                        $"Cover extraction complete!\n\n" +
                        $"Successfully extracted: {successCount}\n" +
                        $"Failed: {failCount}",
                        "Extraction Complete",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    // Refresh display on main form
                    this.Invoke((Action)(() =>
                    {
                        ClearImageCache();
                        RefreshDisplay();
                    }));
                }));
            });

            progressForm.ShowDialog();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                components?.Dispose();
                ClearImageCache();
                _context?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
