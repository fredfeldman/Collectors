using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using static DocumentManager.SmartImportService;

namespace DocumentManager
{
    public partial class SmartImportForm : Form
    {
        private readonly SmartImportService _importService;
        private readonly string _libraryFolder;
        private ImportOptions _importOptions;
        private ImportResult? _previewResult;

        public SmartImportForm(string libraryFolder)
        {
            InitializeComponent();
            _importService = new SmartImportService();
            _libraryFolder = libraryFolder;
            _importOptions = new ImportOptions
            {
                DestinationFolder = libraryFolder,
                PreserveSourceStructure = true,
                AutoRenameConflicts = true,
                OverwriteExisting = false,
                DeleteSourceFiles = false,
                ExtractThumbnails = true
            };

            InitializeUI();
        }

        private void InitializeUI()
        {
            txtDestination.Text = _libraryFolder;
            txtDestination.ReadOnly = true;

            chkPreserveStructure.Checked = _importOptions.PreserveSourceStructure;
            chkAutoRename.Checked = _importOptions.AutoRenameConflicts;
            chkDeleteSource.Checked = _importOptions.DeleteSourceFiles;
            chkExtractThumbnails.Checked = _importOptions.ExtractThumbnails;

            UpdatePreviewButton();
        }

        private void btnBrowseSource_Click(object sender, EventArgs e)
        {
            using var dialog = new FolderBrowserDialog
            {
                Description = "Select folder containing files to import",
                ShowNewFolderButton = false
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                txtSource.Text = dialog.SelectedPath;
                _importOptions.SourceFolder = dialog.SelectedPath;
                _previewResult = null;
                lstPreview.Items.Clear();
                UpdatePreviewButton();
            }
        }

        private void chkPreserveStructure_CheckedChanged(object sender, EventArgs e)
        {
            _importOptions.PreserveSourceStructure = chkPreserveStructure.Checked;
            _previewResult = null;
        }

        private void chkAutoRename_CheckedChanged(object sender, EventArgs e)
        {
            _importOptions.AutoRenameConflicts = chkAutoRename.Checked;
            chkOverwrite.Enabled = !chkAutoRename.Checked;
            if (chkAutoRename.Checked)
            {
                chkOverwrite.Checked = false;
            }
            _previewResult = null;
        }

        private void chkOverwrite_CheckedChanged(object sender, EventArgs e)
        {
            _importOptions.OverwriteExisting = chkOverwrite.Checked;
            _previewResult = null;
        }

        private void chkDeleteSource_CheckedChanged(object sender, EventArgs e)
        {
            _importOptions.DeleteSourceFiles = chkDeleteSource.Checked;

            if (chkDeleteSource.Checked)
            {
                var result = MessageBox.Show(
                    "WARNING: This will DELETE the original files from the source folder after importing!\n\n" +
                    "Are you sure you want to move files instead of copying them?",
                    "Confirm Move Operation",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.No)
                {
                    chkDeleteSource.Checked = false;
                    _importOptions.DeleteSourceFiles = false;
                }
            }

            lblOperation.Text = _importOptions.DeleteSourceFiles ? "Operation: MOVE files" : "Operation: COPY files";
            lblOperation.ForeColor = _importOptions.DeleteSourceFiles ? System.Drawing.Color.Red : System.Drawing.Color.Green;
        }

        private void chkExtractThumbnails_CheckedChanged(object sender, EventArgs e)
        {
            _importOptions.ExtractThumbnails = chkExtractThumbnails.Checked;
        }

