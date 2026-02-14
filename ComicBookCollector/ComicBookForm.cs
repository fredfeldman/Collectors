namespace ComicBookCollector
{
    public partial class ComicBookForm : Form
    {
        private ComicBook? _comicBook;
        private byte[]? _downloadedCoverImage;

        public ComicBook? ComicBook => _comicBook;

        public ComicBookForm(ComicBook? comicBook = null)
        {
            InitializeComponent();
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
            var settings = AppSettings.Load();

            if (string.IsNullOrWhiteSpace(settings.ComicVineApiKey))
            {
                var result = MessageBox.Show(
                    "Comic Vine API key is not configured. Would you like to set it up in Preferences?",
                    "API Key Required",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information);

                if (result == DialogResult.Yes)
                {
                    using var prefsForm = new PreferencesForm(settings);
                    prefsForm.ShowDialog();
                }
                return;
            }

            // Prepare search query from current fields
            string searchQuery = txtTitle.Text.Trim();
            if (numIssueNumber.Value > 0)
            {
                searchQuery += $" {numIssueNumber.Value}";
            }

            using var searchForm = new ComicVineSearchForm(settings.ComicVineApiKey, searchQuery);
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
                        var settings = AppSettings.Load();
                        var service = new ComicVineService(settings.ComicVineApiKey);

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
