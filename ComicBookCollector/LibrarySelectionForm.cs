namespace ComicBookCollector
{
    public partial class LibrarySelectionForm : Form
    {
        private readonly LibraryManager _libraryManager;
        public LibraryConfig? SelectedLibrary { get; private set; }

        public LibrarySelectionForm(LibraryManager libraryManager)
        {
            InitializeComponent();
            _libraryManager = libraryManager;
        }

        private void LibrarySelectionForm_Load(object sender, EventArgs e)
        {
            RefreshLibraryList();

            // Pre-select the current library if one exists
            if (_libraryManager.CurrentLibrary != null)
            {
                int index = _libraryManager.Libraries.IndexOf(_libraryManager.CurrentLibrary);
                if (index >= 0)
                {
                    librariesListBox.SelectedIndex = index;
                }
            }
            else if (librariesListBox.Items.Count > 0)
            {
                librariesListBox.SelectedIndex = 0;
            }

            UpdateButtonStates();
        }

        private void RefreshLibraryList()
        {
            librariesListBox.Items.Clear();
            foreach (var library in _libraryManager.Libraries)
            {
                librariesListBox.Items.Add(library);
            }
            librariesListBox.DisplayMember = "Name";
        }

        private void UpdateButtonStates()
        {
            bool hasSelection = librariesListBox.SelectedItem != null;
            btnOpen.Enabled = hasSelection;
            btnRename.Enabled = hasSelection;
            btnDelete.Enabled = hasSelection && _libraryManager.Libraries.Count > 1;

            if (hasSelection)
            {
                var library = (LibraryConfig)librariesListBox.SelectedItem;
                lblStats.Text = $"Last accessed: {library.LastAccessedDate:g}\n{_libraryManager.GetLibraryStats(library)}";
            }
            else
            {
                lblStats.Text = "Select a library to view details";
            }
        }

        private void LibrariesListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateButtonStates();
        }

        private void LibrariesListBox_DoubleClick(object sender, EventArgs e)
        {
            if (librariesListBox.SelectedItem != null)
            {
                OpenSelectedLibrary();
            }
        }

        private void BtnOpen_Click(object sender, EventArgs e)
        {
            OpenSelectedLibrary();
        }

        private void OpenSelectedLibrary()
        {
            if (librariesListBox.SelectedItem is LibraryConfig library)
            {
                SelectedLibrary = library;
                _libraryManager.SetCurrentLibrary(library);
                DialogResult = DialogResult.OK;
                Close();
            }
        }

        private void BtnNew_Click(object sender, EventArgs e)
        {
            using var inputDialog = new InputDialog("New Library", "Enter a name for the new library:", "My Collection");
            if (inputDialog.ShowDialog() == DialogResult.OK)
            {
                string name = inputDialog.InputValue.Trim();
                if (string.IsNullOrEmpty(name))
                {
                    MessageBox.Show("Please enter a valid library name.", "Invalid Name", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var newLibrary = _libraryManager.AddLibrary(name);
                RefreshLibraryList();

                // Select the newly created library
                int index = _libraryManager.Libraries.IndexOf(newLibrary);
                if (index >= 0)
                {
                    librariesListBox.SelectedIndex = index;
                }
            }
        }

        private void BtnRename_Click(object sender, EventArgs e)
        {
            if (librariesListBox.SelectedItem is LibraryConfig library)
            {
                using var inputDialog = new InputDialog("Rename Library", "Enter a new name for the library:", library.Name);
                if (inputDialog.ShowDialog() == DialogResult.OK)
                {
                    string newName = inputDialog.InputValue.Trim();
                    if (string.IsNullOrEmpty(newName))
                    {
                        MessageBox.Show("Please enter a valid library name.", "Invalid Name", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    _libraryManager.RenameLibrary(library, newName);
                    RefreshLibraryList();

                    // Maintain selection
                    int index = _libraryManager.Libraries.IndexOf(library);
                    if (index >= 0)
                    {
                        librariesListBox.SelectedIndex = index;
                    }
                }
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (librariesListBox.SelectedItem is LibraryConfig library)
            {
                var deleteFilesResult = MessageBox.Show(
                    $"Do you also want to delete the database and cache files for '{library.Name}'?\n\n" +
                    "Yes - Delete library and all files (PERMANENT)\n" +
                    "No - Remove from list but keep files\n" +
                    "Cancel - Don't delete anything",
                    "Delete Library Files?",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question);

                if (deleteFilesResult == DialogResult.Cancel)
                {
                    return;
                }

                bool deleteFiles = deleteFilesResult == DialogResult.Yes;

                if (_libraryManager.RemoveLibrary(library, deleteFiles))
                {
                    RefreshLibraryList();
                    if (librariesListBox.Items.Count > 0)
                    {
                        librariesListBox.SelectedIndex = 0;
                    }
                    UpdateButtonStates();
                }
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }

    /// <summary>
    /// Simple input dialog for entering text.
    /// </summary>
    public class InputDialog : Form
    {
        private TextBox textBox;
        private Button okButton;
        private Button cancelButton;
        private Label label;

        public string InputValue => textBox.Text;

        public InputDialog(string title, string prompt, string defaultValue = "")
        {
            Text = title;
            Size = new Size(400, 150);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;

            label = new Label
            {
                Text = prompt,
                Location = new Point(12, 15),
                Size = new Size(360, 20)
            };

            textBox = new TextBox
            {
                Location = new Point(12, 40),
                Size = new Size(360, 23),
                Text = defaultValue
            };
            textBox.SelectAll();

            okButton = new Button
            {
                Text = "OK",
                DialogResult = DialogResult.OK,
                Location = new Point(216, 75),
                Size = new Size(75, 30)
            };

            cancelButton = new Button
            {
                Text = "Cancel",
                DialogResult = DialogResult.Cancel,
                Location = new Point(297, 75),
                Size = new Size(75, 30)
            };

            Controls.Add(label);
            Controls.Add(textBox);
            Controls.Add(okButton);
            Controls.Add(cancelButton);

            AcceptButton = okButton;
            CancelButton = cancelButton;
        }
    }
}
