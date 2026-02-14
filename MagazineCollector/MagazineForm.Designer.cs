namespace MagazineCollector
{
    partial class MagazineForm
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtTitle;
        private NumericUpDown numIssueNumber;
        private TextBox txtPublisher;
        private NumericUpDown numYear;
        private NumericUpDown numMonth;
        private ComboBox cmbCondition;
        private TextBox txtCoverPath;
        private Button btnBrowseCover;
        private Button btnExtractCover;
        private TextBox txtFilePath;
        private Button btnBrowseFile;
        private NumericUpDown numPrice;
        private TextBox txtNotes;
        private TextBox txtCategory;
        private TextBox txtEditor;
        private NumericUpDown numPageCount;
        private TextBox txtKeywords;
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
            numIssueNumber = new NumericUpDown();
            txtPublisher = new TextBox();
            numYear = new NumericUpDown();
            numMonth = new NumericUpDown();
            cmbCondition = new ComboBox();
            txtCoverPath = new TextBox();
            btnBrowseCover = new Button();
            txtFilePath = new TextBox();
            btnBrowseFile = new Button();
            numPrice = new NumericUpDown();
            txtNotes = new TextBox();
            txtCategory = new TextBox();
            txtEditor = new TextBox();
            numPageCount = new NumericUpDown();
            txtKeywords = new TextBox();
            numCoverPage = new NumericUpDown();
            btnSave = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)numIssueNumber).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numYear).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numMonth).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPageCount).BeginInit();
            SuspendLayout();

            // Title
            var lblTitle = new Label { Text = "Title:", Location = new Point(20, 20), AutoSize = true };
            txtTitle = new TextBox { Location = new Point(150, 17), Width = 350 };

            // Issue Number
            var lblIssue = new Label { Text = "Issue Number:", Location = new Point(20, 55), AutoSize = true };
            numIssueNumber = new NumericUpDown { Location = new Point(150, 52), Width = 100, Maximum = 99999 };

            // Publisher
            var lblPublisher = new Label { Text = "Publisher:", Location = new Point(20, 90), AutoSize = true };
            txtPublisher = new TextBox { Location = new Point(150, 87), Width = 350 };

            // Year
            var lblYear = new Label { Text = "Year:", Location = new Point(20, 125), AutoSize = true };
            numYear = new NumericUpDown { Location = new Point(150, 122), Width = 100, Minimum = 1800, Maximum = 2100, Value = DateTime.Now.Year };

            // Month
            var lblMonth = new Label { Text = "Month (1-12):", Location = new Point(270, 125), AutoSize = true };
            numMonth = new NumericUpDown { Location = new Point(370, 122), Width = 80, Minimum = 0, Maximum = 12 };

            // Category
            var lblCategory = new Label { Text = "Category:", Location = new Point(20, 160), AutoSize = true };
            txtCategory = new TextBox { Location = new Point(150, 157), Width = 350 };

            // Condition
            var lblCondition = new Label { Text = "Condition:", Location = new Point(20, 195), AutoSize = true };
            cmbCondition = new ComboBox { Location = new Point(150, 192), Width = 200, DropDownStyle = ComboBoxStyle.DropDown };
            cmbCondition.Items.AddRange(new object[] { "Mint", "Near Mint", "Very Fine", "Fine", "Very Good", "Good", "Fair", "Poor" });

            // Editor
            var lblEditor = new Label { Text = "Editor:", Location = new Point(20, 230), AutoSize = true };
            txtEditor = new TextBox { Location = new Point(150, 227), Width = 350 };

            // Page Count
            var lblPages = new Label { Text = "Page Count:", Location = new Point(20, 265), AutoSize = true };
            numPageCount = new NumericUpDown { Location = new Point(150, 262), Width = 100, Maximum = 9999 };

            // Purchase Price
            var lblPrice = new Label { Text = "Purchase Price:", Location = new Point(270, 265), AutoSize = true };
            numPrice = new NumericUpDown { Location = new Point(390, 262), Width = 100, DecimalPlaces = 2, Maximum = 999999 };

            // Cover Image Path
            var lblCover = new Label { Text = "Cover Image:", Location = new Point(20, 300), AutoSize = true };
            txtCoverPath = new TextBox { Location = new Point(150, 297), Width = 280 };
            btnBrowseCover = new Button { Text = "Browse...", Location = new Point(435, 295), Width = 80, Height = 27 };
            btnBrowseCover.Click += btnBrowseCover_Click;

            // File Path
            var lblFile = new Label { Text = "PDF File:", Location = new Point(20, 335), AutoSize = true };
            txtFilePath = new TextBox { Location = new Point(150, 332), Width = 280 };
            btnBrowseFile = new Button { Text = "Browse...", Location = new Point(435, 330), Width = 80, Height = 27 };
            btnBrowseFile.Click += btnBrowseFile_Click;

            // Cover Page Index
            var lblCoverPage = new Label { Text = "Cover Page #:", Location = new Point(20, 370), AutoSize = true };
            numCoverPage = new NumericUpDown { Location = new Point(150, 367), Width = 100, Minimum = 1, Maximum = 9999, Value = 1 };

            // Keywords
            var lblKeywords = new Label { Text = "Keywords:", Location = new Point(20, 405), AutoSize = true };
            txtKeywords = new TextBox { Location = new Point(150, 402), Width = 350 };

            // Notes
            var lblNotes = new Label { Text = "Notes:", Location = new Point(20, 440), AutoSize = true };
            txtNotes = new TextBox { Location = new Point(150, 437), Width = 350, Height = 80, Multiline = true, ScrollBars = ScrollBars.Vertical };

            // Buttons
            btnSave = new Button { Text = "Save", Location = new Point(300, 535), Width = 100, Height = 35 };
            btnSave.Click += btnSave_Click;
            btnCancel = new Button { Text = "Cancel", Location = new Point(410, 535), Width = 100, Height = 35 };
            btnCancel.Click += btnCancel_Click;

            // Add all controls
            Controls.AddRange(new Control[] {
                lblTitle, txtTitle,
                lblIssue, numIssueNumber,
                lblPublisher, txtPublisher,
                lblYear, numYear,
                lblMonth, numMonth,
                lblCategory, txtCategory,
                lblCondition, cmbCondition,
                lblEditor, txtEditor,
                lblPages, numPageCount,
                lblPrice, numPrice,
                lblCover, txtCoverPath, btnBrowseCover, btnExtractCover,
                lblFile, txtFilePath, btnBrowseFile,
                lblCoverPage, numCoverPage,
                lblKeywords, txtKeywords,
                lblNotes, txtNotes,
                btnSave, btnCancel
            });

            // Form properties
            ClientSize = new Size(630, 595);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Magazine Form";

            ((System.ComponentModel.ISupportInitialize)numIssueNumber).EndInit();
            ((System.ComponentModel.ISupportInitialize)numYear).EndInit();
            ((System.ComponentModel.ISupportInitialize)numMonth).EndInit();
            ((System.ComponentModel.ISupportInitialize)numPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)numPageCount).EndInit();
            ((System.ComponentModel.ISupportInitialize)numCoverPage).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
