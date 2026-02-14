namespace DocumentManager
{
    partial class DocumentForm
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtTitle;
        private TextBox txtAuthor;
        private ComboBox cmbCategory;
        private NumericUpDown numYear;
        private TextBox txtTags;
        private TextBox txtCoverPath;
        private Button btnBrowseCover;
        private Button btnExtractCover;
        private TextBox txtFilePath;
        private Button btnBrowseFile;
        private NumericUpDown numPageCount;
        private TextBox txtNotes;
        private NumericUpDown numCoverPage;
        private Button btnSave;
        private Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            txtTitle = new TextBox();
            txtAuthor = new TextBox();
            cmbCategory = new ComboBox();
            numYear = new NumericUpDown();
            txtTags = new TextBox();
            txtCoverPath = new TextBox();
            btnBrowseCover = new Button();
            btnExtractCover = new Button();
            txtFilePath = new TextBox();
            btnBrowseFile = new Button();
            numPageCount = new NumericUpDown();
            txtNotes = new TextBox();
            numCoverPage = new NumericUpDown();
            btnSave = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)numYear).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPageCount).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numCoverPage).BeginInit();
            SuspendLayout();

            // Title
            var lblTitle = new Label { Text = "Title:", Location = new Point(20, 20), AutoSize = true };
            txtTitle = new TextBox { Location = new Point(150, 17), Width = 350 };

            // Author
            var lblAuthor = new Label { Text = "Author:", Location = new Point(20, 55), AutoSize = true };
            txtAuthor = new TextBox { Location = new Point(150, 52), Width = 350 };

            // Category
            var lblCategory = new Label { Text = "Category:", Location = new Point(20, 90), AutoSize = true };
            cmbCategory = new ComboBox 
            { 
                Location = new Point(150, 87), 
                Width = 350,
                DropDownStyle = ComboBoxStyle.DropDown,
                AutoCompleteMode = AutoCompleteMode.SuggestAppend,
                AutoCompleteSource = AutoCompleteSource.ListItems
            };
            // Populate with default categories
            cmbCategory.Items.AddRange(DefaultCategories.GetAll());

            // Year
            var lblYear = new Label { Text = "Year:", Location = new Point(20, 125), AutoSize = true };
            numYear = new NumericUpDown { Location = new Point(150, 122), Width = 100, Minimum = 1800, Maximum = 2100, Value = DateTime.Now.Year };

            // Tags
            var lblTags = new Label { Text = "Tags:", Location = new Point(270, 125), AutoSize = true };
            txtTags = new TextBox { Location = new Point(320, 122), Width = 180 };

            // Document File Path
            var lblFile = new Label { Text = "File:", Location = new Point(20, 160), AutoSize = true };
            txtFilePath = new TextBox { Location = new Point(150, 157), Width = 280 };
            btnBrowseFile = new Button { Text = "Browse...", Location = new Point(435, 155), Width = 80, Height = 27 };
            btnBrowseFile.Click += btnBrowseFile_Click;

            // Page Count
            var lblPages = new Label { Text = "Page Count:", Location = new Point(20, 195), AutoSize = true };
            numPageCount = new NumericUpDown { Location = new Point(150, 192), Width = 100, Maximum = 9999 };

            // Cover Page Index
            var lblCoverPage = new Label { Text = "Cover Page #:", Location = new Point(270, 195), AutoSize = true };
            numCoverPage = new NumericUpDown { Location = new Point(380, 192), Width = 100, Minimum = 1, Maximum = 9999, Value = 1 };

            // Cover/Thumbnail Image Path
            var lblCover = new Label { Text = "Thumbnail:", Location = new Point(20, 230), AutoSize = true };
            txtCoverPath = new TextBox { Location = new Point(150, 227), Width = 280 };
            btnBrowseCover = new Button { Text = "Browse...", Location = new Point(435, 225), Width = 80, Height = 27 };
            btnBrowseCover.Click += btnBrowseCover_Click;

            // Extract Thumbnail Button
            btnExtractCover = new Button { Text = "Extract Thumbnail", Location = new Point(150, 260), Width = 180, Height = 30 };
            btnExtractCover.Click += btnExtractCover_Click;

            // Notes
            var lblNotes = new Label { Text = "Notes:", Location = new Point(20, 305), AutoSize = true };
            txtNotes = new TextBox { Location = new Point(150, 302), Width = 350, Height = 100, Multiline = true, ScrollBars = ScrollBars.Vertical };

            // Buttons
            btnSave = new Button { Text = "Save", Location = new Point(300, 420), Width = 100, Height = 35 };
            btnSave.Click += btnSave_Click;
            btnCancel = new Button { Text = "Cancel", Location = new Point(410, 420), Width = 100, Height = 35 };
            btnCancel.Click += btnCancel_Click;

            // Add all controls
            Controls.AddRange(new Control[] {
                lblTitle, txtTitle,
                lblAuthor, txtAuthor,
                lblCategory, cmbCategory,
                lblYear, numYear,
                lblTags, txtTags,
                lblFile, txtFilePath, btnBrowseFile,
                lblPages, numPageCount,
                lblCoverPage, numCoverPage,
                lblCover, txtCoverPath, btnBrowseCover,
                btnExtractCover,
                lblNotes, txtNotes,
                btnSave, btnCancel
            });

            // Form properties
            ClientSize = new Size(630, 480);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Document Form";

            ((System.ComponentModel.ISupportInitialize)numYear).EndInit();
            ((System.ComponentModel.ISupportInitialize)numPageCount).EndInit();
            ((System.ComponentModel.ISupportInitialize)numCoverPage).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
