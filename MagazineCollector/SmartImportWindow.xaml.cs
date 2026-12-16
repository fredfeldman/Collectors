using Microsoft.Win32;
using System.ComponentModel;
using System.Windows;
using System.Windows.Media;
using static MagazineCollector.SmartImportService;

namespace MagazineCollector
{
    public partial class SmartImportWindow : Window
    {
        private readonly SmartImportService _importService = new();
        private readonly string _libraryFolder;
        private readonly ImportOptions _importOptions;
        private ImportResult? _previewResult;
        private bool _importing;

        public SmartImportWindow(string libraryFolder)
        {
            InitializeComponent();
            _libraryFolder = libraryFolder;
            _importOptions = new ImportOptions
            {
                DestinationFolder = libraryFolder,
                PreserveSourceStructure = true,
                AutoRenameConflicts = true,
                OverwriteExisting = false,
                DeleteSourceFiles = false,
                ExtractCovers = true
            };

            txtDestination.Text = _libraryFolder;
            chkPreserveStructure.IsChecked = _importOptions.PreserveSourceStructure;
            chkAutoRename.IsChecked = _importOptions.AutoRenameConflicts;
            chkOverwrite.IsChecked = _importOptions.OverwriteExisting;
            chkOverwrite.IsEnabled = !_importOptions.AutoRenameConflicts;
            chkDeleteSource.IsChecked = _importOptions.DeleteSourceFiles;
            chkExtractCovers.IsChecked = _importOptions.ExtractCovers;

            UpdateOperationLabel();
            UpdatePreviewButton();
        }

        private void BrowseSource_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFolderDialog { Title = "Select folder containing files to import" };

            if (dialog.ShowDialog(this) == true)
            {
                txtSource.Text = dialog.FolderName;
                _importOptions.SourceFolder = dialog.FolderName;
                InvalidatePreview();
                UpdatePreviewButton();
            }
        }

        private void Option_Click(object sender, RoutedEventArgs e)
        {
            _importOptions.PreserveSourceStructure = chkPreserveStructure.IsChecked == true;
            _importOptions.OverwriteExisting = chkOverwrite.IsChecked == true;
            _importOptions.ExtractCovers = chkExtractCovers.IsChecked == true;
            InvalidatePreview();
        }

        private void AutoRename_Click(object sender, RoutedEventArgs e)
        {
            bool autoRename = chkAutoRename.IsChecked == true;
            chkOverwrite.IsEnabled = !autoRename;
            if (autoRename)
                chkOverwrite.IsChecked = false;

            _importOptions.AutoRenameConflicts = autoRename;
            Option_Click(sender, e);
        }

        private void DeleteSource_Click(object sender, RoutedEventArgs e)
        {
            if (chkDeleteSource.IsChecked == true)
            {
                var result = MessageBox.Show(this,
                    "WARNING: This will DELETE the original files from the source folder after importing!\n\n" +
                    "Are you sure you want to move files instead of copying them?",
                    "Confirm Move Operation",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result != MessageBoxResult.Yes)
                    chkDeleteSource.IsChecked = false;
            }

            _importOptions.DeleteSourceFiles = chkDeleteSource.IsChecked == true;
            UpdateOperationLabel();
        }

        private void UpdateOperationLabel()
        {
            bool move = _importOptions.DeleteSourceFiles;
            lblOperation.Text = move ? "Operation: MOVE files" : "Operation: COPY files";
            lblOperation.Foreground = (TryFindResource(move ? "SystemFillColorCriticalBrush" : "SystemFillColorSuccessBrush") as Brush)
                                      ?? (move ? Brushes.Red : Brushes.Green);
        }

        private void InvalidatePreview()
        {
            _previewResult = null;
            btnImport.IsEnabled = false;
        }

        private void UpdatePreviewButton()
        {
            btnPreview.IsEnabled = !string.IsNullOrEmpty(txtSource.Text) &&
                                   !string.IsNullOrEmpty(txtDestination.Text);
        }

