namespace DocumentManager
{
    public partial class PreferencesForm : Form
    {
        private AppSettings _settings;

        public PreferencesForm(AppSettings settings)
        {
            InitializeComponent();
            _settings = settings;
            LoadSettings();
        }

        private void LoadSettings()
        {
            txtLibraryFolder.Text = _settings.LibraryFolder;
            chkLockLibraryFolder.Checked = _settings.IsLibraryFolderLocked;
            txtThumbnailCache.Text = _settings.ThumbnailCachePath;
            chkVerboseLogging.Checked = _settings.VerboseDebugLogging;
        }

        private void btnBrowseLibrary_Click(object sender, EventArgs e)
        {
            using var dialog = new FolderBrowserDialog
            {
                Description = "Select Document Library Folder",
                SelectedPath = _settings.LibraryFolder
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                txtLibraryFolder.Text = dialog.SelectedPath;
            }
        }

        private void btnBrowseThumbnailCache_Click(object sender, EventArgs e)
        {
            using var dialog = new FolderBrowserDialog
            {
                Description = "Select Thumbnail Cache Folder",
                SelectedPath = _settings.ThumbnailCachePath
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                txtThumbnailCache.Text = dialog.SelectedPath;
            }
        }

        private void btnClearCache_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Are you sure you want to clear the thumbnail cache?\n\n" +
                "This will delete all cached thumbnail images.\n" +
                "Thumbnails will be regenerated when needed.",
                "Confirm Clear Cache",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    if (Directory.Exists(_settings.ThumbnailCachePath))
                    {
                        var files = Directory.GetFiles(_settings.ThumbnailCachePath);
                        int count = files.Length;

                        foreach (var file in files)
                        {
                            try
                            {
                                File.Delete(file);
                            }
                            catch
                            {
                                // Continue deleting other files even if one fails
                            }
                        }

                        MessageBox.Show($"Thumbnail cache cleared successfully.\n{count} file(s) deleted.", 
                            "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Thumbnail cache folder does not exist.", 
                            "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error clearing cache: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnClearLog_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Are you sure you want to clear the debug log?",
                "Confirm Clear Log",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    DebugLogger.ClearLog();
                    MessageBox.Show("Debug log cleared successfully.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error clearing log: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Validate library folder
            if (!string.IsNullOrWhiteSpace(txtLibraryFolder.Text) && 
                !Directory.Exists(txtLibraryFolder.Text))
            {
                var result = MessageBox.Show(
                    "The specified library folder does not exist.\n\n" +
                    "Do you want to create it?",
                    "Folder Not Found",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        Directory.CreateDirectory(txtLibraryFolder.Text);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error creating folder: {ex.Message}", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                else if (result == DialogResult.Cancel)
                {
                    return;
                }
            }

            // Save settings
            _settings.LibraryFolder = txtLibraryFolder.Text.Trim();
            _settings.IsLibraryFolderLocked = chkLockLibraryFolder.Checked;
            _settings.ThumbnailCachePath = txtThumbnailCache.Text.Trim();
            _settings.VerboseDebugLogging = chkVerboseLogging.Checked;

            // Ensure thumbnail cache folder exists
            if (!string.IsNullOrWhiteSpace(_settings.ThumbnailCachePath))
            {
                try
                {
                    Directory.CreateDirectory(_settings.ThumbnailCachePath);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Warning: Could not create thumbnail cache folder: {ex.Message}", 
                        "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }

            _settings.Save();
            DebugLogger.SetVerboseLogging(_settings.VerboseDebugLogging);

            MessageBox.Show("Settings saved successfully.", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
