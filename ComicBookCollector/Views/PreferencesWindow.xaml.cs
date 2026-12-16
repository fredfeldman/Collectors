using System.IO;
using System.Windows;
using System.Windows.Navigation;

namespace ComicBookCollector
{
    /// <summary>
    /// Library preferences (folder, lock) and the global Comic Vine API key.
    /// </summary>
    public partial class PreferencesWindow : Window
    {
        private readonly AppSettings _settings;
        private readonly GlobalAppSettings _globalSettings;
        private readonly string _libraryId;

        public PreferencesWindow(AppSettings settings, string libraryId)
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
            chkLockFolder.IsChecked = _settings.IsLibraryFolderLocked;
            txtApiKey.Password = _globalSettings.ComicVineApiKey;
            UpdateLockState();
        }

        private void BtnBrowse_Click(object sender, RoutedEventArgs e)
        {
            var initial = Directory.Exists(txtLibraryFolder.Text) ? txtLibraryFolder.Text : _settings.LibraryFolder;
            var folder = Dialogs.PickFolder(this, "Select Comic Library Folder", initial);
            if (folder != null)
                txtLibraryFolder.Text = folder;
        }

        private void ChkLockFolder_Changed(object sender, RoutedEventArgs e) => UpdateLockState();

        private void UpdateLockState()
        {
            bool locked = chkLockFolder.IsChecked == true;
            btnBrowse.IsEnabled = !locked;
            txtLibraryFolder.IsReadOnly = locked;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            var folder = txtLibraryFolder.Text;
            if (!string.IsNullOrWhiteSpace(folder) && !Directory.Exists(folder))
            {
                var result = Dialogs.YesNoCancel(this, "The specified folder does not exist. Create it?", "Folder Not Found");
                if (result != MessageBoxResult.Yes)
                    return;

                try
                {
                    Directory.CreateDirectory(folder);
                }
                catch (Exception ex)
                {
                    Dialogs.Error(this, $"Failed to create folder: {ex.Message}", "Error");
                    return;
                }
            }

            // Library-specific settings
            _settings.LibraryFolder = folder;
            _settings.IsLibraryFolderLocked = chkLockFolder.IsChecked == true;
            _settings.Save(_libraryId);

            // Global settings (API key is shared across libraries)
            _globalSettings.ComicVineApiKey = txtApiKey.Password.Trim();
            _globalSettings.Save();

            DialogResult = true;
        }

        private void LinkGetApiKey_RequestNavigate(object sender, RequestNavigateEventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = e.Uri.AbsoluteUri,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                Dialogs.Error(this, $"Could not open browser: {ex.Message}", "Error");
            }
            e.Handled = true;
        }
    }

    /// <summary>
    /// Shared "API key missing -> offer Preferences" flow used by the Comic Vine dialogs.
    /// </summary>
    internal static class ComicVineSetup
    {
        /// <summary>Returns the Comic Vine API key, prompting to configure it if missing; null if still unset.</summary>
        public static string? EnsureApiKey(Window owner, string libraryId)
        {
            var globalSettings = GlobalAppSettings.Load();
            if (!string.IsNullOrWhiteSpace(globalSettings.ComicVineApiKey))
                return globalSettings.ComicVineApiKey;

            if (Dialogs.Confirm(owner,
                    "Comic Vine API key is not configured. Would you like to set it up in Preferences?",
                    "API Key Required", MessageBoxImage.Information))
            {
                var library = LibraryManager.Load().Libraries.FirstOrDefault(l => l.Id == libraryId);
                if (library != null)
                {
                    var settings = AppSettings.Load(library);
                    new PreferencesWindow(settings, libraryId) { Owner = owner }.ShowDialog();
                    globalSettings = GlobalAppSettings.Load();
                }
            }

            return string.IsNullOrWhiteSpace(globalSettings.ComicVineApiKey) ? null : globalSettings.ComicVineApiKey;
        }
    }
}
