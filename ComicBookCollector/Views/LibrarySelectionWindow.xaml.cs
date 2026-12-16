using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ComicBookCollector
{
    public partial class LibrarySelectionWindow : Window
    {
        private readonly LibraryManager _libraryManager;
        public LibraryConfig? SelectedLibrary { get; private set; }

        public LibrarySelectionWindow(LibraryManager libraryManager)
        {
            InitializeComponent();
            _libraryManager = libraryManager;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            RefreshLibraryList();

            // Pre-select the current library if one exists
            if (_libraryManager.CurrentLibrary != null)
                LibrariesList.SelectedItem = _libraryManager.CurrentLibrary;
            else if (LibrariesList.Items.Count > 0)
                LibrariesList.SelectedIndex = 0;

            UpdateButtonStates();
        }

        private void RefreshLibraryList()
        {
            LibrariesList.ItemsSource = null;
            LibrariesList.ItemsSource = _libraryManager.Libraries.ToList();
        }

        private void UpdateButtonStates()
        {
            var library = LibrariesList.SelectedItem as LibraryConfig;
            bool hasSelection = library != null;
            OpenButton.IsEnabled = hasSelection;
            RenameButton.IsEnabled = hasSelection;
            DeleteButton.IsEnabled = hasSelection && _libraryManager.Libraries.Count > 1;

            StatsText.Text = library != null
                ? $"Last accessed: {library.LastAccessedDate:g}\n{_libraryManager.GetLibraryStats(library)}"
                : "Select a library to view details";
        }

        private void LibrariesList_SelectionChanged(object sender, SelectionChangedEventArgs e) => UpdateButtonStates();

        private void LibrariesList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (LibrariesList.SelectedItem != null)
                OpenSelectedLibrary();
        }

        private void Open_Click(object sender, RoutedEventArgs e) => OpenSelectedLibrary();

        private void OpenSelectedLibrary()
        {
            if (LibrariesList.SelectedItem is LibraryConfig library)
            {
                SelectedLibrary = library;
                _libraryManager.SetCurrentLibrary(library);
                DialogResult = true;
            }
        }

        private void New_Click(object sender, RoutedEventArgs e)
        {
            var input = new InputDialog("New Library", "Enter a name for the new library:", "My Collection") { Owner = this };
            if (input.ShowDialog() != true)
                return;

            string name = input.InputValue.Trim();
            if (string.IsNullOrEmpty(name))
            {
                Dialogs.Warn(this, "Please enter a valid library name.", "Invalid Name");
                return;
            }

            var newLibrary = _libraryManager.AddLibrary(name);
            RefreshLibraryList();
            LibrariesList.SelectedItem = newLibrary;
        }

        private void Rename_Click(object sender, RoutedEventArgs e)
        {
            if (LibrariesList.SelectedItem is not LibraryConfig library)
                return;

            var input = new InputDialog("Rename Library", "Enter a new name for the library:", library.Name) { Owner = this };
            if (input.ShowDialog() != true)
                return;

            string newName = input.InputValue.Trim();
            if (string.IsNullOrEmpty(newName))
            {
                Dialogs.Warn(this, "Please enter a valid library name.", "Invalid Name");
                return;
            }

            _libraryManager.RenameLibrary(library, newName);
            RefreshLibraryList();
            LibrariesList.SelectedItem = library;
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (LibrariesList.SelectedItem is not LibraryConfig library)
                return;

            var deleteFilesResult = Dialogs.YesNoCancel(this,
                $"Do you also want to delete the database and cache files for '{library.Name}'?\n\n" +
                "Yes - Delete library and all files (PERMANENT)\n" +
                "No - Remove from list but keep files\n" +
                "Cancel - Don't delete anything",
                "Delete Library Files?");

            if (deleteFilesResult == MessageBoxResult.Cancel)
                return;

            if (_libraryManager.RemoveLibrary(library, deleteFiles: deleteFilesResult == MessageBoxResult.Yes))
            {
                RefreshLibraryList();
                if (LibrariesList.Items.Count > 0)
                    LibrariesList.SelectedIndex = 0;
                UpdateButtonStates();
            }
        }
    }
}
