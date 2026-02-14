namespace ComicBookCollector
{
    partial class FolderToArchiveForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblInstructions;
        private Label lblSourceFolder;
        private TextBox txtSourceFolder;
        private Button btnBrowseSource;
        private GroupBox groupBoxMetadata;
        private Label lblTitle;
        private TextBox txtTitle;
        private Label lblIssueNumber;
        private NumericUpDown numIssueNumber;
        private Label lblPublisher;
        private TextBox txtPublisher;
        private Label lblYear;
        private NumericUpDown numYear;
        private GroupBox groupBoxOutput;
        private Label lblOutputFolder;
        private TextBox txtOutputFolder;
        private Button btnBrowseOutput;
        private Label lblFileName;
        private TextBox txtFileName;
        private Label lblFormat;
        private RadioButton rbCBZ;
        private RadioButton rbCBR;
        private CheckBox chkAddToCollection;
        private Button btnCreate;
        private Button btnCancel;
        private Label lblPreview;
        private ListBox lstImageFiles;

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
            lblInstructions = new Label();
            lblSourceFolder = new Label();
            txtSourceFolder = new TextBox();
            btnBrowseSource = new Button();
            groupBoxMetadata = new GroupBox();
            lblTitle = new Label();
            txtTitle = new TextBox();
            lblIssueNumber = new Label();
            numIssueNumber = new NumericUpDown();
            lblPublisher = new Label();
            txtPublisher = new TextBox();
            lblYear = new Label();
            numYear = new NumericUpDown();
            groupBoxOutput = new GroupBox();
            lblOutputFolder = new Label();
            txtOutputFolder = new TextBox();
            btnBrowseOutput = new Button();
            lblFileName = new Label();
            txtFileName = new TextBox();
            lblFormat = new Label();
            rbCBZ = new RadioButton();
            rbCBR = new RadioButton();
            chkAddToCollection = new CheckBox();
            lblPreview = new Label();
            lstImageFiles = new ListBox();
            btnCreate = new Button();
            btnCancel = new Button();
            groupBoxMetadata.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numIssueNumber).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numYear).BeginInit();
            groupBoxOutput.SuspendLayout();
            SuspendLayout();
            // 
            // lblInstructions
            // 
            lblInstructions.Location = new Point(12, 15);
            lblInstructions.Name = "lblInstructions";
            lblInstructions.Size = new Size(760, 40);
            lblInstructions.TabIndex = 0;
            lblInstructions.Text = "Import a folder containing comic images and create a compressed archive (CBZ/CBR) file.";
            // 
            // lblSourceFolder
            // 
            lblSourceFolder.AutoSize = true;
            lblSourceFolder.Location = new Point(12, 65);
            lblSourceFolder.Name = "lblSourceFolder";
            lblSourceFolder.Size = new Size(113, 25);
            lblSourceFolder.TabIndex = 1;
            lblSourceFolder.Text = "Source Folder:";
            // 
            // txtSourceFolder
            // 
            txtSourceFolder.Location = new Point(130, 62);
            txtSourceFolder.Name = "txtSourceFolder";
            txtSourceFolder.ReadOnly = true;
            txtSourceFolder.Size = new Size(500, 31);
            txtSourceFolder.TabIndex = 2;
            // 
            // btnBrowseSource
            // 
            btnBrowseSource.Location = new Point(640, 60);
            btnBrowseSource.Name = "btnBrowseSource";
            btnBrowseSource.Size = new Size(132, 35);
            btnBrowseSource.TabIndex = 3;
            btnBrowseSource.Text = "Browse...";
            btnBrowseSource.UseVisualStyleBackColor = true;
            btnBrowseSource.Click += btnBrowseSource_Click;
            // 
            // lblPreview
            // 
            lblPreview.AutoSize = true;
            lblPreview.Location = new Point(12, 105);
            lblPreview.Name = "lblPreview";
            lblPreview.Size = new Size(104, 25);
            lblPreview.TabIndex = 4;
            lblPreview.Text = "Image Files:";
            // 
            // lstImageFiles
            // 
            lstImageFiles.FormattingEnabled = true;
            lstImageFiles.ItemHeight = 25;
            lstImageFiles.Location = new Point(130, 105);
            lstImageFiles.Name = "lstImageFiles";
            lstImageFiles.Size = new Size(642, 129);
            lstImageFiles.TabIndex = 5;
            // 
            // groupBoxMetadata
            // 
            groupBoxMetadata.Controls.Add(lblTitle);
            groupBoxMetadata.Controls.Add(txtTitle);
            groupBoxMetadata.Controls.Add(lblIssueNumber);
            groupBoxMetadata.Controls.Add(numIssueNumber);
            groupBoxMetadata.Controls.Add(lblPublisher);
            groupBoxMetadata.Controls.Add(txtPublisher);
            groupBoxMetadata.Controls.Add(lblYear);
            groupBoxMetadata.Controls.Add(numYear);
            groupBoxMetadata.Location = new Point(12, 245);
            groupBoxMetadata.Name = "groupBoxMetadata";
            groupBoxMetadata.Size = new Size(760, 140);
            groupBoxMetadata.TabIndex = 6;
            groupBoxMetadata.TabStop = false;
            groupBoxMetadata.Text = "Comic Metadata";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(15, 35);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(47, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Title:";
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(120, 32);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(300, 31);
            txtTitle.TabIndex = 1;
            txtTitle.TextChanged += UpdateFileName;
            // 
            // lblIssueNumber
            // 
            lblIssueNumber.AutoSize = true;
            lblIssueNumber.Location = new Point(440, 35);
            lblIssueNumber.Name = "lblIssueNumber";
            lblIssueNumber.Size = new Size(57, 25);
            lblIssueNumber.TabIndex = 2;
            lblIssueNumber.Text = "Issue:";
            // 
            // numIssueNumber
            // 
            numIssueNumber.Location = new Point(505, 32);
            numIssueNumber.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numIssueNumber.Name = "numIssueNumber";
            numIssueNumber.Size = new Size(100, 31);
            numIssueNumber.TabIndex = 3;
            numIssueNumber.ValueChanged += UpdateFileName;
            // 
            // lblPublisher
            // 
            lblPublisher.AutoSize = true;
            lblPublisher.Location = new Point(15, 80);
            lblPublisher.Name = "lblPublisher";
            lblPublisher.Size = new Size(85, 25);
            lblPublisher.TabIndex = 4;
            lblPublisher.Text = "Publisher:";
            // 
            // txtPublisher
            // 
            txtPublisher.Location = new Point(120, 77);
            txtPublisher.Name = "txtPublisher";
            txtPublisher.Size = new Size(300, 31);
            txtPublisher.TabIndex = 5;
            txtPublisher.TextChanged += UpdateFileName;
            // 
            // lblYear
            // 
            lblYear.AutoSize = true;
            lblYear.Location = new Point(440, 80);
            lblYear.Name = "lblYear";
            lblYear.Size = new Size(47, 25);
            lblYear.TabIndex = 6;
            lblYear.Text = "Year:";
            // 
            // numYear
            // 
            numYear.Location = new Point(505, 77);
            numYear.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            numYear.Minimum = new decimal(new int[] { 1900, 0, 0, 0 });
            numYear.Name = "numYear";
            numYear.Size = new Size(100, 31);
            numYear.TabIndex = 7;
            numYear.Value = new decimal(new int[] { 2024, 0, 0, 0 });
            numYear.ValueChanged += UpdateFileName;
            // 
            // groupBoxOutput
            // 
            groupBoxOutput.Controls.Add(lblOutputFolder);
            groupBoxOutput.Controls.Add(txtOutputFolder);
            groupBoxOutput.Controls.Add(btnBrowseOutput);
            groupBoxOutput.Controls.Add(lblFileName);
            groupBoxOutput.Controls.Add(txtFileName);
            groupBoxOutput.Controls.Add(lblFormat);
            groupBoxOutput.Controls.Add(rbCBZ);
            groupBoxOutput.Controls.Add(rbCBR);
            groupBoxOutput.Location = new Point(12, 395);
            groupBoxOutput.Name = "groupBoxOutput";
            groupBoxOutput.Size = new Size(760, 165);
            groupBoxOutput.TabIndex = 7;
            groupBoxOutput.TabStop = false;
            groupBoxOutput.Text = "Output Settings";
            // 
            // lblOutputFolder
            // 
            lblOutputFolder.AutoSize = true;
            lblOutputFolder.Location = new Point(15, 35);
            lblOutputFolder.Name = "lblOutputFolder";
            lblOutputFolder.Size = new Size(119, 25);
            lblOutputFolder.TabIndex = 0;
            lblOutputFolder.Text = "Output Folder:";
            // 
            // txtOutputFolder
            // 
            txtOutputFolder.Location = new Point(145, 32);
            txtOutputFolder.Name = "txtOutputFolder";
            txtOutputFolder.ReadOnly = true;
            txtOutputFolder.Size = new Size(470, 31);
            txtOutputFolder.TabIndex = 1;
            // 
            // btnBrowseOutput
            // 
            btnBrowseOutput.Location = new Point(625, 30);
            btnBrowseOutput.Name = "btnBrowseOutput";
            btnBrowseOutput.Size = new Size(120, 35);
            btnBrowseOutput.TabIndex = 2;
            btnBrowseOutput.Text = "Browse...";
            btnBrowseOutput.UseVisualStyleBackColor = true;
            btnBrowseOutput.Click += btnBrowseOutput_Click;
            // 
            // lblFileName
            // 
            lblFileName.AutoSize = true;
            lblFileName.Location = new Point(15, 80);
            lblFileName.Name = "lblFileName";
            lblFileName.Size = new Size(90, 25);
            lblFileName.TabIndex = 3;
            lblFileName.Text = "File Name:";
            // 
            // txtFileName
            // 
            txtFileName.Location = new Point(145, 77);
            txtFileName.Name = "txtFileName";
            txtFileName.Size = new Size(470, 31);
            txtFileName.TabIndex = 4;
            // 
            // lblFormat
            // 
            lblFormat.AutoSize = true;
            lblFormat.Location = new Point(15, 125);
            lblFormat.Name = "lblFormat";
            lblFormat.Size = new Size(70, 25);
            lblFormat.TabIndex = 5;
            lblFormat.Text = "Format:";
            // 
            // rbCBZ
            // 
            rbCBZ.AutoSize = true;
            rbCBZ.Checked = true;
            rbCBZ.Location = new Point(145, 123);
            rbCBZ.Name = "rbCBZ";
            rbCBZ.Size = new Size(135, 29);
            rbCBZ.TabIndex = 6;
            rbCBZ.TabStop = true;
            rbCBZ.Text = "CBZ (ZIP)";
            rbCBZ.UseVisualStyleBackColor = true;
            rbCBZ.CheckedChanged += rbFormat_CheckedChanged;
            // 
            // rbCBR
            // 
            rbCBR.AutoSize = true;
            rbCBR.Enabled = false;
            rbCBR.Location = new Point(300, 123);
            rbCBR.Name = "rbCBR";
            rbCBR.Size = new Size(270, 29);
            rbCBR.TabIndex = 7;
            rbCBR.Text = "CBR (RAR) - Not supported";
            rbCBR.UseVisualStyleBackColor = true;
            // 
            // chkAddToCollection
            // 
            chkAddToCollection.AutoSize = true;
            chkAddToCollection.Checked = true;
            chkAddToCollection.CheckState = CheckState.Checked;
            chkAddToCollection.Location = new Point(27, 572);
            chkAddToCollection.Name = "chkAddToCollection";
            chkAddToCollection.Size = new Size(339, 29);
            chkAddToCollection.TabIndex = 8;
            chkAddToCollection.Text = "Add created archive to my collection";
            chkAddToCollection.UseVisualStyleBackColor = true;
            // 
            // btnCreate
            // 
            btnCreate.Location = new Point(540, 565);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(120, 40);
            btnCreate.TabIndex = 9;
            btnCreate.Text = "Create Archive";
            btnCreate.UseVisualStyleBackColor = true;
            btnCreate.Click += btnCreate_Click;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(670, 565);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(100, 40);
            btnCancel.TabIndex = 10;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // FolderToArchiveForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(784, 621);
            Controls.Add(btnCancel);
            Controls.Add(btnCreate);
            Controls.Add(chkAddToCollection);
            Controls.Add(groupBoxOutput);
            Controls.Add(groupBoxMetadata);
            Controls.Add(lstImageFiles);
            Controls.Add(lblPreview);
            Controls.Add(btnBrowseSource);
            Controls.Add(txtSourceFolder);
            Controls.Add(lblSourceFolder);
            Controls.Add(lblInstructions);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FolderToArchiveForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Create Comic Archive from Folder";
            groupBoxMetadata.ResumeLayout(false);
            groupBoxMetadata.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numIssueNumber).EndInit();
            ((System.ComponentModel.ISupportInitialize)numYear).EndInit();
            groupBoxOutput.ResumeLayout(false);
            groupBoxOutput.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
