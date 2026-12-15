using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;

namespace ComicBookCollector
{
    /// <summary>
    /// Read-only view of a comic's metadata with Comic Vine lookup/save.
    /// </summary>
    public partial class MetadataWindow : Window
    {
        private readonly ComicBook _comic;
        private readonly string _libraryId;
        private readonly string _databasePath;
        private ComicVineIssue? _comicVineData;
        private int _coverLoadVersion;

        /// <summary>True once Comic Vine data was written to the database (caller should refresh).</summary>
        public bool MetadataSaved { get; private set; }

        public MetadataWindow(ComicBook comic, string libraryId, string databasePath)
        {
            _comic = comic;
            _libraryId = libraryId;
            _databasePath = databasePath;
            InitializeComponent();
            LoadMetadata();

            PreviewKeyDown += (_, e) =>
            {
                if (e.Key == Key.Escape)
                {
                    e.Handled = true;
                    Close();
                }
            };
        }

        private void LoadMetadata()
        {
            Title = $"Metadata - {_comic.Title}";

            LoadCover(_comic.CoverImagePath);

            // Basic fields
            txtTitle.Text = _comic.Title;
            txtIssueNumber.Text = _comic.IssueNumber.ToString();
            txtPublisher.Text = _comic.Publisher;
            txtYear.Text = _comic.Year.ToString();
            txtCondition.Text = _comic.Condition;
            txtPurchasePrice.Text = _comic.PurchasePrice > 0 ? $"${_comic.PurchasePrice:F2}" : string.Empty;
            txtFilePath.Text = _comic.FilePath;
            txtNotes.Text = _comic.Notes;

            // Comic Vine fields
            txtComicVineId.Text = _comic.ComicVineId?.ToString() ?? string.Empty;
            txtIssueName.Text = _comic.IssueName;
            txtSeriesName.Text = _comic.SeriesName;
            txtCoverDate.Text = _comic.CoverDate;
            txtWriter.Text = _comic.Writer;
            txtArtist.Text = _comic.Artist;
            txtDescription.Text = _comic.Description;
            txtCredits.Text = _comic.Credits;
        }

        private async void LoadCover(string? path)
        {
            int version = ++_coverLoadVersion;
            if (string.IsNullOrEmpty(path))
            {
                imgCover.Source = null;
                return;
            }

            try
            {
                var bitmap = await Task.Run(() => ImageHelpers.LoadScaledBitmapSource(path, 400, 600));
                if (version == _coverLoadVersion)
                    imgCover.Source = bitmap;
            }
            catch (Exception ex)
            {
                DebugLogger.LogException("Loading metadata cover", ex);
            }
        }

        private void BtnSearchComicVine_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var apiKey = ComicVineSetup.EnsureApiKey(this, _libraryId);
                if (apiKey == null)
                    return;

                string searchQuery = _comic.Title;
                if (_comic.IssueNumber > 0)
                    searchQuery += $" {_comic.IssueNumber}";

