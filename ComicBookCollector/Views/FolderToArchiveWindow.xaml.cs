using System.IO;
using System.ComponentModel;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ComicBookCollector
{
    public partial class FolderToArchiveWindow : Window
    {
        private static readonly string[] ImageExtensions = { ".jpg", ".jpeg", ".png", ".bmp", ".gif", ".webp" };

        private readonly AppSettings _settings;
        private bool _isBusy;

        public ComicBook? CreatedComicBook { get; private set; }
        public string? CreatedArchivePath { get; private set; }

        public FolderToArchiveWindow(AppSettings settings)
        {
            InitializeComponent();
            _settings = settings;

            // Default output folder: library folder or Documents\Comics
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

            // Wire after init so handlers don't run during XAML load
            txtTitle.TextChanged += UpdateFileName;
            txtPublisher.TextChanged += UpdateFileName;
            numIssueNumber.TextChanged += UpdateFileName;
            numYear.TextChanged += UpdateFileName;
            rbCBZ.Checked += UpdateFileName;
            rbCBR.Checked += UpdateFileName;
        }

        private int IssueNumberValue => ParseClamped(numIssueNumber.Text, 0, 0, 10000);
        private int YearValue => ParseClamped(numYear.Text, 2024, 1900, 2100);

        private static int ParseClamped(string text, int fallback, int min, int max) =>
            Math.Clamp(int.TryParse(text.Trim(), out var v) ? v : fallback, min, max);

        private void Numeric_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !e.Text.All(char.IsDigit);
        }

        private void Numeric_LostFocus(object sender, RoutedEventArgs e)
        {
            // Normalise to the clamped value, like NumericUpDown did
            if (sender == numIssueNumber)
                numIssueNumber.Text = IssueNumberValue.ToString();
            else if (sender == numYear)
                numYear.Text = YearValue.ToString();
        }

        private void BtnBrowseSource_Click(object sender, RoutedEventArgs e)
        {
            var folder = Dialogs.PickFolder(this, "Select folder containing comic images", txtSourceFolder.Text);
            if (folder != null)
            {
                txtSourceFolder.Text = folder;
                LoadImagePreview(folder);
                SuggestMetadataFromFolder(folder);
            }
        }

        private void LoadImagePreview(string folderPath)
        {
            lstImageFiles.Items.Clear();

            try
            {
                var imageFiles = Directory.GetFiles(folderPath, "*.*", SearchOption.TopDirectoryOnly)
                    .Where(file => ImageExtensions.Contains(Path.GetExtension(file).ToLower()))
                    .OrderBy(file => file, new NaturalStringComparer())
                    .ToList();

                if (imageFiles.Count == 0)
                {
                    lstImageFiles.Items.Add("No image files found in this folder.");
                    return;
                }

                lstImageFiles.Items.Add($"Found {imageFiles.Count} image file(s):");
                foreach (var file in imageFiles)
                    lstImageFiles.Items.Add($"  • {Path.GetFileName(file)}");
            }
            catch (Exception ex)
            {
                Dialogs.Error(this, $"Error loading folder contents: {ex.Message}", "Error");
            }
        }

        private void SuggestMetadataFromFolder(string folderPath)
        {
            // Parse "Title #12" style folder names
            var folderName = Path.GetFileName(folderPath);

            var match = Regex.Match(folderName, @"(.+?)\s*[#]?\s*(\d+)");
            if (match.Success)
            {
                txtTitle.Text = match.Groups[1].Value.Trim();
                if (int.TryParse(match.Groups[2].Value, out int issueNum))
                    numIssueNumber.Text = Math.Clamp(issueNum, 0, 10000).ToString();
            }
            else
            {
                txtTitle.Text = folderName;
            }

            UpdateFileName(null, new RoutedEventArgs());
        }

        private void BtnBrowseOutput_Click(object sender, RoutedEventArgs e)
        {
            var folder = Dialogs.PickFolder(this, "Select output folder for the archive", txtOutputFolder.Text);
            if (folder != null)
                txtOutputFolder.Text = folder;
        }

        private void UpdateFileName(object? sender, RoutedEventArgs e)
        {
            var title = txtTitle.Text.Trim();
            if (!string.IsNullOrWhiteSpace(title))
            {
                txtFileName.Text = ArchiveCreator.GenerateArchiveFileName(
                    title, IssueNumberValue, YearValue, txtPublisher.Text.Trim());
            }
        }

        private async void BtnCreate_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSourceFolder.Text))
            {
                Dialogs.Warn(this, "Please select a source folder.", "Validation Error");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                Dialogs.Warn(this, "Please enter a title for the comic.", "Validation Error");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtOutputFolder.Text))
            {
                Dialogs.Warn(this, "Please select an output folder.", "Validation Error");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFileName.Text))
            {
                Dialogs.Warn(this, "Please enter a file name.", "Validation Error");
                return;
            }

            try
            {
                Directory.CreateDirectory(txtOutputFolder.Text);
            }
            catch (Exception ex)
            {
                Dialogs.Error(this, $"Could not create output folder: {ex.Message}", "Error");
                return;
            }

            var format = rbCBZ.IsChecked == true ? ArchiveCreator.ArchiveFormat.CBZ : ArchiveCreator.ArchiveFormat.CBR;
            var extension = format == ArchiveCreator.ArchiveFormat.CBZ ? ".cbz" : ".cbr";
            var outputPath = Path.Combine(txtOutputFolder.Text, txtFileName.Text + extension);

            if (File.Exists(outputPath) &&
                !Dialogs.Confirm(this, $"File '{Path.GetFileName(outputPath)}' already exists. Overwrite?", "File Exists"))
            {
                return;
            }

            // Capture UI values before leaving the UI thread
            var sourceFolder = txtSourceFolder.Text;
            var title = txtTitle.Text.Trim();
            var publisher = txtPublisher.Text.Trim();
            var issueNumber = IssueNumberValue;
            var year = YearValue;
            var addToCollection = chkAddToCollection.IsChecked == true;

            var succeeded = false;
            try
            {
                SetBusy(true);

                var progress = new Progress<string>(msg => lblProgress.Text = msg.Trim());
                CreatedArchivePath = await Task.Run(() =>
                    new ArchiveCreator().CreateArchiveFromFolderAsync(sourceFolder, outputPath, format, progress));

                if (addToCollection)
                {
                    lblProgress.Text = "Adding to collection...";
                    CreatedComicBook = new ComicBook
                    {
                        Title = title,
                        IssueNumber = issueNumber,
                        Publisher = publisher,
                        Year = year,
                        FilePath = CreatedArchivePath,
                        Notes = $"Created from folder: {sourceFolder}"
                    };

                    await ExtractCoverImageAsync(CreatedArchivePath);

                    // File hash for duplicate detection (non-fatal)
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
                    }
                }

                SetBusy(false);
                Dialogs.Info(this, $"Archive created successfully!\n\nLocation: {CreatedArchivePath}", "Success");
                succeeded = true;
            }
            catch (Exception ex)
            {
                DebugLogger.LogException("Creating archive from folder", ex);
                SetBusy(false);
                Dialogs.Error(this, $"Error creating archive: {ex.Message}", "Error");
            }
            finally
            {
                SetBusy(false);
            }

            if (succeeded)
                DialogResult = true; // closes the window
        }

        private async Task ExtractCoverImageAsync(string archivePath)
        {
            try
            {
                var importer = new CbrImporter(_settings);
                var comic = await Task.Run(() => importer.ExtractComicInfoAsync(archivePath));

                if (comic != null && CreatedComicBook != null)
                    CreatedComicBook.CoverImagePath = comic.CoverImagePath;
            }
            catch (Exception ex)
            {
                DebugLogger.LogException("Extracting cover from created archive", ex);
            }
        }

        private void SetBusy(bool busy)
        {
            _isBusy = busy;
            btnCreate.IsEnabled = !busy;
            btnCancel.IsEnabled = !busy;
            btnBrowseSource.IsEnabled = !busy;
            btnBrowseOutput.IsEnabled = !busy;
            progressPanel.Visibility = busy ? Visibility.Visible : Visibility.Collapsed;
            if (busy)
                lblProgress.Text = "Starting archive creation...";
            Cursor = busy ? Cursors.Wait : null;
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            // Don't close mid-write
            if (_isBusy)
                e.Cancel = true;
            base.OnClosing(e);
        }
    }
}
