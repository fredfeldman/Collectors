using System.Diagnostics;

namespace ComicBookCollector
{
    public partial class PreferencesForm : Form
    {
        private AppSettings _settings;
        private GlobalAppSettings _globalSettings;
        private string _libraryId;

        public PreferencesForm(AppSettings settings, string libraryId)
        {
            InitializeComponent();
            _settings = settings;
            _globalSettings = GlobalAppSettings.Load();
            _libraryId = libraryId;
            LoadSettings();
        }

        private void LoadSettings()
        {
            txtLibraryFolder.Text = _settings.LibraryFolder;
            chkLockFolder.Checked = _settings.IsLibraryFolderLocked;
            txtApiKey.Text = _globalSettings.ComicVineApiKey;
            UpdateLockState();
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using var dialog = new FolderBrowserDialog
            {
                Description = "Select Comic Library Folder",
                UseDescriptionForTitle = true,
                SelectedPath = _settings.LibraryFolder
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                txtLibraryFolder.Text = dialog.SelectedPath;
            }
        }

        private void chkLockFolder_CheckedChanged(object sender, EventArgs e)
        {
            UpdateLockState();
        }

        private void UpdateLockState()
        {
            btnBrowse.Enabled = !chkLockFolder.Checked;
            txtLibraryFolder.ReadOnly = chkLockFolder.Checked;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtLibraryFolder.Text))
            {
                if (!Directory.Exists(txtLibraryFolder.Text))
                {
                    var result = MessageBox.Show(
                        "The specified folder does not exist. Create it?",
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
                            MessageBox.Show($"Failed to create folder: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                    else if (result == DialogResult.Cancel || result == DialogResult.No)
                    {
                        return;
                    }
                }
            }

            // Save library-specific settings
            _settings.LibraryFolder = txtLibraryFolder.Text;
            _settings.IsLibraryFolderLocked = chkLockFolder.Checked;
            _settings.Save();

            // Save global settings (ComicVine API key is shared across all libraries)
            _globalSettings.ComicVineApiKey = txtApiKey.Text.Trim();
            _globalSettings.Save();

            DialogResult = DialogResult.OK;
            Close();
        }

        private void linkLabelGetApiKey_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "https://comicvine.gamespot.com/api/",
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not open browser: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
