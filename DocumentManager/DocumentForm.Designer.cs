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
            lblTitle = new Label();
            lblAuthor = new Label();
            lblCategory = new Label();
            lblYear = new Label();
            lblTags = new Label();
            lblFile = new Label();
            lblPages = new Label();
            lblCoverPage = new Label();
            lblCover = new Label();
            lblNotes = new Label();
            ((System.ComponentModel.ISupportInitialize)numYear).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPageCount).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numCoverPage).BeginInit();
            SuspendLayout();
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(0, 0);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(100, 31);
            txtTitle.TabIndex = 1;
            // 
            // txtAuthor
            // 
            txtAuthor.Location = new Point(0, 0);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.Size = new Size(100, 31);
            txtAuthor.TabIndex = 3;
            // 
            // cmbCategory
            // 
            cmbCategory.Location = new Point(0, 0);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(121, 33);
            cmbCategory.TabIndex = 5;
            // 
            // numYear
            // 
            numYear.Location = new Point(0, 0);
            numYear.Name = "numYear";
            numYear.Size = new Size(120, 31);
            numYear.TabIndex = 7;
            // 
            // txtTags
            // 
            txtTags.Location = new Point(0, 0);
            txtTags.Name = "txtTags";
            txtTags.Size = new Size(100, 31);
            txtTags.TabIndex = 9;
            // 
            // txtCoverPath
            // 
            txtCoverPath.Location = new Point(0, 0);
            txtCoverPath.Name = "txtCoverPath";
            txtCoverPath.Size = new Size(100, 31);
            txtCoverPath.TabIndex = 18;
            // 
            // btnBrowseCover
            // 
            btnBrowseCover.Location = new Point(0, 0);
            btnBrowseCover.Name = "btnBrowseCover";
            btnBrowseCover.Size = new Size(75, 23);
            btnBrowseCover.TabIndex = 19;
            btnBrowseCover.Click += btnBrowseCover_Click;
            // 
            // btnExtractCover
            // 
            btnExtractCover.Location = new Point(0, 0);
            btnExtractCover.Name = "btnExtractCover";
            btnExtractCover.Size = new Size(75, 23);
            btnExtractCover.TabIndex = 20;
            btnExtractCover.Click += btnExtractCover_Click;
            // 
            // txtFilePath
            // 
            txtFilePath.Location = new Point(0, 0);
            txtFilePath.Name = "txtFilePath";
            txtFilePath.Size = new Size(100, 31);
            txtFilePath.TabIndex = 11;
            // 
            // btnBrowseFile
            // 
            btnBrowseFile.Location = new Point(0, 0);
            btnBrowseFile.Name = "btnBrowseFile";
            btnBrowseFile.Size = new Size(75, 23);
            btnBrowseFile.TabIndex = 12;
            btnBrowseFile.Click += btnBrowseFile_Click;
            // 
            // numPageCount
            // 
            numPageCount.Location = new Point(0, 0);
            numPageCount.Name = "numPageCount";
            numPageCount.Size = new Size(120, 31);
            numPageCount.TabIndex = 14;
            // 
            // txtNotes
            // 
            txtNotes.Location = new Point(0, 0);
            txtNotes.Name = "txtNotes";
            txtNotes.Size = new Size(100, 31);
            txtNotes.TabIndex = 22;
            // 
            // numCoverPage
            // 
            numCoverPage.Location = new Point(0, 0);
            numCoverPage.Name = "numCoverPage";
            numCoverPage.Size = new Size(120, 31);
            numCoverPage.TabIndex = 16;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(0, 0);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 23);
            btnSave.TabIndex = 23;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(0, 0);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 23);
            btnCancel.TabIndex = 24;
            btnCancel.Click += btnCancel_Click;
            // 
            // lblTitle
            // 
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(100, 23);
            lblTitle.TabIndex = 0;
            // 
            // lblAuthor
            // 
            lblAuthor.Location = new Point(0, 0);
            lblAuthor.Name = "lblAuthor";
            lblAuthor.Size = new Size(100, 23);
            lblAuthor.TabIndex = 2;
            // 
            // lblCategory
            // 
            lblCategory.Location = new Point(0, 0);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(100, 23);
            lblCategory.TabIndex = 4;
            // 
            // lblYear
            // 
            lblYear.Location = new Point(0, 0);
            lblYear.Name = "lblYear";
            lblYear.Size = new Size(100, 23);
            lblYear.TabIndex = 6;
            // 
            // lblTags
            // 
            lblTags.Location = new Point(0, 0);
            lblTags.Name = "lblTags";
            lblTags.Size = new Size(100, 23);
            lblTags.TabIndex = 8;
            // 
            // lblFile
            // 
            lblFile.Location = new Point(0, 0);
            lblFile.Name = "lblFile";
            lblFile.Size = new Size(100, 23);
            lblFile.TabIndex = 10;
            // 
            // lblPages
            // 
            lblPages.Location = new Point(0, 0);
            lblPages.Name = "lblPages";
            lblPages.Size = new Size(100, 23);
            lblPages.TabIndex = 13;
            // 
            // lblCoverPage
            // 
            lblCoverPage.Location = new Point(0, 0);
            lblCoverPage.Name = "lblCoverPage";
            lblCoverPage.Size = new Size(100, 23);
            lblCoverPage.TabIndex = 15;
            // 
            // lblCover
            // 
            lblCover.Location = new Point(0, 0);
            lblCover.Name = "lblCover";
            lblCover.Size = new Size(100, 23);
            lblCover.TabIndex = 17;
            // 
            // lblNotes
            // 
            lblNotes.Location = new Point(0, 0);
            lblNotes.Name = "lblNotes";
            lblNotes.Size = new Size(100, 23);
            lblNotes.TabIndex = 21;
            // 
            // DocumentForm
            // 
            ClientSize = new Size(680, 610);
            Controls.Add(lblTitle);
            Controls.Add(txtTitle);
            Controls.Add(lblAuthor);
            Controls.Add(txtAuthor);
            Controls.Add(lblCategory);
            Controls.Add(cmbCategory);
            Controls.Add(lblYear);
            Controls.Add(numYear);
            Controls.Add(lblTags);
            Controls.Add(txtTags);
            Controls.Add(lblFile);
            Controls.Add(txtFilePath);
            Controls.Add(btnBrowseFile);
            Controls.Add(lblPages);
            Controls.Add(numPageCount);
            Controls.Add(lblCoverPage);
            Controls.Add(numCoverPage);
            Controls.Add(lblCover);
            Controls.Add(txtCoverPath);
            Controls.Add(btnBrowseCover);
            Controls.Add(btnExtractCover);
            Controls.Add(lblNotes);
            Controls.Add(txtNotes);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "DocumentForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Document Form";
            ((System.ComponentModel.ISupportInitialize)numYear).EndInit();
            ((System.ComponentModel.ISupportInitialize)numPageCount).EndInit();
            ((System.ComponentModel.ISupportInitialize)numCoverPage).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle;
        private Label lblAuthor;
        private Label lblCategory;
        private Label lblYear;
        private Label lblTags;
        private Label lblFile;
        private Label lblPages;
        private Label lblCoverPage;
        private Label lblCover;
        private Label lblNotes;
    }
}
