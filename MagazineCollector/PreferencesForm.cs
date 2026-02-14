namespace MagazineCollector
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
                Description = "Select Magazine Library Folder",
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
                "Are you sure you want to clear the thumbnail cache?",
                "Confirm Clear Cache",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    if (Directory.Exists(_settings.ThumbnailCachePath))
                    {
                        Directory.Delete(_settings.ThumbnailCachePath, true);
                        Directory.CreateDirectory(_settings.ThumbnailCachePath);
                        MessageBox.Show("Thumbnail cache cleared successfully.", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error clearing cache: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            _settings.LibraryFolder = txtLibraryFolder.Text.Trim();
            _settings.IsLibraryFolderLocked = chkLockLibraryFolder.Checked;
            _settings.ThumbnailCachePath = txtThumbnailCache.Text.Trim();
            _settings.VerboseDebugLogging = chkVerboseLogging.Checked;

            _settings.Save();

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
