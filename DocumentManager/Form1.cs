using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace DocumentManager
{
    public partial class Form1 : Form
    {
        private DocumentContext _context;
        private AppSettings _settings;
        private int _thumbnailZoom = 100;
        private Dictionary<string, Image> _imageCache = new Dictionary<string, Image>();

        public Form1()
        {
            InitializeComponent();
            _context = new DocumentContext();
            _context.Database.EnsureCreated();
            EnsureSchemaUpdated();

            // Initialize categories with defaults if needed
            CategoryInitializer.Initialize(_context);

            _settings = AppSettings.Load();

            DebugLogger.SetVerboseLogging(_settings.VerboseDebugLogging);

            _thumbnailZoom = _settings.ThumbnailZoomLevel;
            trackBarZoom.Value = _thumbnailZoom;
            lblZoom.Text = $"Zoom: {_thumbnailZoom}%";

            this.WindowState = FormWindowState.Maximized;

            LoadFilterOptions();
            LoadDocuments();
            InitializeFolderView();

            // Set assembly version in status bar
            var version = Assembly.GetExecutingAssembly().GetName().Version;
            versionLabel.Text = $"v{version?.ToString() ?? "1.0.0.0"}";
        }

        private void EnsureSchemaUpdated()
        {
            try
            {
                var connection = _context.Database.GetDbConnection();
                connection.Open();

                using var command = connection.CreateCommand();
                command.CommandText = "PRAGMA table_info(Documents)";

                var existingColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        existingColumns.Add(reader.GetString(1));
                    }
                }

                // Add FileType column if it doesn't exist
                if (!existingColumns.Contains("FileType"))
                {
                    using var alterCommand = connection.CreateCommand();
                    alterCommand.CommandText = "ALTER TABLE Documents ADD COLUMN FileType TEXT NOT NULL DEFAULT ''";
                    alterCommand.ExecuteNonQuery();
                    DebugLogger.Log("Added column: FileType");

                    // Update existing records to set FileType based on FilePath
                    using var updateCommand = connection.CreateCommand();
                    updateCommand.CommandText = "SELECT Id, FilePath FROM Documents WHERE FileType = ''";
                    using var updateReader = updateCommand.ExecuteReader();
                    var updates = new List<(int id, string fileType)>();
                    while (updateReader.Read())
                    {
                        int id = updateReader.GetInt32(0);
                        string filePath = updateReader.GetString(1);
                        string fileType = FileTypeHelper.GetFileTypeString(filePath);
                        updates.Add((id, fileType));
                    }
                    updateReader.Close();

                    foreach (var (id, fileType) in updates)
                    {
                        using var setTypeCommand = connection.CreateCommand();
                        setTypeCommand.CommandText = $"UPDATE Documents SET FileType = '{fileType}' WHERE Id = {id}";
                        setTypeCommand.ExecuteNonQuery();
                    }

                    DebugLogger.Log($"Updated FileType for {updates.Count} existing documents");
                }

                connection.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating database schema: {ex.Message}",
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LoadDocuments()
        {
            flowLayoutPanel.SuspendLayout();

            try
            {
                flowLayoutPanel.Controls.Clear();

                var documents = _context.Documents.OrderBy(d => d.Title).ThenBy(d => d.Year).ToList();

                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();

                foreach (var document in documents)
                {
                    var panel = CreateDocumentPanel(document);
                    flowLayoutPanel.Controls.Add(panel);
                }
            }
            finally
            {
                flowLayoutPanel.ResumeLayout(true);
            }
        }

        private void LoadFilterOptions()
        {
            cmbFilterCategory.Items.Clear();
            cmbFilterCategory.Items.Add("(All Categories)");

            // Load categories from the Categories table (with fallback to document categories)
            var categoryNames = CategoryInitializer.GetCategoryNames(_context);

            // If no categories defined yet, get unique categories from existing documents
            if (!categoryNames.Any())
            {
                categoryNames = _context.Documents
                    .Where(d => !string.IsNullOrEmpty(d.Category))
                    .Select(d => d.Category)
                    .Distinct()
                    .OrderBy(c => c)
                    .ToList();
            }

            foreach (var category in categoryNames)
            {
                cmbFilterCategory.Items.Add(category);
            }
            cmbFilterCategory.SelectedIndex = 0;

            cmbFilterYear.Items.Clear();
            cmbFilterYear.Items.Add("(All Years)");
            var years = _context.Documents
                .Where(d => d.Year > 0)
                .Select(d => d.Year)
                .Distinct()
                .OrderByDescending(y => y)
                .ToList();
            foreach (var year in years)
            {
                cmbFilterYear.Items.Add(year.ToString());
            }
            cmbFilterYear.SelectedIndex = 0;
        }

        private Panel CreateDocumentPanel(Document document)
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

            if (!string.IsNullOrEmpty(document.CoverImagePath) && File.Exists(document.CoverImagePath))
            {
                try
                {
                    string cacheKey = $"{document.CoverImagePath}_{pictureWidth}x{pictureHeight}";

                    if (!_imageCache.TryGetValue(cacheKey, out var cachedImage))
                    {
                        var fullImage = Image.FromFile(document.CoverImagePath);

                        if (fullImage != null)
                        {
                            try
                            {
                                double widthRatio = (double)pictureWidth / fullImage.Width;
                                double heightRatio = (double)pictureHeight / fullImage.Height;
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

                            DebugLogger.Log($"Loaded and cached thumbnail: {document.Title}");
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
                    DebugLogger.LogException($"Loading cover image for '{document.Title}'", ex);
                    pictureBox.BackColor = Color.LightGray;
                }
            }
            else
            {
                pictureBox.BackColor = Color.LightGray;
            }

            int labelY = pictureHeight + 15;
            int fontSize = Math.Max(7, (int)(9 * _thumbnailZoom / 100.0));

            // Get file type info
            var fileType = FileTypeHelper.GetFileType(document.FilePath);
            string fileTypeIcon = FileTypeHelper.GetFileTypeIcon(fileType);

            var label = new Label
            {
                Text = $"{fileTypeIcon} {document.Title}\n{document.Author}\n({document.Year})",
                Location = new Point(5, labelY),
                Width = panelWidth - 10,
                Height = panelHeight - labelY - 5,
                TextAlign = ContentAlignment.TopCenter,
                Font = new Font("Segoe UI", fontSize, FontStyle.Bold)
            };

            // Add file type badge
            var badgeLabel = new Label
            {
                Text = fileType.ToString().ToUpper(),
                Location = new Point(panelWidth - 45, 5),
                Size = new Size(40, 20),
                BackColor = FileTypeHelper.GetFileTypeColor(fileType),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 6, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };

            panel.Controls.Add(pictureBox);
            panel.Controls.Add(label);
            panel.Controls.Add(badgeLabel);
            panel.Tag = document;
            panel.Cursor = Cursors.Hand;

            panel.DoubleClick += (s, e) => OpenDocumentReader(document);
            pictureBox.DoubleClick += (s, e) => OpenDocumentReader(document);
            label.DoubleClick += (s, e) => OpenDocumentReader(document);

            var contextMenu = new ContextMenuStrip();
            var readItem = new ToolStripMenuItem("Read Document");
            readItem.Click += (s, e) => OpenDocumentReader(document);
            var openExternalItem = new ToolStripMenuItem("Open in External Viewer");
            openExternalItem.Click += (s, e) => OpenDocumentExternal(document);
            var editItem = new ToolStripMenuItem("Edit");
            editItem.Click += (s, e) => EditDocument(document);
            var deleteItem = new ToolStripMenuItem("Delete");
            deleteItem.Click += (s, e) => DeleteDocument(document);
            contextMenu.Items.Add(readItem);
            contextMenu.Items.Add(openExternalItem);
            contextMenu.Items.Add(new ToolStripSeparator());
            contextMenu.Items.Add(editItem);
            contextMenu.Items.Add(deleteItem);
            panel.ContextMenuStrip = contextMenu;

            return panel;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var form = new DocumentForm();
            if (form.ShowDialog() == DialogResult.OK && form.Document != null)
            {
                _context.Documents.Add(form.Document);
                _context.SaveChanges();
                LoadFilterOptions();
                RefreshDisplay();
            }
        }

        private void EditDocument(Document document)
        {
            var form = new DocumentForm(document);
            if (form.ShowDialog() == DialogResult.OK)
            {
                _context.SaveChanges();
                LoadFilterOptions();
                RefreshDisplay();
            }
        }

        private void OpenDocumentReader(Document document)
        {
            if (string.IsNullOrEmpty(document.FilePath) || !File.Exists(document.FilePath))
            {
                var result = MessageBox.Show(
                    "The file could not be found. Would you like to locate it manually?",
                    "File Not Found",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    using var dialog = new OpenFileDialog
                    {
                        Filter = FileTypeHelper.GetImportFilter(),
                        Title = "Locate Document File"
                    };

                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        document.FilePath = dialog.FileName;
                        document.FileType = FileTypeHelper.GetFileTypeString(dialog.FileName);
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
                // Check if this is a PDF file and open PdfViewerForm directly
                var fileType = FileTypeHelper.GetFileType(document.FilePath);
                if (fileType == DocumentFileType.PDF)
                {
                    using var pdfViewer = new PdfViewerForm(document.FilePath);
                    pdfViewer.Text = document.Title;
                    pdfViewer.ShowDialog(this);
                }
                else
                {
                    using var viewer = new UniversalViewerForm(document.FilePath);
                    viewer.Text = document.Title;
                    viewer.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening document: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OpenDocumentExternal(Document document)
        {
            if (string.IsNullOrEmpty(document.FilePath) || !File.Exists(document.FilePath))
            {
                MessageBox.Show("The file could not be found.", "File Not Found",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = document.FilePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening file in external viewer: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteDocument(Document document)
        {
            var result = MessageBox.Show(
                $"Are you sure you want to delete '{document.Title}'?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                bool deletePdfFile = false;
                if (!string.IsNullOrEmpty(document.FilePath) && File.Exists(document.FilePath))
                {
                    var deleteFileResult = MessageBox.Show(
                        $"Do you also want to delete the file from disk?\n\n{document.FilePath}",
                        "Delete File?",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    deletePdfFile = (deleteFileResult == DialogResult.Yes);
                }

                if (!string.IsNullOrEmpty(document.CoverImagePath) && _imageCache.ContainsKey(document.CoverImagePath))
                {
                    _imageCache[document.CoverImagePath]?.Dispose();
                    _imageCache.Remove(document.CoverImagePath);
                }

                _context.Documents.Remove(document);
                _context.SaveChanges();

                if (deletePdfFile)
                {
                    try
                    {
                        File.Delete(document.FilePath);
                        DebugLogger.Log($"Deleted file: {document.FilePath}");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            $"Failed to delete file:\n{ex.Message}",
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
            bool hasFilters = cmbFilterCategory.SelectedIndex > 0 ||
                             cmbFilterYear.SelectedIndex > 0 ||
                             !string.IsNullOrWhiteSpace(txtSearch.Text);

            if (hasFilters)
            {
                ApplyFilters();
            }
            else
            {
                LoadDocuments();
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            cmbFilterCategory.SelectedIndex = 0;
            cmbFilterYear.SelectedIndex = 0;
            LoadDocuments();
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

        private void ApplyFilters()
        {
            flowLayoutPanel.SuspendLayout();

            try
            {
                flowLayoutPanel.Controls.Clear();

                var query = _context.Documents.AsQueryable();

                string searchText = txtSearch.Text.ToLower();
                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    query = query.Where(d => d.Title.ToLower().Contains(searchText) ||
                                            d.Author.ToLower().Contains(searchText) ||
                                            d.Tags.ToLower().Contains(searchText));
                }

                if (cmbFilterCategory.SelectedIndex > 0)
                {
                    string selectedCategory = cmbFilterCategory.SelectedItem?.ToString() ?? string.Empty;
                    query = query.Where(d => d.Category == selectedCategory);
                }

                if (cmbFilterYear.SelectedIndex > 0)
                {
                    if (int.TryParse(cmbFilterYear.SelectedItem?.ToString(), out int selectedYear))
                    {
                        query = query.Where(d => d.Year == selectedYear);
                    }
                }

                var documents = query
                    .OrderBy(d => d.Title)
                    .ThenBy(d => d.Year)
                    .ToList();

                foreach (var document in documents)
                {
                    var panel = CreateDocumentPanel(document);
                    flowLayoutPanel.Controls.Add(panel);
                }

                if (documents.Count == 0)
                {
                    var noResultsLabel = new Label
                    {
                        Text = "No documents match the selected filters.",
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
                Description = "Select folder containing PDF documents",
                ShowNewFolderButton = false
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                ImportDocumentsFromFolder(dialog.SelectedPath);
            }
        }

        private void ImportDocumentsFromFolder(string folderPath)
        {
            try
            {
                var allFiles = new List<string>();
                foreach (var pattern in FileTypeHelper.GetSearchPatterns())
                {
                    allFiles.AddRange(Directory.GetFiles(folderPath, pattern, SearchOption.AllDirectories));
                }

                // Remove duplicates
                allFiles = allFiles.Distinct().ToList();

                if (allFiles.Count == 0)
                {
                    MessageBox.Show("No supported files found in the selected folder.", "Import",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var extractCovers = MessageBox.Show(
                    $"Found {allFiles.Count} file(s).\n\n" +
                    "Would you like to automatically extract thumbnails?\n" +
                    "(This will take longer but create preview images)",
                    "Import Options",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question);

                if (extractCovers == DialogResult.Cancel)
                    return;

                bool shouldExtractThumbnails = extractCovers == DialogResult.Yes;

                int imported = 0;

                foreach (var file in allFiles)
                {
                    string fileName = Path.GetFileNameWithoutExtension(file);

                    if (!_context.Documents.Any(d => d.FilePath == file))
                    {
                        var document = new Document
                        {
                            Title = fileName,
                            FilePath = file,
                            FileType = FileTypeHelper.GetFileTypeString(file),
                            Year = DateTime.Now.Year,
                            DateAdded = DateTime.Now
                        };

                        if (shouldExtractThumbnails)
                        {
                            var coverPath = ThumbnailExtractor.ExtractThumbnail(file, _settings.ThumbnailCachePath);
                            if (coverPath != null)
                            {
                                document.CoverImagePath = coverPath;
                            }

                            document.PageCount = ThumbnailExtractor.GetPageCount(file);
                        }

                        _context.Documents.Add(document);
                        imported++;
                    }
                }

                _context.SaveChanges();

                MessageBox.Show($"Import complete!\n\nImported: {imported}\nSkipped (already in database): {allFiles.Count - imported}",
                    "Import Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadFilterOptions();
                RefreshDisplay();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error during import: {ex.Message}", "Import Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPreferences_Click(object sender, EventArgs e)
        {
            using var preferencesForm = new PreferencesForm(_settings);
            if (preferencesForm.ShowDialog() == DialogResult.OK)
            {
                // Reload settings after save
                _settings = AppSettings.Load();
                DebugLogger.SetVerboseLogging(_settings.VerboseDebugLogging);
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void categoryManagerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var categoryManagerForm = new CategoryManagerForm();
            categoryManagerForm.ShowDialog();

            // Reload filter options after category changes
            LoadFilterOptions();
        }

        private void smartImportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Check if library folder is configured
            string libraryFolder = _settings.LibraryFolder;

            if (string.IsNullOrEmpty(libraryFolder))
            {
                var result = MessageBox.Show(
                    "Library folder is not configured. Would you like to set it now in Preferences?",
                    "Library Folder Required",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    btnPreferences_Click(sender, e);
                    // Reload settings
                    libraryFolder = AppSettings.Load().LibraryFolder;
                }

                if (string.IsNullOrEmpty(libraryFolder))
                {
                    return; // User cancelled or didn't set a folder
                }
            }

            using var smartImportForm = new SmartImportForm(libraryFolder);
            if (smartImportForm.ShowDialog() == DialogResult.OK)
            {
                // Refresh the display after import
                LoadFilterOptions();
                RefreshDisplay();
                RefreshFolderView();
            }
        }

        #region Folder View Methods

        private void InitializeFolderView()
        {
            // Setup ListView columns
            listViewDetails.Columns.Clear();
            listViewDetails.Columns.Add("Name", 300);
            listViewDetails.Columns.Add("Type", 100);
            listViewDetails.Columns.Add("Size", 100);
            listViewDetails.Columns.Add("Modified", 150);
            listViewDetails.Columns.Add("Path", 400);

            // Add icons for small and large view
            listViewDetails.SmallImageList = new ImageList { ImageSize = new Size(16, 16) };
            listViewDetails.LargeImageList = new ImageList { ImageSize = new Size(32, 32) };

            LoadFolderTree();
            InitializeFolderContextMenu();
        }

        private void InitializeFolderContextMenu()
        {
            var contextMenu = new ContextMenuStrip();

            var addFolderItem = new ToolStripMenuItem("Add Folder");
            addFolderItem.Click += AddFolderMenuItem_Click;

            var deleteFolderItem = new ToolStripMenuItem("Delete Folder");
            deleteFolderItem.Click += DeleteFolderMenuItem_Click;

            contextMenu.Items.Add(addFolderItem);
            contextMenu.Items.Add(deleteFolderItem);

            treeViewFolders.ContextMenuStrip = contextMenu;
        }

        private void AddFolderMenuItem_Click(object sender, EventArgs e)
        {
            if (treeViewFolders.SelectedNode?.Tag is not string parentPath)
            {
                MessageBox.Show("Please select a parent folder first.", "Add Folder",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!Directory.Exists(parentPath))
            {
                MessageBox.Show("The selected parent folder does not exist.", "Add Folder",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var inputDialog = new Form
            {
                Text = "Add New Folder",
                Size = new Size(400, 150),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var label = new Label
            {
                Text = "Folder Name:",
                Location = new Point(15, 20),
                AutoSize = true
            };

            var textBox = new TextBox
            {
                Location = new Point(15, 45),
                Size = new Size(350, 25)
            };

            var btnOk = new Button
            {
                Text = "OK",
                DialogResult = DialogResult.OK,
                Location = new Point(210, 75),
                Size = new Size(75, 30)
            };

            var btnCancel = new Button
            {
                Text = "Cancel",
                DialogResult = DialogResult.Cancel,
                Location = new Point(290, 75),
                Size = new Size(75, 30)
            };

            inputDialog.Controls.Add(label);
            inputDialog.Controls.Add(textBox);
            inputDialog.Controls.Add(btnOk);
            inputDialog.Controls.Add(btnCancel);
            inputDialog.AcceptButton = btnOk;
            inputDialog.CancelButton = btnCancel;

            if (inputDialog.ShowDialog() == DialogResult.OK && !string.IsNullOrWhiteSpace(textBox.Text))
            {
                string folderName = textBox.Text.Trim();

                // Validate folder name
                char[] invalidChars = Path.GetInvalidFileNameChars();
                if (folderName.IndexOfAny(invalidChars) >= 0)
                {
                    MessageBox.Show("The folder name contains invalid characters.", "Add Folder",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string newFolderPath = Path.Combine(parentPath, folderName);

                if (Directory.Exists(newFolderPath))
                {
                    MessageBox.Show("A folder with this name already exists.", "Add Folder",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    Directory.CreateDirectory(newFolderPath);
                    DebugLogger.Log($"Created folder: {newFolderPath}");

                    RefreshFolderView();

                    MessageBox.Show($"Folder '{folderName}' created successfully.", "Add Folder",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error creating folder: {ex.Message}", "Add Folder Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    DebugLogger.LogException("Error creating folder", ex);
                }
            }
        }

        private void DeleteFolderMenuItem_Click(object sender, EventArgs e)
        {
            if (treeViewFolders.SelectedNode?.Tag is not string folderPath)
            {
                MessageBox.Show("Please select a folder to delete.", "Delete Folder",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!Directory.Exists(folderPath))
            {
                MessageBox.Show("The selected folder does not exist.", "Delete Folder",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Check if folder is the root library folder
            if (folderPath.Equals(_settings.LibraryFolder, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Cannot delete the root library folder.", "Delete Folder",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Check if folder is empty
            try
            {
                bool hasFiles = Directory.GetFiles(folderPath).Length > 0;
                bool hasDirectories = Directory.GetDirectories(folderPath).Length > 0;

                if (hasFiles || hasDirectories)
                {
                    MessageBox.Show("Only empty folders can be deleted.", "Delete Folder",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var result = MessageBox.Show(
                    $"Are you sure you want to delete the folder:\n\n{Path.GetFileName(folderPath)}",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    Directory.Delete(folderPath);
                    DebugLogger.Log($"Deleted folder: {folderPath}");

                    RefreshFolderView();

                    MessageBox.Show("Folder deleted successfully.", "Delete Folder",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting folder: {ex.Message}", "Delete Folder Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                DebugLogger.LogException("Error deleting folder", ex);
            }
        }

        private void treeViewFolders_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                var node = treeViewFolders.GetNodeAt(e.X, e.Y);
                if (node != null)
                {
                    treeViewFolders.SelectedNode = node;
                }
            }
        }

        private void treeViewFolders_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data?.GetDataPresent(DataFormats.FileDrop) == true)
            {
                e.Effect = DragDropEffects.Copy;
            }
            else
            {
                e.Effect = DragDropEffects.None;
            }
        }

        private void treeViewFolders_DragOver(object sender, DragEventArgs e)
        {
            if (e.Data?.GetDataPresent(DataFormats.FileDrop) == true)
            {
                var point = treeViewFolders.PointToClient(new Point(e.X, e.Y));
                var node = treeViewFolders.GetNodeAt(point);

                if (node != null)
                {
                    treeViewFolders.SelectedNode = node;
                    e.Effect = DragDropEffects.Copy;
                }
                else
                {
                    e.Effect = DragDropEffects.None;
                }
            }
            else
            {
                e.Effect = DragDropEffects.None;
            }
        }

        private void treeViewFolders_DragDrop(object sender, DragEventArgs e)
        {
            if (e.Data?.GetDataPresent(DataFormats.FileDrop) != true)
                return;

            var files = e.Data.GetData(DataFormats.FileDrop) as string[];
            if (files == null || files.Length == 0)
                return;

            var point = treeViewFolders.PointToClient(new Point(e.X, e.Y));
            var targetNode = treeViewFolders.GetNodeAt(point);

            if (targetNode?.Tag is not string targetFolderPath)
            {
                MessageBox.Show("Please drop files onto a valid folder.", "Import",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!Directory.Exists(targetFolderPath))
            {
                MessageBox.Show("The target folder does not exist.", "Import",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ImportFilesToFolder(files, targetFolderPath);
        }

        private void ImportFilesToFolder(string[] files, string targetFolderPath)
        {
            try
            {
                var supportedFiles = new List<string>();

                foreach (var file in files)
                {
                    if (File.Exists(file))
                    {
                        var fileType = FileTypeHelper.GetFileType(file);
                        if (fileType != DocumentFileType.Unknown)
                        {
                            supportedFiles.Add(file);
                        }
                    }
                    else if (Directory.Exists(file))
                    {
                        // If a folder is dropped, get all supported files from it
                        foreach (var pattern in FileTypeHelper.GetSearchPatterns())
                        {
                            supportedFiles.AddRange(Directory.GetFiles(file, pattern, SearchOption.AllDirectories));
                        }
                    }
                }

                // Remove duplicates
                supportedFiles = supportedFiles.Distinct().ToList();

                if (supportedFiles.Count == 0)
                {
                    MessageBox.Show("No supported files found in the drop.", "Import",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var result = MessageBox.Show(
                    $"Found {supportedFiles.Count} supported file(s).\n\n" +
                    "Would you like to copy these files to the selected folder and import them?\n" +
                    "Select 'Yes' to copy files, 'No' to import without copying, or 'Cancel' to abort.",
                    "Import Options",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Cancel)
                    return;

                bool shouldCopyFiles = result == DialogResult.Yes;

                var extractCovers = MessageBox.Show(
                    "Would you like to automatically extract thumbnails?\n" +
                    "(This will take longer but create preview images)",
                    "Thumbnail Options",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question);

                if (extractCovers == DialogResult.Cancel)
                    return;

                bool shouldExtractThumbnails = extractCovers == DialogResult.Yes;

                int imported = 0;
                int copied = 0;

                foreach (var file in supportedFiles)
                {
                    string targetFilePath = file;

                    if (shouldCopyFiles)
                    {
                        string fileName = Path.GetFileName(file);
                        targetFilePath = Path.Combine(targetFolderPath, fileName);

                        // Handle duplicate file names
                        int counter = 1;
                        while (File.Exists(targetFilePath))
                        {
                            string nameWithoutExt = Path.GetFileNameWithoutExtension(fileName);
                            string extension = Path.GetExtension(fileName);
                            targetFilePath = Path.Combine(targetFolderPath, $"{nameWithoutExt}_{counter}{extension}");
                            counter++;
                        }

                        try
                        {
                            File.Copy(file, targetFilePath);
                            copied++;
                            DebugLogger.Log($"Copied file: {file} -> {targetFilePath}");
                        }
                        catch (Exception ex)
                        {
                            DebugLogger.LogException($"Error copying file {file}", ex);
                            continue;
                        }
                    }

                    // Import to database if not already present
                    if (!_context.Documents.Any(d => d.FilePath == targetFilePath))
                    {
                        var document = new Document
                        {
                            Title = Path.GetFileNameWithoutExtension(targetFilePath),
                            FilePath = targetFilePath,
                            FileType = FileTypeHelper.GetFileTypeString(targetFilePath),
                            Year = DateTime.Now.Year,
                            DateAdded = DateTime.Now
                        };

                        if (shouldExtractThumbnails)
                        {
                            var coverPath = ThumbnailExtractor.ExtractThumbnail(targetFilePath, _settings.ThumbnailCachePath);
                            if (coverPath != null)
                            {
                                document.CoverImagePath = coverPath;
                            }

                            document.PageCount = ThumbnailExtractor.GetPageCount(targetFilePath);
                        }

                        _context.Documents.Add(document);
                        imported++;
                    }
                }

                _context.SaveChanges();

                string message = $"Import complete!\n\n";
                if (shouldCopyFiles)
                    message += $"Files copied: {copied}\n";
                message += $"Documents imported: {imported}\n";
                message += $"Skipped (already in database): {supportedFiles.Count - imported}";

                MessageBox.Show(message, "Import Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadFilterOptions();
                RefreshDisplay();
                RefreshFolderView();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error during import: {ex.Message}", "Import Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                DebugLogger.LogException("Error importing files to folder", ex);
            }
        }

        private void LoadFolderTree()
        {
            treeViewFolders.Nodes.Clear();

            string libraryFolder = _settings.LibraryFolder;

            if (string.IsNullOrEmpty(libraryFolder) || !Directory.Exists(libraryFolder))
            {
                var rootNode = treeViewFolders.Nodes.Add("(No library folder configured)");
                rootNode.ForeColor = Color.Gray;
                return;
            }

            try
            {
                var rootNode = treeViewFolders.Nodes.Add(libraryFolder, Path.GetFileName(libraryFolder) ?? "Library");
                rootNode.Tag = libraryFolder;

                LoadSubDirectories(rootNode, libraryFolder);
                rootNode.Expand();
            }
            catch (Exception ex)
            {
                var errorNode = treeViewFolders.Nodes.Add($"Error loading folders: {ex.Message}");
                errorNode.ForeColor = Color.Red;
                DebugLogger.LogException("Error loading folder tree", ex);
            }
        }

        private void LoadSubDirectories(TreeNode parentNode, string path)
        {
            try
            {
                var directories = Directory.GetDirectories(path);

                foreach (var dir in directories.OrderBy(d => d))
                {
                    var dirName = Path.GetFileName(dir);
                    var childNode = parentNode.Nodes.Add(dir, dirName);
                    childNode.Tag = dir;

                    // Check if this directory has subdirectories
                    try
                    {
                        if (Directory.GetDirectories(dir).Length > 0)
                        {
                            // Add dummy node to show expand icon
                            childNode.Nodes.Add("Loading...");
                        }
                    }
                    catch
                    {
                        // Access denied or other error - ignore
                    }
                }
            }
            catch (Exception ex)
            {
                DebugLogger.LogException($"Error loading subdirectories for {path}", ex);
            }
        }

        private void treeViewFolders_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (e.Node?.Tag is string folderPath)
            {
                LoadFolderDetails(folderPath);

                // Lazy load subdirectories
                if (e.Node.Nodes.Count == 1 && e.Node.Nodes[0].Text == "Loading...")
                {
                    e.Node.Nodes.Clear();
                    LoadSubDirectories(e.Node, folderPath);
                }
            }
        }

        private void LoadFolderDetails(string folderPath)
        {
            listViewDetails.Items.Clear();

            if (!Directory.Exists(folderPath))
            {
                var item = listViewDetails.Items.Add("Folder not found");
                item.ForeColor = Color.Red;
                return;
            }

            try
            {
                // Add folders first
                var directories = Directory.GetDirectories(folderPath);
                foreach (var dir in directories.OrderBy(d => d))
                {
                    var dirInfo = new DirectoryInfo(dir);
                    var item = listViewDetails.Items.Add(dirInfo.Name);
                    item.SubItems.Add("Folder");
                    item.SubItems.Add("");
                    item.SubItems.Add(dirInfo.LastWriteTime.ToString("g"));
                    item.SubItems.Add(dir);
                    item.Tag = dir;
                    item.ImageIndex = 0; // Folder icon
                }

                // Add files
                var files = Directory.GetFiles(folderPath);
                foreach (var file in files.OrderBy(f => f))
                {
                    try
                    {
                        var fileInfo = new FileInfo(file);
                        var item = listViewDetails.Items.Add(fileInfo.Name);

                        var fileType = FileTypeHelper.GetFileType(file);
                        item.SubItems.Add(FileTypeHelper.GetFileTypeDisplayName(fileType));
                        item.SubItems.Add(FormatFileSize(fileInfo.Length));
                        item.SubItems.Add(fileInfo.LastWriteTime.ToString("g"));
                        item.SubItems.Add(file);
                        item.Tag = file;

                        // Color code by file type
                        var typeColor = FileTypeHelper.GetFileTypeColor(fileType);
                        item.ForeColor = typeColor;
                    }
                    catch (Exception ex)
                    {
                        DebugLogger.LogException($"Error loading file info for {file}", ex);
                    }
                }

                // Update status in tree node
                if (treeViewFolders.SelectedNode != null)
                {
                    int totalItems = directories.Length + files.Length;
                    treeViewFolders.SelectedNode.Text = $"{Path.GetFileName(folderPath)} ({totalItems} items)";
                }
            }
            catch (Exception ex)
            {
                var item = listViewDetails.Items.Add($"Error: {ex.Message}");
                item.ForeColor = Color.Red;
                DebugLogger.LogException($"Error loading folder details for {folderPath}", ex);
            }
        }

        private string FormatFileSize(long bytes)
        {
            string[] sizes = { "B", "KB", "MB", "GB", "TB" };
            double len = bytes;
            int order = 0;
            while (len >= 1024 && order < sizes.Length - 1)
            {
                order++;
                len = len / 1024;
            }
            return $"{len:0.##} {sizes[order]}";
        }

        private void listViewDetails_DoubleClick(object sender, EventArgs e)
        {
            if (listViewDetails.SelectedItems.Count == 0)
                return;

            var selectedItem = listViewDetails.SelectedItems[0];
            var path = selectedItem.Tag as string;

            if (string.IsNullOrEmpty(path))
                return;

            try
            {
                if (Directory.Exists(path))
                {
                    // Navigate to folder in tree
                    NavigateToFolderInTree(path);
                }
                else if (File.Exists(path))
                {
                    // Open file
                    OpenFile(path);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening item: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void NavigateToFolderInTree(string folderPath)
        {
            // Find and select the node in the tree
            TreeNode foundNode = FindNodeByPath(treeViewFolders.Nodes, folderPath);
            if (foundNode != null)
            {
                treeViewFolders.SelectedNode = foundNode;
                foundNode.EnsureVisible();
            }
        }

        private TreeNode? FindNodeByPath(TreeNodeCollection nodes, string path)
        {
            foreach (TreeNode node in nodes)
            {
                if (node.Tag is string nodePath && nodePath.Equals(path, StringComparison.OrdinalIgnoreCase))
                {
                    return node;
                }

                var found = FindNodeByPath(node.Nodes, path);
                if (found != null)
                    return found;
            }
            return null;
        }

        private void OpenFile(string filePath)
        {
            try
            {
                var fileType = FileTypeHelper.GetFileType(filePath);

                if (FileTypeHelper.CanViewInternally(fileType))
                {
                    // Use internal viewer
                    var viewerForm = new UniversalViewerForm(filePath);
                    viewerForm.Show();
                }
                else
                {
                    // Open with default application
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = filePath,
                        UseShellExecute = true
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening file: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                DebugLogger.LogException($"Error opening file {filePath}", ex);
            }
        }

        private void RefreshFolderView()
        {
            LoadFolderTree();

            // Reload details if a folder is selected
            if (treeViewFolders.SelectedNode?.Tag is string folderPath)
            {
                LoadFolderDetails(folderPath);
            }
        }

        #endregion

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                ClearImageCache();
                _context?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