                var searchWindow = new ComicVineSearchWindow(apiKey, searchQuery) { Owner = this };
                if (searchWindow.ShowDialog() == true && searchWindow.SelectedIssue != null)
                {
                    _comicVineData = searchWindow.SelectedIssue;
                    LogComicVineData();

                    if (Dialogs.Confirm(this, "Would you like to save this ComicVine metadata to the database?", "Save Metadata"))
                        SaveComicVineDataToDatabase();

                    ShowComicVineMetadata();
                }
            }
            catch (Exception ex)
            {
                DebugLogger.LogException("ComicVine search from metadata window", ex);
                Dialogs.Error(this, $"ComicVine search failed: {ex.Message}", "Error");
            }
        }

        private static string StripHtml(string html) =>
            System.Net.WebUtility.HtmlDecode(Regex.Replace(html, "<.*?>", string.Empty));

        private void SaveComicVineDataToDatabase()
        {
            if (_comicVineData == null)
                return;

            try
            {
                // Use this library's database, not the legacy default
                using var context = new ComicBookContext(_databasePath);
                var comic = context.ComicBooks.Find(_comic.Id);
                if (comic == null)
                {
                    Dialogs.Warn(this, "This comic could not be found in the library database.", "Save Metadata");
                    return;
                }

                comic.ComicVineId = _comicVineData.Id;
                comic.IssueName = _comicVineData.Name ?? string.Empty;
                comic.SeriesName = _comicVineData.Volume?.Name ?? string.Empty;
                comic.VolumeId = _comicVineData.Volume?.Id;
                comic.CoverDate = _comicVineData.CoverDate ?? string.Empty;

                if (_comicVineData.Volume?.Publisher != null)
                    comic.Publisher = _comicVineData.Volume.Publisher.Name;

                if (!string.IsNullOrWhiteSpace(_comicVineData.CoverDate) && _comicVineData.CoverDate.Length >= 4
                    && int.TryParse(_comicVineData.CoverDate.Substring(0, 4), out int year))
                {
                    comic.Year = year;
                }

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

                    // All credits as JSON
                    comic.Credits = System.Text.Json.JsonSerializer.Serialize(_comicVineData.PersonCredits);
                }

                if (!string.IsNullOrWhiteSpace(_comicVineData.Description))
                    comic.Description = StripHtml(_comicVineData.Description);

                if (_comicVineData.Image != null)
                {
                    comic.CoverImageUrl = _comicVineData.Image.MediumUrl
                                       ?? _comicVineData.Image.SmallUrl
                                       ?? string.Empty;
                }

                context.SaveChanges();
                MetadataSaved = true;

                // Mirror into the caller's object and refresh the view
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

                Dialogs.Info(this, "ComicVine metadata has been saved to the database.", "Success");
                DebugLogger.Log("ComicVine metadata saved to database successfully");
            }
            catch (Exception ex)
            {
                Dialogs.Error(this, $"Failed to save ComicVine metadata: {ex.Message}", "Error");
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
                    DebugLogger.Log($"Publisher: {_comicVineData.Volume.Publisher.Name}");
                if (_comicVineData.Volume.StartYear != null)
                    DebugLogger.Log($"Start Year: {_comicVineData.Volume.StartYear}");
            }

            if (!string.IsNullOrWhiteSpace(_comicVineData.IssueNumber))
                DebugLogger.Log($"Issue Number: {_comicVineData.IssueNumber}");

            if (!string.IsNullOrWhiteSpace(_comicVineData.Name))
                DebugLogger.Log($"Issue Name: {_comicVineData.Name}");

            if (!string.IsNullOrWhiteSpace(_comicVineData.CoverDate))
                DebugLogger.Log($"Cover Date: {_comicVineData.CoverDate}");

            if (_comicVineData.PersonCredits != null && _comicVineData.PersonCredits.Any())
            {
                DebugLogger.Log($"Credits: {_comicVineData.PersonCredits.Count} person(s)");
                foreach (var credit in _comicVineData.PersonCredits.Take(5))
                    DebugLogger.Log($"  - {credit.Name}: {credit.Role}");
                if (_comicVineData.PersonCredits.Count > 5)
                    DebugLogger.Log($"  ... and {_comicVineData.PersonCredits.Count - 5} more");
            }

            if (!string.IsNullOrWhiteSpace(_comicVineData.Description))
            {
                var description = StripHtml(_comicVineData.Description);
                var truncatedDesc = description.Length > 200 ? description.Substring(0, 200) + "..." : description;
                DebugLogger.Log($"Description: {truncatedDesc}");
            }

            if (_comicVineData.Image != null)
                DebugLogger.Log($"Cover Image URL: {_comicVineData.Image.MediumUrl ?? _comicVineData.Image.SmallUrl ?? "N/A"}");

            DebugLogger.Log("=== End ComicVine Data ===");
        }

        private void ShowComicVineMetadata()
        {
            if (_comicVineData == null)
                return;

            var sb = new StringBuilder();
            sb.AppendLine("=== ComicVine Metadata ===");
            sb.AppendLine();

            if (_comicVineData.Volume != null)
            {
                sb.AppendLine($"Series: {_comicVineData.Volume.Name}");
                if (_comicVineData.Volume.Publisher != null)
                    sb.AppendLine($"Publisher: {_comicVineData.Volume.Publisher.Name}");
                if (_comicVineData.Volume.StartYear != null)
                    sb.AppendLine($"Start Year: {_comicVineData.Volume.StartYear}");
            }

            if (!string.IsNullOrWhiteSpace(_comicVineData.IssueNumber))
                sb.AppendLine($"Issue Number: {_comicVineData.IssueNumber}");

            if (!string.IsNullOrWhiteSpace(_comicVineData.Name))
                sb.AppendLine($"Issue Name: {_comicVineData.Name}");

            if (!string.IsNullOrWhiteSpace(_comicVineData.CoverDate))
                sb.AppendLine($"Cover Date: {_comicVineData.CoverDate}");

            if (_comicVineData.PersonCredits != null && _comicVineData.PersonCredits.Any())
            {
                sb.AppendLine();
                sb.AppendLine("Credits:");
                foreach (var credit in _comicVineData.PersonCredits.Take(10))
                    sb.AppendLine($"  {credit.Name} - {credit.Role}");
                if (_comicVineData.PersonCredits.Count > 10)
                    sb.AppendLine($"  ... and {_comicVineData.PersonCredits.Count - 10} more");
            }

            if (!string.IsNullOrWhiteSpace(_comicVineData.Description))
            {
                sb.AppendLine();
                sb.AppendLine("Description:");
                sb.AppendLine(StripHtml(_comicVineData.Description));
            }

            Dialogs.Info(this, sb.ToString(), "ComicVine Metadata");
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