        private async void btnPreview_Click(object sender, EventArgs e)
        {
            // Validate options
            var errors = _importService.ValidateImportOptions(_importOptions);
            if (errors.Any())
            {
                MessageBox.Show(
                    "Cannot preview import:\n\n" + string.Join("\n", errors),
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            btnPreview.Enabled = false;
            btnImport.Enabled = false;
            lstPreview.Items.Clear();
            lstPreview.Items.Add("Analyzing files...");

            try
            {
                _previewResult = await Task.Run(() => _importService.PreviewImport(_importOptions));

                lstPreview.Items.Clear();

                if (_previewResult.Errors.Any())
                {
                    lstPreview.Items.Add("=== ERRORS ===");
                    foreach (var error in _previewResult.Errors)
                    {
                        lstPreview.Items.Add($"ERROR: {error}");
                    }
                    lstPreview.Items.Add("");
                }

                lstPreview.Items.Add($"=== IMPORT PREVIEW ===");
                lstPreview.Items.Add($"Files found: {_previewResult.FilesProcessed}");
                lstPreview.Items.Add($"Files to import: {_previewResult.FilesImported}");
                lstPreview.Items.Add($"Files to skip: {_previewResult.FilesSkipped}");
                lstPreview.Items.Add($"Files to rename: {_previewResult.FilesRenamed}");
                lstPreview.Items.Add("");

                if (_previewResult.WarningMessages.Any())
                {
                    lstPreview.Items.Add("=== WARNINGS ===");
                    foreach (var warning in _previewResult.WarningMessages.Take(50))
                    {
                        lstPreview.Items.Add(warning);
                    }
                    if (_previewResult.WarningMessages.Count > 50)
                    {
                        lstPreview.Items.Add($"... and {_previewResult.WarningMessages.Count - 50} more warnings");
                    }
                    lstPreview.Items.Add("");
                }

                if (_previewResult.FileMapping.Any())
                {
                    lstPreview.Items.Add("=== FILE MAPPING (First 20) ===");
                    foreach (var mapping in _previewResult.FileMapping.Take(20))
                    {
                        var sourceName = Path.GetFileName(mapping.Key);
                        var destRelative = Path.GetRelativePath(_libraryFolder, mapping.Value);
                        lstPreview.Items.Add($"{sourceName} -> {destRelative}");
                    }
                    if (_previewResult.FileMapping.Count > 20)
                    {
                        lstPreview.Items.Add($"... and {_previewResult.FileMapping.Count - 20} more files");
                    }
                }

                btnImport.Enabled = _previewResult.FilesImported > 0 && !_previewResult.Errors.Any();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error during preview:\n{ex.Message}",
                    "Preview Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnPreview.Enabled = true;
            }
        }

        private async void btnImport_Click(object sender, EventArgs e)
        {
            if (_previewResult == null || _previewResult.FilesImported == 0)
            {
                MessageBox.Show("Please preview the import first.", "No Preview",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var operationType = _importOptions.DeleteSourceFiles ? "MOVE" : "COPY";
            var confirmMessage = $"Ready to {operationType} {_previewResult.FilesImported} file(s) to the library.\n\n";

            if (_previewResult.FilesRenamed > 0)
            {
                confirmMessage += $"{_previewResult.FilesRenamed} file(s) will be renamed to avoid conflicts.\n";
            }

            if (_importOptions.DeleteSourceFiles)
            {
                confirmMessage += "\nWARNING: Original files will be DELETED from the source!\n";
            }

            confirmMessage += "\nDo you want to proceed?";

            var result = MessageBox.Show(
                confirmMessage,
                "Confirm Import",
                MessageBoxButtons.YesNo,
                _importOptions.DeleteSourceFiles ? MessageBoxIcon.Warning : MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            // Disable controls during import
            btnPreview.Enabled = false;
            btnImport.Enabled = false;
            btnBrowseSource.Enabled = false;
            grpOptions.Enabled = false;

            progressBar.Visible = true;
            progressBar.Maximum = _previewResult.FilesImported;
            progressBar.Value = 0;

            try
            {
                var progress = new Progress<(int current, int total, string message)>(p =>
                {
                    progressBar.Value = Math.Min(p.current, progressBar.Maximum);
                    lblProgress.Text = $"{p.message} ({p.current}/{p.total})";
                    lblProgress.Visible = true;
                });

                var importResult = await Task.Run(() => _importService.ExecuteImport(_importOptions, progress));

                // Show results
                var successMessage = $"Import Complete!\n\n" +
                    $"Files imported: {importResult.FilesImported}\n" +
                    $"Files skipped: {importResult.FilesSkipped}\n" +
                    $"Files renamed: {importResult.FilesRenamed}\n";

                if (importResult.Errors.Any())
                {
                    successMessage += $"\nErrors: {importResult.Errors.Count}\n";
                    successMessage += string.Join("\n", importResult.Errors.Take(5));
                    if (importResult.Errors.Count > 5)
                    {
                        successMessage += $"\n... and {importResult.Errors.Count - 5} more errors";
                    }
                }

                MessageBox.Show(successMessage, "Import Complete",
                    MessageBoxButtons.OK,
                    importResult.Errors.Any() ? MessageBoxIcon.Warning : MessageBoxIcon.Information);

                // Set dialog result to OK so parent form knows to refresh
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Import failed:\n{ex.Message}",
                    "Import Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                progressBar.Visible = false;
                lblProgress.Visible = false;
                btnPreview.Enabled = true;
                btnBrowseSource.Enabled = true;
                grpOptions.Enabled = true;
            }
        }

        private void UpdatePreviewButton()
        {
            btnPreview.Enabled = !string.IsNullOrEmpty(txtSource.Text) &&
                                !string.IsNullOrEmpty(txtDestination.Text);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
