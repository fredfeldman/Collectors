namespace MagazineCollector
{
    public partial class MagazineForm : Form
    {
        public Magazine? Magazine { get; private set; }
        private bool _isEditMode;
        private AppSettings _settings;

        public MagazineForm(Magazine? magazine = null)
        {
            InitializeComponent();
            _isEditMode = magazine != null;
            _settings = AppSettings.Load();

            if (_isEditMode && magazine != null)
            {
                Magazine = magazine;
                LoadMagazineData();
                Text = "Edit Magazine";
            }
            else
            {
                Magazine = new Magazine();
                Text = "Add New Magazine";
            }
        }

        private void LoadMagazineData()
        {
            if (Magazine == null) return;

            txtTitle.Text = Magazine.Title;
            numIssueNumber.Value = Magazine.IssueNumber;
            txtPublisher.Text = Magazine.Publisher;
            numYear.Value = Magazine.Year > 0 ? Magazine.Year : DateTime.Now.Year;
            numMonth.Value = Magazine.Month;
            cmbCondition.Text = Magazine.Condition;
            txtCoverPath.Text = Magazine.CoverImagePath;
            txtFilePath.Text = Magazine.FilePath;
            numPrice.Value = Magazine.PurchasePrice;
            txtNotes.Text = Magazine.Notes;
            txtCategory.Text = Magazine.Category;
            txtEditor.Text = Magazine.Editor;
            numPageCount.Value = Magazine.PageCount;
            txtKeywords.Text = Magazine.Keywords;
            numCoverPage.Value = Magazine.CoverPageIndex > 0 ? Magazine.CoverPageIndex : 1;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Please enter a title.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTitle.Focus();
                return;
            }

            if (Magazine == null) return;

            Magazine.Title = txtTitle.Text.Trim();
            Magazine.IssueNumber = (int)numIssueNumber.Value;
            Magazine.Publisher = txtPublisher.Text.Trim();
            Magazine.Year = (int)numYear.Value;
            Magazine.Month = (int)numMonth.Value;
            Magazine.Condition = cmbCondition.Text;
            Magazine.CoverImagePath = txtCoverPath.Text.Trim();
            Magazine.FilePath = txtFilePath.Text.Trim();
            Magazine.PurchasePrice = numPrice.Value;
            Magazine.Notes = txtNotes.Text.Trim();
            Magazine.Category = txtCategory.Text.Trim();
            Magazine.Editor = txtEditor.Text.Trim();
            Magazine.PageCount = (int)numPageCount.Value;
            Magazine.Keywords = txtKeywords.Text.Trim();
            Magazine.CoverPageIndex = (int)numCoverPage.Value;

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnBrowseCover_Click(object sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif|All Files|*.*",
                Title = "Select Cover Image"
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                txtCoverPath.Text = dialog.FileName;
            }
        }

        private void btnBrowseFile_Click(object sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Filter = "PDF Files|*.pdf|All Files|*.*",
                Title = "Select Magazine PDF"
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                txtFilePath.Text = dialog.FileName;
            }
        }
    }
}