        private async void Preview_Click(object sender, RoutedEventArgs e)
        {
            var errors = _importService.ValidateImportOptions(_importOptions);
            if (errors.Any())
            {
                MessageBox.Show(this,
                    "Cannot preview import:\n\n" + string.Join("\n", errors),
                    "Validation Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                return;
            }

            btnPreview.IsEnabled = false;
            btnImport.IsEnabled = false;
            lstPreview.Items.Clear();
            lstPreview.Items.Add("Analyzing files...");

            try
            {
                var preview = await Task.Run(() => _importService.PreviewImport(_importOptions));
                _previewResult = preview;

                var lines = new List<string>();

                if (preview.Errors.Any())
                {
                    lines.Add("=== ERRORS ===");
                    lines.AddRange(preview.Errors.Select(error => $"ERROR: {error}"));
                    lines.Add("");
                }

                lines.Add("=== IMPORT PREVIEW ===");
                lines.Add($"Files found: {preview.FilesProcessed}");
                lines.Add($"Files to import: {preview.FilesImported}");
                lines.Add($"Files to skip: {preview.FilesSkipped}");
                lines.Add($"Files to rename: {preview.FilesRenamed}");
                lines.Add("");

                if (preview.WarningMessages.Any())
                {
                    lines.Add("=== WARNINGS ===");
                    lines.AddRange(preview.WarningMessages.Take(50));
                    if (preview.WarningMessages.Count > 50)
                        lines.Add($"... and {preview.WarningMessages.Count - 50} more warnings");
                    lines.Add("");
                }

                if (preview.FileMapping.Any())
                {
                    lines.Add("=== FILE MAPPING (First 20) ===");
                    foreach (var mapping in preview.FileMapping.Take(20))
                    {
                        var sourceName = Path.GetFileName(mapping.Key);
                        var destRelative = Path.GetRelativePath(_libraryFolder, mapping.Value);
                        lines.Add($"{sourceName} -> {destRelative}");
                    }
                    if (preview.FileMapping.Count > 20)
                        lines.Add($"... and {preview.FileMapping.Count - 20} more files");
                }

                lstPreview.Items.Clear();
                foreach (var line in lines)
                    lstPreview.Items.Add(line);

                btnImport.IsEnabled = preview.FilesImported > 0 && !preview.Errors.Any();
            }
            catch (Exception ex)
            {
                lstPreview.Items.Clear();
                MessageBox.Show(this, $"Error during preview:\n{ex.Message}", "Preview Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                btnPreview.IsEnabled = true;
            }
        }

        private async void Import_Click(object sender, RoutedEventArgs e)
        {
            if (_previewResult == null || _previewResult.FilesImported == 0)
            {
                MessageBox.Show(this, "Please preview the import first.", "No Preview",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var operationType = _importOptions.DeleteSourceFiles ? "MOVE" : "COPY";
            var confirmMessage = $"Ready to {operationType} {_previewResult.FilesImported} file(s) to the library.\n\n";

            if (_previewResult.FilesRenamed > 0)
                confirmMessage += $"{_previewResult.FilesRenamed} file(s) will be renamed to avoid conflicts.\n";

            if (_importOptions.DeleteSourceFiles)
                confirmMessage += "\nWARNING: Original files will be DELETED from the source!\n";

            confirmMessage += "\nDo you want to proceed?";

            var result = MessageBox.Show(this, confirmMessage, "Confirm Import",
                MessageBoxButton.YesNo,
                _importOptions.DeleteSourceFiles ? MessageBoxImage.Warning : MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
                return;

            SetImporting(true);
            progressBar.Maximum = Math.Max(1, _previewResult.FilesImported);
            progressBar.Value = 0;

            try
            {
                var progress = new Progress<(int current, int total, string message)>(p =>
                {
                    progressBar.Maximum = Math.Max(1, p.total);
                    progressBar.Value = Math.Min(p.current, progressBar.Maximum);
                    lblProgress.Text = $"{p.message} ({p.current}/{p.total})";
                });

                var importResult = await Task.Run(() => _importService.ExecuteImport(_importOptions, progress));

                var successMessage = "Import Complete!\n\n" +
                    $"Files imported: {importResult.FilesImported}\n" +
                    $"Files skipped: {importResult.FilesSkipped}\n" +
                    $"Files renamed: {importResult.FilesRenamed}\n";

                if (importResult.Errors.Any())
                {
                    successMessage += $"\nErrors: {importResult.Errors.Count}\n";
                    successMessage += string.Join("\n", importResult.Errors.Take(5));
                    if (importResult.Errors.Count > 5)
                        successMessage += $"\n... and {importResult.Errors.Count - 5} more errors";
                }

                MessageBox.Show(this, successMessage, "Import Complete",
                    MessageBoxButton.OK,
                    importResult.Errors.Any() ? MessageBoxImage.Warning : MessageBoxImage.Information);

                _importing = false;
                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Import failed:\n{ex.Message}", "Import Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                SetImporting(false);
            }
        }

        private void SetImporting(bool importing)
        {
            _importing = importing;
            progressPanel.Visibility = importing ? Visibility.Visible : Visibility.Collapsed;
            btnPreview.IsEnabled = !importing;
            btnImport.IsEnabled = !importing && _previewResult != null;
            btnBrowseSource.IsEnabled = !importing;
            btnCancel.IsEnabled = !importing;
            grpOptions.IsEnabled = !importing;
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            // Don't let the window close mid-import; files would be left half-moved.
            if (_importing)
                e.Cancel = true;
            base.OnClosing(e);
        }
    }
}
