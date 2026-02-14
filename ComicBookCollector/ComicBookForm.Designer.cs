namespace ComicBookCollector
{
    partial class ComicBookForm
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtTitle;
        private NumericUpDown numIssueNumber;
        private TextBox txtPublisher;
        private NumericUpDown numYear;
        private ComboBox cmbCondition;
        private NumericUpDown numPrice;
        private TextBox txtNotes;
        private TextBox txtImagePath;
        private TextBox txtFilePath;
        private Button btnBrowse;
        private Button btnBrowseFile;
        private Button btnSave;
        private Button btnCancel;
        private PictureBox pictureBox;
        private Label lblTitle;
        private Label lblIssueNumber;
        private Label lblPublisher;
        private Label lblYear;
        private Label lblCondition;
        private Label lblPrice;
        private Label lblNotes;
        private Label lblCoverImage;
        private Label lblFilePath;
        private Button btnSearchComicVine;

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
            lblTitle = new Label();
            txtTitle = new TextBox();
            lblIssueNumber = new Label();
            numIssueNumber = new NumericUpDown();
            lblPublisher = new Label();
            txtPublisher = new TextBox();
            lblYear = new Label();
            numYear = new NumericUpDown();
            lblCondition = new Label();
            cmbCondition = new ComboBox();
            lblPrice = new Label();
            numPrice = new NumericUpDown();
            lblNotes = new Label();
            txtNotes = new TextBox();
            lblCoverImage = new Label();
            txtImagePath = new TextBox();
            btnBrowse = new Button();
            lblFilePath = new Label();
            txtFilePath = new TextBox();
            btnBrowseFile = new Button();
            pictureBox = new PictureBox();
            btnSave = new Button();
            btnCancel = new Button();
            btnSearchComicVine = new Button();
            ((System.ComponentModel.ISupportInitialize)numIssueNumber).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numYear).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(12, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(47, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Title:";
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(150, 12);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(300, 31);
            txtTitle.TabIndex = 1;
            // 
            // btnSearchComicVine
            // 
            btnSearchComicVine.Location = new Point(460, 10);
            btnSearchComicVine.Name = "btnSearchComicVine";
            btnSearchComicVine.Size = new Size(180, 35);
            btnSearchComicVine.TabIndex = 2;
            btnSearchComicVine.Text = "Search Comic Vine...";
            btnSearchComicVine.UseVisualStyleBackColor = true;
            btnSearchComicVine.Click += btnSearchComicVine_Click;
            // 
            // lblIssueNumber
            // 
            lblIssueNumber.AutoSize = true;
            lblIssueNumber.Location = new Point(12, 55);
            lblIssueNumber.Name = "lblIssueNumber";
            lblIssueNumber.Size = new Size(123, 25);
            lblIssueNumber.TabIndex = 2;
            lblIssueNumber.Text = "Issue Number:";
            // 
            // numIssueNumber
            // 
            numIssueNumber.Location = new Point(150, 53);
            numIssueNumber.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numIssueNumber.Name = "numIssueNumber";
            numIssueNumber.Size = new Size(150, 31);
            numIssueNumber.TabIndex = 3;
            // 
            // lblPublisher
            // 
            lblPublisher.AutoSize = true;
            lblPublisher.Location = new Point(12, 95);
            lblPublisher.Name = "lblPublisher";
            lblPublisher.Size = new Size(85, 25);
            lblPublisher.TabIndex = 4;
            lblPublisher.Text = "Publisher:";
            // 
            // txtPublisher
            // 
            txtPublisher.Location = new Point(150, 92);
            txtPublisher.Name = "txtPublisher";
            txtPublisher.Size = new Size(300, 31);
            txtPublisher.TabIndex = 5;
            // 
            // lblYear
            // 
            lblYear.AutoSize = true;
            lblYear.Location = new Point(12, 135);
            lblYear.Name = "lblYear";
            lblYear.Size = new Size(47, 25);
            lblYear.TabIndex = 6;
            lblYear.Text = "Year:";
            // 
            // numYear
            // 
            numYear.Location = new Point(150, 133);
            numYear.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            numYear.Minimum = new decimal(new int[] { 1900, 0, 0, 0 });
            numYear.Name = "numYear";
            numYear.Size = new Size(150, 31);
            numYear.TabIndex = 7;
            numYear.Value = new decimal(new int[] { 2024, 0, 0, 0 });
            // 
            // lblCondition
            // 
            lblCondition.AutoSize = true;
            lblCondition.Location = new Point(12, 175);
            lblCondition.Name = "lblCondition";
            lblCondition.Size = new Size(90, 25);
            lblCondition.TabIndex = 8;
            lblCondition.Text = "Condition:";
            // 
            // cmbCondition
            // 
            cmbCondition.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCondition.FormattingEnabled = true;
            cmbCondition.Items.AddRange(new object[] { "Mint", "Near Mint", "Very Fine", "Fine", "Very Good", "Good", "Fair", "Poor" });
            cmbCondition.Location = new Point(150, 172);
            cmbCondition.Name = "cmbCondition";
            cmbCondition.Size = new Size(200, 33);
            cmbCondition.TabIndex = 9;
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(12, 215);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(124, 25);
            lblPrice.TabIndex = 10;
            lblPrice.Text = "Purchase Price:";
            // 
            // numPrice
            // 
            numPrice.DecimalPlaces = 2;
            numPrice.Location = new Point(150, 213);
            numPrice.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numPrice.Name = "numPrice";
            numPrice.Size = new Size(150, 31);
            numPrice.TabIndex = 11;
            // 
            // lblNotes
            // 
            lblNotes.AutoSize = true;
            lblNotes.Location = new Point(12, 255);
            lblNotes.Name = "lblNotes";
            lblNotes.Size = new Size(61, 25);
            lblNotes.TabIndex = 12;
            lblNotes.Text = "Notes:";
            // 
            // txtNotes
            // 
            txtNotes.Location = new Point(150, 252);
            txtNotes.Multiline = true;
            txtNotes.Name = "txtNotes";
            txtNotes.Size = new Size(300, 80);
            txtNotes.TabIndex = 13;
            // 
            // lblCoverImage
            // 
            lblCoverImage.AutoSize = true;
            lblCoverImage.Location = new Point(12, 345);
            lblCoverImage.Name = "lblCoverImage";
            lblCoverImage.Size = new Size(111, 25);
            lblCoverImage.TabIndex = 14;
            lblCoverImage.Text = "Cover Image:";
            // 
            // txtImagePath
            // 
            txtImagePath.Location = new Point(150, 342);
            txtImagePath.Name = "txtImagePath";
            txtImagePath.ReadOnly = true;
            txtImagePath.Size = new Size(250, 31);
            txtImagePath.TabIndex = 15;
            // 
            // btnBrowse
            // 
            btnBrowse.Location = new Point(406, 341);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new Size(90, 34);
            btnBrowse.TabIndex = 16;
            btnBrowse.Text = "Browse...";
            btnBrowse.UseVisualStyleBackColor = true;
            btnBrowse.Click += btnBrowse_Click;
            // 
            // lblFilePath
            // 
            lblFilePath.AutoSize = true;
            lblFilePath.Location = new Point(12, 385);
            lblFilePath.Name = "lblFilePath";
            lblFilePath.Size = new Size(76, 25);
            lblFilePath.TabIndex = 20;
            lblFilePath.Text = "File Path:";
            // 
            // txtFilePath
            // 
            txtFilePath.Location = new Point(150, 382);
            txtFilePath.Name = "txtFilePath";
            txtFilePath.ReadOnly = true;
            txtFilePath.Size = new Size(250, 31);
            txtFilePath.TabIndex = 21;
            // 
            // btnBrowseFile
            // 
            btnBrowseFile.Location = new Point(406, 381);
            btnBrowseFile.Name = "btnBrowseFile";
            btnBrowseFile.Size = new Size(90, 34);
            btnBrowseFile.TabIndex = 22;
            btnBrowseFile.Text = "Browse...";
            btnBrowseFile.UseVisualStyleBackColor = true;
            btnBrowseFile.Click += btnBrowseFile_Click;
            // 
            // pictureBox
            // 
            pictureBox.BorderStyle = BorderStyle.FixedSingle;
            pictureBox.Location = new Point(520, 12);
            pictureBox.Name = "pictureBox";
            pictureBox.Size = new Size(250, 360);
            pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox.TabIndex = 17;
            pictureBox.TabStop = false;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(520, 440);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(112, 40);
            btnSave.TabIndex = 18;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(658, 440);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(112, 40);
            btnCancel.TabIndex = 19;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // ComicBookForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 500);
            Controls.Add(btnSearchComicVine);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(pictureBox);
            Controls.Add(btnBrowseFile);
            Controls.Add(txtFilePath);
            Controls.Add(lblFilePath);
            Controls.Add(btnBrowse);
            Controls.Add(txtImagePath);
            Controls.Add(lblCoverImage);
            Controls.Add(txtNotes);
            Controls.Add(lblNotes);
            Controls.Add(numPrice);
            Controls.Add(lblPrice);
            Controls.Add(cmbCondition);
            Controls.Add(lblCondition);
            Controls.Add(numYear);
            Controls.Add(lblYear);
            Controls.Add(txtPublisher);
            Controls.Add(lblPublisher);
            Controls.Add(numIssueNumber);
            Controls.Add(lblIssueNumber);
            Controls.Add(txtTitle);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ComicBookForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Comic Book Details";
            ((System.ComponentModel.ISupportInitialize)numIssueNumber).EndInit();
            ((System.ComponentModel.ISupportInitialize)numYear).EndInit();
            ((System.ComponentModel.ISupportInitialize)numPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
