namespace ComicBookCollector
{
    public partial class ComicBookForm : Form
    {
        private ComicBook? _comicBook;
        private byte[]? _downloadedCoverImage;
        private readonly string _libraryId;

        public ComicBook? ComicBook => _comicBook;

        public ComicBookForm(string libraryId, ComicBook? comicBook = null)
        {
            InitializeComponent();
            _libraryId = libraryId;
            _comicBook = comicBook;

            if (_comicBook != null)
            {
                txtTitle.Text = _comicBook.Title;
                numIssueNumber.Value = _comicBook.IssueNumber;
                txtPublisher.Text = _comicBook.Publisher;
                numYear.Value = _comicBook.Year;
                cmbCondition.Text = _comicBook.Condition;
                numPrice.Value = _comicBook.PurchasePrice;
                txtNotes.Text = _comicBook.Notes;
                txtImagePath.Text = _comicBook.CoverImagePath;
                txtFilePath.Text = _comicBook.FilePath;

                if (!string.IsNullOrEmpty(_comicBook.CoverImagePath) && File.Exists(_comicBook.CoverImagePath))
                {
                    pictureBox.Image = Image.FromFile(_comicBook.CoverImagePath);
                }
            }
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif",
                Title = "Select Comic Book Cover"
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                txtImagePath.Text = dialog.FileName;
                pictureBox.Image = Image.FromFile(dialog.FileName);
            }
        }

        private void btnBrowseFile_Click(object sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Filter = "Comic Files|*.cbr;*.cbz|All Files|*.*",
                Title = "Select Comic Book File"
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                txtFilePath.Text = dialog.FileName;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Please enter a title.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_comicBook == null)
            {
                _comicBook = new ComicBook();
            }

            _comicBook.Title = txtTitle.Text;
            _comicBook.IssueNumber = (int)numIssueNumber.Value;
            _comicBook.Publisher = txtPublisher.Text;
            _comicBook.Year = (int)numYear.Value;
            _comicBook.Condition = cmbCondition.Text;
            _comicBook.PurchasePrice = numPrice.Value;
            _comicBook.Notes = txtNotes.Text;
            _comicBook.FilePath = txtFilePath.Text;

            // Compute file hash if file path is specified and exists
            if (!string.IsNullOrWhiteSpace(_comicBook.FilePath) && File.Exists(_comicBook.FilePath))
            {
                try
                {
                    var fileInfo = new FileInfo(_comicBook.FilePath);
                    _comicBook.FileSize = fileInfo.Length;
                    _comicBook.FileHash = FileHashService.ComputeFileHash(_comicBook.FilePath);
                }
                catch (Exception ex)
                {
                    DebugLogger.LogException("Computing file hash", ex);
                    // Non-fatal, continue without hash
                }
            }

