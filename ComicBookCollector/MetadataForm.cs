namespace ComicBookCollector
{
    public partial class MetadataForm : Form
    {
        private readonly ComicBook _comic;
        private ComicVineIssue? _comicVineData;
        private readonly string _libraryId;

        public MetadataForm(ComicBook comic, string libraryId)
        {
            _comic = comic;
            _libraryId = libraryId;
            InitializeComponent();
            LoadMetadata();
        }

        private void LoadMetadata()
        {
            Text = $"Metadata - {_comic.Title}";

            // Load cover image
            if (!string.IsNullOrEmpty(_comic.CoverImagePath) && File.Exists(_comic.CoverImagePath))
            {
                try
                {
                    pictureBoxCover.Image = Image.FromFile(_comic.CoverImagePath);
                }
                catch
                {
                    pictureBoxCover.BackColor = Color.LightGray;
                }
            }
            else
            {
                pictureBoxCover.BackColor = Color.LightGray;
            }

            // Populate basic metadata fields
            txtTitle.Text = _comic.Title;
            txtIssueNumber.Text = _comic.IssueNumber.ToString();
            txtPublisher.Text = _comic.Publisher;
            txtYear.Text = _comic.Year.ToString();
            txtCondition.Text = _comic.Condition;
            txtPurchasePrice.Text = _comic.PurchasePrice > 0 ? $"${_comic.PurchasePrice:F2}" : string.Empty;
            txtFilePath.Text = _comic.FilePath;
            txtNotes.Text = _comic.Notes;

            // Populate ComicVine metadata fields
            txtComicVineId.Text = _comic.ComicVineId?.ToString() ?? string.Empty;
            txtIssueName.Text = _comic.IssueName;
            txtSeriesName.Text = _comic.SeriesName;
            txtCoverDate.Text = _comic.CoverDate;
            txtWriter.Text = _comic.Writer;
            txtArtist.Text = _comic.Artist;
            txtDescription.Text = _comic.Description;
            txtCredits.Text = _comic.Credits;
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

            // Prepare search query from current comic metadata
            string searchQuery = _comic.Title;
            if (_comic.IssueNumber > 0)
            {
                searchQuery += $" {_comic.IssueNumber}";
            }

            using var searchForm = new ComicVineSearchForm(globalSettings.ComicVineApiKey, searchQuery);
            if (searchForm.ShowDialog() == DialogResult.OK && searchForm.SelectedIssue != null)
            {
                _comicVineData = searchForm.SelectedIssue;
                LogComicVineData();

                // Ask user if they want to save the ComicVine data
                var result = MessageBox.Show(
                    "Would you like to save this ComicVine metadata to the database?",
                    "Save Metadata",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    SaveComicVineDataToDatabase();
                }

                ShowComicVineMetadata();
            }
        }

        private void SaveComicVineDataToDatabase()
        {
            if (_comicVineData == null)
                return;

            try
            {
                using var context = new ComicBookContext();
                var comic = context.ComicBooks.Find(_comic.Id);
                if (comic == null)
                    return;

                // Save ComicVine data to database
                comic.ComicVineId = _comicVineData.Id;
                comic.IssueName = _comicVineData.Name ?? string.Empty;
                comic.SeriesName = _comicVineData.Volume?.Name ?? string.Empty;
                comic.VolumeId = _comicVineData.Volume?.Id;
                comic.CoverDate = _comicVineData.CoverDate ?? string.Empty;

                // Update publisher if from ComicVine
                if (_comicVineData.Volume?.Publisher != null)
                {
                    comic.Publisher = _comicVineData.Volume.Publisher.Name;
                }

                // Parse year from cover date
                if (!string.IsNullOrWhiteSpace(_comicVineData.CoverDate) && _comicVineData.CoverDate.Length >= 4)
                {
                    if (int.TryParse(_comicVineData.CoverDate.Substring(0, 4), out int year))
                    {
                        comic.Year = year;
                    }
                }

                // Extract writer and artist from person credits
                if (_comicVineData.PersonCredits != null && _comicVineData.PersonCredits.Any())
                {
                    var writers = _comicVineData.PersonCredits
                        .Where(p => p.Role?.Contains("writer", StringComparison.OrdinalIgnoreCase) == true)
                        .Select(p => p.Name);
                    comic.Writer = string.Join(", ", writers);

                    var artists = _comicVineData.PersonCredits
                        .Where(p => p.Role?.Contains("artist", StringComparison.OrdinalIgnoreCase) == true 
                                 || p.Role?.Contains("penciler", StringComparison.OrdinalIgnoreCase) == true
                                 || p.Role?.Contains("penciller", StringComparison.OrdinalIgnoreCase) == true)
                        .Select(p => p.Name);
                    comic.Artist = string.Join(", ", artists);

                    // Store all credits as JSON
                    comic.Credits = System.Text.Json.JsonSerializer.Serialize(_comicVineData.PersonCredits);
                }

                // Save description
                if (!string.IsNullOrWhiteSpace(_comicVineData.Description))
                {
                    // Strip HTML tags from description
                    var description = System.Text.RegularExpressions.Regex.Replace(
                        _comicVineData.Description,
                        "<.*?>",
                        string.Empty);
                    comic.Description = System.Net.WebUtility.HtmlDecode(description);
                }

                // Save cover image URL
                if (_comicVineData.Image != null)
                {
                    comic.CoverImageUrl = _comicVineData.Image.MediumUrl 
                                       ?? _comicVineData.Image.SmallUrl 
                                       ?? string.Empty;
                }

                context.SaveChanges();

                // Update the local comic object and refresh the form
                _comic.ComicVineId = comic.ComicVineId;
                _comic.IssueName = comic.IssueName;
                _comic.SeriesName = comic.SeriesName;
                _comic.VolumeId = comic.VolumeId;
                _comic.CoverDate = comic.CoverDate;
                _comic.Publisher = comic.Publisher;
                _comic.Year = comic.Year;
                _comic.Writer = comic.Writer;
                _comic.Artist = comic.Artist;
                _comic.Description = comic.Description;
                _comic.Credits = comic.Credits;
                _comic.CoverImageUrl = comic.CoverImageUrl;

                LoadMetadata();

                MessageBox.Show(
                    "ComicVine metadata has been saved to the database.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DebugLogger.Log("ComicVine metadata saved to database successfully");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to save ComicVine metadata: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                DebugLogger.LogException("Saving ComicVine metadata to database", ex);
            }
        }

        private void LogComicVineData()
        {
            if (_comicVineData == null)
                return;

            DebugLogger.Log("=== ComicVine Data Retrieved ===");
            DebugLogger.Log($"Comic: {_comic.Title} #{_comic.IssueNumber}");
            DebugLogger.Log($"ComicVine Issue ID: {_comicVineData.Id}");

            if (_comicVineData.Volume != null)
            {
                DebugLogger.Log($"Series: {_comicVineData.Volume.Name}");
                if (_comicVineData.Volume.Publisher != null)
                {
                    DebugLogger.Log($"Publisher: {_comicVineData.Volume.Publisher.Name}");
                }
                if (_comicVineData.Volume.StartYear != null)
                {
                    DebugLogger.Log($"Start Year: {_comicVineData.Volume.StartYear}");
                }
            }

            if (!string.IsNullOrWhiteSpace(_comicVineData.IssueNumber))
            {
                DebugLogger.Log($"Issue Number: {_comicVineData.IssueNumber}");
            }

            if (!string.IsNullOrWhiteSpace(_comicVineData.Name))
            {
                DebugLogger.Log($"Issue Name: {_comicVineData.Name}");
            }

            if (!string.IsNullOrWhiteSpace(_comicVineData.CoverDate))
            {
                DebugLogger.Log($"Cover Date: {_comicVineData.CoverDate}");
            }

            if (_comicVineData.PersonCredits != null && _comicVineData.PersonCredits.Any())
            {
                DebugLogger.Log($"Credits: {_comicVineData.PersonCredits.Count} person(s)");
                foreach (var credit in _comicVineData.PersonCredits.Take(5))
                {
                    DebugLogger.Log($"  - {credit.Name}: {credit.Role}");
                }
                if (_comicVineData.PersonCredits.Count > 5)
                {
                    DebugLogger.Log($"  ... and {_comicVineData.PersonCredits.Count - 5} more");
                }
            }

            if (!string.IsNullOrWhiteSpace(_comicVineData.Description))
            {
                var description = System.Text.RegularExpressions.Regex.Replace(
                    _comicVineData.Description,
                    "<.*?>",
                    string.Empty);
                description = System.Net.WebUtility.HtmlDecode(description);
                var truncatedDesc = description.Length > 200 
                    ? description.Substring(0, 200) + "..." 
                    : description;
                DebugLogger.Log($"Description: {truncatedDesc}");
            }

            if (_comicVineData.Image != null)
            {
                DebugLogger.Log($"Cover Image URL: {_comicVineData.Image.MediumUrl ?? _comicVineData.Image.SmallUrl ?? "N/A"}");
            }

            DebugLogger.Log("=== End ComicVine Data ===");
        }

        private void ShowComicVineMetadata()
        {
            if (_comicVineData == null)
                return;

            var sb = new System.Text.StringBuilder();
            sb.AppendLine("=== ComicVine Metadata ===");
            sb.AppendLine();

            if (_comicVineData.Volume != null)
            {
                sb.AppendLine($"Series: {_comicVineData.Volume.Name}");
                if (_comicVineData.Volume.Publisher != null)
                {
                    sb.AppendLine($"Publisher: {_comicVineData.Volume.Publisher.Name}");
                }
                if (_comicVineData.Volume.StartYear != null)
                {
                    sb.AppendLine($"Start Year: {_comicVineData.Volume.StartYear}");
                }
            }

            if (!string.IsNullOrWhiteSpace(_comicVineData.IssueNumber))
            {
                sb.AppendLine($"Issue Number: {_comicVineData.IssueNumber}");
            }

            if (!string.IsNullOrWhiteSpace(_comicVineData.Name))
            {
                sb.AppendLine($"Issue Name: {_comicVineData.Name}");
            }

            if (!string.IsNullOrWhiteSpace(_comicVineData.CoverDate))
            {
                sb.AppendLine($"Cover Date: {_comicVineData.CoverDate}");
            }

            if (_comicVineData.PersonCredits != null && _comicVineData.PersonCredits.Any())
            {
                sb.AppendLine();
                sb.AppendLine("Credits:");
                foreach (var credit in _comicVineData.PersonCredits.Take(10))
                {
                    sb.AppendLine($"  {credit.Name} - {credit.Role}");
                }
                if (_comicVineData.PersonCredits.Count > 10)
                {
                    sb.AppendLine($"  ... and {_comicVineData.PersonCredits.Count - 10} more");
                }
            }

            if (!string.IsNullOrWhiteSpace(_comicVineData.Description))
            {
                sb.AppendLine();
                sb.AppendLine("Description:");
                // Strip HTML tags from description
                var description = System.Text.RegularExpressions.Regex.Replace(
                    _comicVineData.Description,
                    "<.*?>",
                    string.Empty);
                // Decode HTML entities
                description = System.Net.WebUtility.HtmlDecode(description);
                sb.AppendLine(description);
            }

            MessageBox.Show(
                sb.ToString(),
                "ComicVine Metadata",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
