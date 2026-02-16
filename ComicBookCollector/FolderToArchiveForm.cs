namespace ComicBookCollector
{
    public partial class FolderToArchiveForm : Form
    {
        private readonly AppSettings _settings;
        public ComicBook? CreatedComicBook { get; private set; }
        public string? CreatedArchivePath { get; private set; }

        public FolderToArchiveForm(AppSettings settings)
        {
            InitializeComponent();
            _settings = settings;

            // Set default output folder to library folder or temp
            if (!string.IsNullOrWhiteSpace(_settings.LibraryFolder) && Directory.Exists(_settings.LibraryFolder))
            {
                txtOutputFolder.Text = _settings.LibraryFolder;
            }
            else
            {
                txtOutputFolder.Text = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                    "Comics");
            }
        }

        private void btnBrowseSource_Click(object sender, EventArgs e)
        {
            using var dialog = new FolderBrowserDialog
            {
                Description = "Select folder containing comic images",
                UseDescriptionForTitle = true
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                txtSourceFolder.Text = dialog.SelectedPath;
                LoadImagePreview(dialog.SelectedPath);
                SuggestMetadataFromFolder(dialog.SelectedPath);
            }
        }

        private void LoadImagePreview(string folderPath)
        {
            lstImageFiles.Items.Clear();

            try
            {
                var archiveCreator = new ArchiveCreator();
                var imageFiles = Directory.GetFiles(folderPath, "*.*", SearchOption.TopDirectoryOnly)
                    .Where(file => new[] { ".jpg", ".jpeg", ".png", ".bmp", ".gif", ".webp" }
                        .Contains(Path.GetExtension(file).ToLower()))
                    .OrderBy(file => file, new NaturalStringComparer())
                    .ToList();

                if (imageFiles.Count == 0)
                {
                    lstImageFiles.Items.Add("No image files found in this folder.");
                    return;
                }

                lstImageFiles.Items.Add($"Found {imageFiles.Count} image file(s):");
                foreach (var file in imageFiles)
                {
                    lstImageFiles.Items.Add($"  • {Path.GetFileName(file)}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading folder contents: {ex.Message}", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SuggestMetadataFromFolder(string folderPath)
        {
            // Try to parse folder name for comic metadata
            var folderName = Path.GetFileName(folderPath);

            // Simple heuristic: if folder name contains numbers, try to extract them
            var match = System.Text.RegularExpressions.Regex.Match(folderName, @"(.+?)\s*[#]?\s*(\d+)");
            if (match.Success)
            {
                txtTitle.Text = match.Groups[1].Value.Trim();
                if (int.TryParse(match.Groups[2].Value, out int issueNum))
                {
                    numIssueNumber.Value = issueNum;
                }
            }
            else
            {
                txtTitle.Text = folderName;
            }

            UpdateFileName(null, EventArgs.Empty);
        }

        private void btnBrowseOutput_Click(object sender, EventArgs e)
        {
            using var dialog = new FolderBrowserDialog
            {
                Description = "Select output folder for the archive",
                UseDescriptionForTitle = true,
                SelectedPath = txtOutputFolder.Text
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                txtOutputFolder.Text = dialog.SelectedPath;
            }
        }

        private void UpdateFileName(object? sender, EventArgs e)
        {
            var title = txtTitle.Text.Trim();
            var issueNumber = (int)numIssueNumber.Value;
            var year = (int)numYear.Value;
            var publisher = txtPublisher.Text.Trim();

            if (!string.IsNullOrWhiteSpace(title))
            {
                var fileName = ArchiveCreator.GenerateArchiveFileName(title, issueNumber, year, publisher);
                txtFileName.Text = fileName;
            }
        }

        private void rbFormat_CheckedChanged(object sender, EventArgs e)
        {
            // Update file extension based on format
            UpdateFileName(null, EventArgs.Empty);
        }

        private async void btnCreate_Click(object sender, EventArgs e)
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(txtSourceFolder.Text))
            {
                MessageBox.Show("Please select a source folder.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Please enter a title for the comic.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtOutputFolder.Text))
            {
                MessageBox.Show("Please select an output folder.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFileName.Text))
            {
                MessageBox.Show("Please enter a file name.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Ensure output folder exists
            try
            {
                Directory.CreateDirectory(txtOutputFolder.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not create output folder: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Determine format
            var format = rbCBZ.Checked ? ArchiveCreator.ArchiveFormat.CBZ : ArchiveCreator.ArchiveFormat.CBR;
            var extension = format == ArchiveCreator.ArchiveFormat.CBZ ? ".cbz" : ".cbr";
            var outputPath = Path.Combine(txtOutputFolder.Text, txtFileName.Text + extension);

            // Check if file already exists
            if (File.Exists(outputPath))
            {
                var result = MessageBox.Show(
                    $"File '{Path.GetFileName(outputPath)}' already exists. Overwrite?",
                    "File Exists",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                {
                    return;
                }
            }

            // Create archive with progress dialog
            try
            {
                btnCreate.Enabled = false;
                btnCancel.Enabled = false;
                Cursor = Cursors.WaitCursor;

                using var progressForm = new ImportProgressForm();
                var progress = new Progress<string>(msg => progressForm.UpdateProgress(msg));

                // Show progress form
                var progressTask = Task.Run(async () =>
                {
                    var archiveCreator = new ArchiveCreator();
                    return await archiveCreator.CreateArchiveFromFolderAsync(
                        txtSourceFolder.Text,
                        outputPath,
                        format,
                        progress);
                });

                progressForm.Show(this);
                CreatedArchivePath = await progressTask;
                progressForm.SetComplete();
                progressForm.Close();

                // Create comic book entry if requested
                if (chkAddToCollection.Checked)
                {
                    CreatedComicBook = new ComicBook
                    {
                        Title = txtTitle.Text.Trim(),
                        IssueNumber = (int)numIssueNumber.Value,
                        Publisher = txtPublisher.Text.Trim(),
                        Year = (int)numYear.Value,
                        FilePath = CreatedArchivePath,
                        Notes = $"Created from folder: {txtSourceFolder.Text}"
                    };

                    // Try to extract cover image
                    await ExtractCoverImageAsync(CreatedArchivePath);

                    // Compute file hash for duplicate detection
                    try
                    {
                        var fileInfo = new FileInfo(CreatedArchivePath);
                        CreatedComicBook.FileSize = fileInfo.Length;
                        CreatedComicBook.FileHash = await FileHashService.ComputeFileHashAsync(CreatedArchivePath);
                        DebugLogger.Log($"Computed hash for created archive: {CreatedComicBook.FileHash}");
                    }
                    catch (Exception ex)
                    {
                        DebugLogger.LogException("Computing hash for created archive", ex);
                        // Non-fatal, continue without hash
                    }
                }

                MessageBox.Show(
                    $"Archive created successfully!\n\nLocation: {CreatedArchivePath}",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                DebugLogger.LogException("Creating archive from folder", ex);
                MessageBox.Show($"Error creating archive: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnCreate.Enabled = true;
                btnCancel.Enabled = true;
                Cursor = Cursors.Default;
            }
        }

        private async Task ExtractCoverImageAsync(string archivePath)
        {
            try
            {
                // Use CbrImporter to extract the cover
                var importer = new CbrImporter(_settings);
                var comic = await importer.ExtractComicInfoAsync(archivePath);

                if (comic != null && CreatedComicBook != null)
                {
                    CreatedComicBook.CoverImagePath = comic.CoverImagePath;
                }
            }
            catch (Exception ex)
            {
                DebugLogger.LogException("Extracting cover from created archive", ex);
                // Non-fatal, just log it
            }
        }
    }
}