            // Handle downloaded Comic Vine cover image
            if (_downloadedCoverImage != null && txtImagePath.Text == "[Downloaded from Comic Vine]")
            {
                try
                {
                    var settings = AppSettings.Load();
                    Directory.CreateDirectory(settings.ThumbnailCachePath);

                    var fileName = $"{_comicBook.Title.Replace(" ", "_")}_{_comicBook.IssueNumber}_cover.jpg";
                    fileName = string.Join("_", fileName.Split(Path.GetInvalidFileNameChars()));
                    var coverPath = Path.Combine(settings.ThumbnailCachePath, fileName);

                    File.WriteAllBytes(coverPath, _downloadedCoverImage);
                    _comicBook.CoverImagePath = coverPath;
                }
                catch (Exception ex)
                {
                    DebugLogger.LogException("Saving Comic Vine cover image", ex);
                    MessageBox.Show($"Failed to save cover image: {ex.Message}", 
                        "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                _comicBook.CoverImagePath = txtImagePath.Text;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private async void btnSearchComicVine_Click(object sender, EventArgs e)
        {
            var globalSettings = GlobalAppSettings.Load();

            if (string.IsNullOrWhiteSpace(globalSettings.ComicVineApiKey))
            {
                var result = MessageBox.Show(
                    "Comic Vine API key is not configured. Would you like to set it up in Preferences?",
                    "API Key Required",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information);

                if (result == DialogResult.Yes)
                {
                    var libraryManager = LibraryManager.Load();
                    var library = libraryManager.Libraries.FirstOrDefault(l => l.Id == _libraryId);
                    if (library != null)
                    {
                        var settings = AppSettings.Load(library);
                        using var prefsForm = new PreferencesForm(settings, _libraryId);
                        prefsForm.ShowDialog();

                        // Reload global settings after preferences dialog
                        globalSettings = GlobalAppSettings.Load();
                    }
                }

                // Check again after preferences dialog
                if (string.IsNullOrWhiteSpace(globalSettings.ComicVineApiKey))
                {
                    return;
                }
            }

            // Prepare search query from current fields
            string searchQuery = txtTitle.Text.Trim();
            if (numIssueNumber.Value > 0)
            {
                searchQuery += $" {numIssueNumber.Value}";
            }

            using var searchForm = new ComicVineSearchForm(globalSettings.ComicVineApiKey, searchQuery);
            if (searchForm.ShowDialog() == DialogResult.OK && searchForm.SelectedIssue != null)
            {
                await PopulateFromComicVineIssueAsync(searchForm.SelectedIssue);
            }
        }

        private async Task PopulateFromComicVineIssueAsync(ComicVineIssue issue)
        {
            try
            {
                // Populate basic fields
                if (!string.IsNullOrWhiteSpace(issue.Volume?.Name))
                {
                    txtTitle.Text = issue.Volume.Name;
                }

                if (int.TryParse(issue.IssueNumber, out int issueNum))
                {
                    numIssueNumber.Value = issueNum;
                }

                if (issue.Volume?.Publisher != null)
                {
                    txtPublisher.Text = issue.Volume.Publisher.Name;
                }

                // Parse year from cover date or start year
                if (!string.IsNullOrWhiteSpace(issue.CoverDate) && issue.CoverDate.Length >= 4)
                {
                    if (int.TryParse(issue.CoverDate.Substring(0, 4), out int year))
                    {
                        numYear.Value = year;
                    }
                }
                else if (!string.IsNullOrWhiteSpace(issue.Volume?.StartYear))
                {
                    if (int.TryParse(issue.Volume.StartYear, out int year))
                    {
                        numYear.Value = year;
                    }
                }

                // Populate notes with metadata
                var notes = new List<string>();

                if (_comicBook != null)
                {
                    _comicBook.ComicVineId = issue.Id;
                    _comicBook.CoverDate = issue.CoverDate ?? string.Empty;
                }

                if (!string.IsNullOrWhiteSpace(issue.Description))
                {
                    // Strip HTML tags from description
                    var description = System.Text.RegularExpressions.Regex.Replace(issue.Description, "<.*?>", string.Empty);
                    description = System.Net.WebUtility.HtmlDecode(description);
                    notes.Add($"Description: {description.Trim()}");

                    if (_comicBook != null)
                    {
                        _comicBook.Description = description.Trim();
                    }
                }

                // Add credits
                if (issue.PersonCredits != null && issue.PersonCredits.Any())
                {
                    var writers = issue.PersonCredits
                        .Where(p => p.Role != null && p.Role.Contains("writer", StringComparison.OrdinalIgnoreCase))
                        .Select(p => p.Name)
                        .ToList();

                    var artists = issue.PersonCredits
                        .Where(p => p.Role != null && p.Role.Contains("artist", StringComparison.OrdinalIgnoreCase))
                        .Select(p => p.Name)
                        .ToList();

                    if (writers.Any())
                    {
                        var writerList = string.Join(", ", writers);
                        notes.Add($"Writer(s): {writerList}");
                        if (_comicBook != null)
                        {
                            _comicBook.Writer = writerList;
                        }
                    }

                    if (artists.Any())
                    {
                        var artistList = string.Join(", ", artists);
                        notes.Add($"Artist(s): {artistList}");
                        if (_comicBook != null)
                        {
                            _comicBook.Artist = artistList;
                        }
                    }
                }

                notes.Add($"Comic Vine ID: {issue.Id}");

                // Append to existing notes or replace
                if (!string.IsNullOrWhiteSpace(txtNotes.Text))
                {
                    txtNotes.Text += Environment.NewLine + Environment.NewLine + string.Join(Environment.NewLine, notes);
                }
                else
                {
                    txtNotes.Text = string.Join(Environment.NewLine, notes);
                }

                // Download cover image
                if (issue.Image != null && !string.IsNullOrWhiteSpace(issue.Image.MediumUrl))
                {
                    try
                    {
                        var globalSettings = GlobalAppSettings.Load();
                        var service = new ComicVineService(globalSettings.ComicVineApiKey);

                        _downloadedCoverImage = await service.DownloadCoverImageAsync(issue.Image.MediumUrl);

                        if (_downloadedCoverImage != null)
                        {
                            using var ms = new MemoryStream(_downloadedCoverImage);
                            pictureBox.Image = Image.FromStream(ms);
                            txtImagePath.Text = "[Downloaded from Comic Vine]";
                        }
                    }
                    catch (Exception ex)
                    {
                        DebugLogger.LogException("Downloading Comic Vine cover image", ex);
                        MessageBox.Show("Cover image download failed, but metadata was imported successfully.", 
                            "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }

                MessageBox.Show("Comic metadata imported successfully from Comic Vine!", 
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                DebugLogger.LogException("Populating from Comic Vine issue", ex);
                MessageBox.Show($"Error populating comic data: {ex.Message}", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
