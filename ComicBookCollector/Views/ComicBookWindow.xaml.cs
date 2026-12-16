using System.IO;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace ComicBookCollector
{
    /// <summary>
    /// Add/edit dialog for a single comic book.
    /// </summary>
    public partial class ComicBookWindow : Window
    {
        private const string DownloadedCoverMarker = "[Downloaded from Comic Vine]";
        private const int CoverDecodeWidth = 500;
        private const int CoverDecodeHeight = 720;

        private ComicBook? _comicBook;
        private byte[]? _downloadedCoverImage;
        private readonly string _libraryId;
        private int _coverLoadVersion;
        private bool _closed;

        // Comic Vine values applied to the comic on Save (so Cancel leaves the comic untouched)
        private ComicVinePending? _pendingVine;

        private sealed class ComicVinePending
        {
            public int ComicVineId;
            public string CoverDate = string.Empty;
            public string? Description;
            public string? Writer;
            public string? Artist;
        }

        public ComicBook? ComicBook => _comicBook;

        public ComicBookWindow(string libraryId, ComicBook? comicBook = null)
        {
            InitializeComponent();
            _libraryId = libraryId;
            _comicBook = comicBook;

            if (_comicBook != null)
            {
                txtTitle.Text = _comicBook.Title;
                txtIssueNumber.Text = Math.Clamp(_comicBook.IssueNumber, 0, 10000).ToString(CultureInfo.CurrentCulture);
                txtPublisher.Text = _comicBook.Publisher;
                txtYear.Text = Math.Clamp(_comicBook.Year, 1900, 2100).ToString(CultureInfo.CurrentCulture);
                SelectCondition(_comicBook.Condition);
                txtPrice.Text = _comicBook.PurchasePrice.ToString("F2", CultureInfo.CurrentCulture);
                txtNotes.Text = _comicBook.Notes;
                txtImagePath.Text = _comicBook.CoverImagePath;
                txtFilePath.Text = _comicBook.FilePath;

                if (!string.IsNullOrEmpty(_comicBook.CoverImagePath))
                    LoadCoverFromFile(_comicBook.CoverImagePath);
            }
            else
            {
                txtYear.Text = DateTime.Now.Year.ToString(CultureInfo.CurrentCulture);
                txtPrice.Text = 0m.ToString("F2", CultureInfo.CurrentCulture);
            }

            Loaded += (_, _) => txtTitle.Focus();
            Closed += (_, _) => _closed = true;
        }

        private void SelectCondition(string? condition)
        {
            cmbCondition.SelectedItem = cmbCondition.Items.OfType<ComboBoxItem>()
                .FirstOrDefault(i => string.Equals(i.Content as string, condition, StringComparison.OrdinalIgnoreCase));
        }

        private string SelectedCondition => (cmbCondition.SelectedItem as ComboBoxItem)?.Content as string ?? string.Empty;

        private async void LoadCoverFromFile(string path)
        {
            int version = ++_coverLoadVersion;
            try
            {
                var bitmap = await Task.Run(() => ImageHelpers.LoadScaledBitmapSource(path, CoverDecodeWidth, CoverDecodeHeight));
                if (version == _coverLoadVersion)
                    imgCover.Source = bitmap;
            }
            catch (Exception ex)
            {
                DebugLogger.LogException("Loading cover preview", ex);
            }
        }

        private void BtnBrowse_Click(object sender, RoutedEventArgs e)
        {
            var file = Dialogs.PickFile(this, "Select Comic Book Cover", "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.webp");
            if (file == null)
                return;

            txtImagePath.Text = file;
            _downloadedCoverImage = null;
            LoadCoverFromFile(file);
        }

        private void BtnBrowseFile_Click(object sender, RoutedEventArgs e)
        {
            var file = Dialogs.PickFile(this, "Select Comic Book File", "Comic Files|*.cbr;*.cbz|All Files|*.*");
            if (file != null)
                txtFilePath.Text = file;
        }

        private bool TryReadNumbers(out int issueNumber, out int year, out decimal price)
        {
            year = 0;
            price = 0;

            if (!int.TryParse(txtIssueNumber.Text.Trim(), NumberStyles.Integer, CultureInfo.CurrentCulture, out issueNumber)
                || issueNumber < 0 || issueNumber > 10000)
            {
                Dialogs.Warn(this, "Please enter an issue number between 0 and 10000.", "Validation Error");
                txtIssueNumber.Focus();
                return false;
            }

            if (!int.TryParse(txtYear.Text.Trim(), NumberStyles.Integer, CultureInfo.CurrentCulture, out year)
                || year < 1900 || year > 2100)
            {
                Dialogs.Warn(this, "Please enter a year between 1900 and 2100.", "Validation Error");
                txtYear.Focus();
                return false;
            }

            var priceText = txtPrice.Text.Trim();
            if (priceText.Length == 0)
            {
                price = 0;
            }
            else if (!decimal.TryParse(priceText, NumberStyles.Currency, CultureInfo.CurrentCulture, out price)
                     || price < 0 || price > 100000)
            {
                Dialogs.Warn(this, "Please enter a purchase price between 0 and 100000.", "Validation Error");
                txtPrice.Focus();
                return false;
            }

            price = Math.Round(price, 2);
            return true;
        }

        private async void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                Dialogs.Warn(this, "Please enter a title.", "Validation Error");
                txtTitle.Focus();
                return;
            }

            if (!TryReadNumbers(out int issueNumber, out int year, out decimal price))
                return;

            // Hash the file (non-fatal); off the UI thread since files can be large
            var filePath = txtFilePath.Text;
            long? fileSize = null;
            string? fileHash = null;
            if (!string.IsNullOrWhiteSpace(filePath) && File.Exists(filePath))
            {
                btnSave.IsEnabled = false;
                try
                {
                    (fileSize, fileHash) = await Task.Run(() => (new FileInfo(filePath).Length, FileHashService.ComputeFileHash(filePath)));
                }
                catch (Exception ex)
                {
                    DebugLogger.LogException("Computing file hash", ex);
                }
                finally
                {
                    btnSave.IsEnabled = true;
                }

                if (_closed)
                    return;
            }

            var comic = _comicBook ?? new ComicBook();

            comic.Title = txtTitle.Text;
            comic.IssueNumber = issueNumber;
            comic.Publisher = txtPublisher.Text;
            comic.Year = year;
            comic.Condition = SelectedCondition;
            comic.PurchasePrice = price;
            comic.Notes = txtNotes.Text;
            comic.FilePath = filePath;
            if (fileSize.HasValue && fileHash != null)
            {
                comic.FileSize = fileSize.Value;
                comic.FileHash = fileHash;
            }

            if (_pendingVine != null)
            {
                comic.ComicVineId = _pendingVine.ComicVineId;
                comic.CoverDate = _pendingVine.CoverDate;
                if (_pendingVine.Description != null) comic.Description = _pendingVine.Description;
                if (_pendingVine.Writer != null) comic.Writer = _pendingVine.Writer;
                if (_pendingVine.Artist != null) comic.Artist = _pendingVine.Artist;
            }

            if (_downloadedCoverImage != null && txtImagePath.Text == DownloadedCoverMarker)
            {
                try
                {
                    var cachePath = GetThumbnailCachePath();
                    Directory.CreateDirectory(cachePath);

                    var fileName = $"{comic.Title.Replace(" ", "_")}_{comic.IssueNumber}_cover.jpg";
                    fileName = string.Join("_", fileName.Split(Path.GetInvalidFileNameChars()));
                    var coverPath = Path.Combine(cachePath, fileName);

                    File.WriteAllBytes(coverPath, _downloadedCoverImage);
                    comic.CoverImagePath = coverPath;
                }
                catch (Exception ex)
                {
                    DebugLogger.LogException("Saving Comic Vine cover image", ex);
                    Dialogs.Warn(this, $"Failed to save cover image: {ex.Message}", "Warning");
                }
            }
            else
            {
                comic.CoverImagePath = txtImagePath.Text;
            }

            _comicBook = comic;
            DialogResult = true;
        }

        /// <summary>Thumbnail cache folder of this window's library (legacy path as fallback).</summary>
        private string GetThumbnailCachePath()
        {
            try
            {
                var library = LibraryManager.Load().Libraries.FirstOrDefault(l => l.Id == _libraryId);
                if (library != null)
                {
                    var path = AppSettings.Load(library).ThumbnailCachePath;
                    if (!string.IsNullOrWhiteSpace(path))
                        return path;
                }
            }
            catch (Exception ex)
            {
                DebugLogger.LogException("Resolving library thumbnail cache path", ex);
            }
            return AppSettings.Load().ThumbnailCachePath;
        }

        private async void BtnSearchComicVine_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var apiKey = ComicVineSetup.EnsureApiKey(this, _libraryId);
                if (apiKey == null)
                    return;

                string searchQuery = txtTitle.Text.Trim();
                if (int.TryParse(txtIssueNumber.Text.Trim(), NumberStyles.Integer, CultureInfo.CurrentCulture, out int issueNumber)
                    && issueNumber > 0)
                {
                    searchQuery += $" {issueNumber}";
                }

                var searchWindow = new ComicVineSearchWindow(apiKey, searchQuery) { Owner = this };
                if (searchWindow.ShowDialog() == true && searchWindow.SelectedIssue != null)
                {
                    await PopulateFromComicVineIssueAsync(searchWindow.SelectedIssue, apiKey);
                }
            }
            catch (Exception ex)
            {
                DebugLogger.LogException("Comic Vine search", ex);
                Dialogs.Error(this, $"Comic Vine search failed: {ex.Message}", "Error");
            }
        }

        private async Task PopulateFromComicVineIssueAsync(ComicVineIssue issue, string apiKey)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(issue.Volume?.Name))
                    txtTitle.Text = issue.Volume.Name;

                if (int.TryParse(issue.IssueNumber, out int issueNum))
                    txtIssueNumber.Text = Math.Clamp(issueNum, 0, 10000).ToString(CultureInfo.CurrentCulture);

                if (issue.Volume?.Publisher != null)
                    txtPublisher.Text = issue.Volume.Publisher.Name;

                // Year from cover date, else volume start year
                if (!string.IsNullOrWhiteSpace(issue.CoverDate) && issue.CoverDate.Length >= 4)
                {
                    if (int.TryParse(issue.CoverDate.Substring(0, 4), out int year))
                        txtYear.Text = Math.Clamp(year, 1900, 2100).ToString(CultureInfo.CurrentCulture);
                }
                else if (!string.IsNullOrWhiteSpace(issue.Volume?.StartYear))
                {
                    if (int.TryParse(issue.Volume.StartYear, out int year))
                        txtYear.Text = Math.Clamp(year, 1900, 2100).ToString(CultureInfo.CurrentCulture);
                }

                var notes = new List<string>();
                var pending = new ComicVinePending
                {
                    ComicVineId = issue.Id,
                    CoverDate = issue.CoverDate ?? string.Empty
                };

                if (!string.IsNullOrWhiteSpace(issue.Description))
                {
                    var description = Regex.Replace(issue.Description, "<.*?>", string.Empty);
                    description = System.Net.WebUtility.HtmlDecode(description);
                    notes.Add($"Description: {description.Trim()}");
                    pending.Description = description.Trim();
                }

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
                        pending.Writer = writerList;
                    }

                    if (artists.Any())
                    {
                        var artistList = string.Join(", ", artists);
                        notes.Add($"Artist(s): {artistList}");
                        pending.Artist = artistList;
                    }
                }

                _pendingVine = pending;
                notes.Add($"Comic Vine ID: {issue.Id}");

                if (!string.IsNullOrWhiteSpace(txtNotes.Text))
                    txtNotes.Text += Environment.NewLine + Environment.NewLine + string.Join(Environment.NewLine, notes);
                else
                    txtNotes.Text = string.Join(Environment.NewLine, notes);

                // Download and preview the cover
                if (issue.Image != null && !string.IsNullOrWhiteSpace(issue.Image.MediumUrl))
                {
                    try
                    {
                        var service = new ComicVineService(apiKey);
                        var bytes = await service.DownloadCoverImageAsync(issue.Image.MediumUrl);

                        if (bytes != null)
                        {
                            BitmapSource? bitmap = await Task.Run(() => ImageHelpers.DecodeToBitmapSource(bytes));
                            _downloadedCoverImage = bytes;
                            _coverLoadVersion++;
                            imgCover.Source = bitmap;
                            txtImagePath.Text = DownloadedCoverMarker;
                        }
                    }
                    catch (Exception ex)
                    {
                        DebugLogger.LogException("Downloading Comic Vine cover image", ex);
                        Dialogs.Warn(this, "Cover image download failed, but metadata was imported successfully.", "Warning");
                    }
                }

                Dialogs.Info(this, "Comic metadata imported successfully from Comic Vine!", "Success");
            }
            catch (Exception ex)
            {
                DebugLogger.LogException("Populating from Comic Vine issue", ex);
                Dialogs.Error(this, $"Error populating comic data: {ex.Message}", "Error");
            }
        }
    }
}
