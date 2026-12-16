using Microsoft.Win32;
using System.Windows;

namespace MagazineCollector
{
    public partial class PreferencesWindow : Window
    {
        private readonly AppSettings _settings;

        public PreferencesWindow(AppSettings settings)
        {
            InitializeComponent();
            _settings = settings;

            txtLibraryFolder.Text = _settings.LibraryFolder;
            chkLockLibraryFolder.IsChecked = _settings.IsLibraryFolderLocked;
            txtThumbnailCache.Text = _settings.ThumbnailCachePath;
            chkVerboseLogging.IsChecked = _settings.VerboseDebugLogging;
        }

        private void BrowseLibrary_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFolderDialog
            {
                Title = "Select Magazine Library Folder",
                InitialDirectory = _settings.LibraryFolder
            };

            if (dialog.ShowDialog(this) == true)
                txtLibraryFolder.Text = dialog.FolderName;
        }

        private void BrowseThumbnailCache_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFolderDialog
            {
                Title = "Select Thumbnail Cache Folder",
                InitialDirectory = _settings.ThumbnailCachePath
            };

            if (dialog.ShowDialog(this) == true)
                txtThumbnailCache.Text = dialog.FolderName;
        }

        private void ClearCache_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(this,
                "Are you sure you want to clear the thumbnail cache?",
                "Confirm Clear Cache",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
                return;

            try
            {
                if (Directory.Exists(_settings.ThumbnailCachePath))
                {
                    Directory.Delete(_settings.ThumbnailCachePath, true);
                    Directory.CreateDirectory(_settings.ThumbnailCachePath);
                    MessageBox.Show(this, "Thumbnail cache cleared successfully.", "Success",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Error clearing cache: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            _settings.LibraryFolder = txtLibraryFolder.Text.Trim();
            _settings.IsLibraryFolderLocked = chkLockLibraryFolder.IsChecked == true;
            _settings.ThumbnailCachePath = txtThumbnailCache.Text.Trim();
            _settings.VerboseDebugLogging = chkVerboseLogging.IsChecked == true;
            _settings.Save();

            DialogResult = true;
        }
    }
}
