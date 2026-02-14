namespace ComicBookCollector
{
    partial class BulkEditForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblInstructions;
        private Label lblSelectedCount;
        private GroupBox groupBoxFields;
        private CheckBox chkUpdateTitle;
        private TextBox txtTitle;
        private CheckBox chkUpdatePublisher;
        private TextBox txtPublisher;
        private CheckBox chkUpdateYear;
        private NumericUpDown numYear;
        private CheckBox chkUpdateCondition;
        private ComboBox cmbCondition;
        private CheckBox chkUpdateWriter;
        private TextBox txtWriter;
        private CheckBox chkUpdateArtist;
        private TextBox txtArtist;
        private GroupBox groupBoxOptions;
        private CheckBox chkRenameFiles;
        private Label lblRenameInfo;
        private Button btnPreview;
        private Button btnApply;
        private Button btnCancel;
        private ListBox lstPreview;
        private Label lblPreviewTitle;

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
            lblSelectedCount = new Label();
            groupBoxFields = new GroupBox();
            chkUpdateTitle = new CheckBox();
            txtTitle = new TextBox();
            chkUpdatePublisher = new CheckBox();
            txtPublisher = new TextBox();
            chkUpdateYear = new CheckBox();
            numYear = new NumericUpDown();
            chkUpdateCondition = new CheckBox();
            cmbCondition = new ComboBox();
            chkUpdateWriter = new CheckBox();
            txtWriter = new TextBox();
            chkUpdateArtist = new CheckBox();
            txtArtist = new TextBox();
            groupBoxOptions = new GroupBox();
            chkRenameFiles = new CheckBox();
            lblRenameInfo = new Label();
            lblPreviewTitle = new Label();
            lstPreview = new ListBox();
            btnPreview = new Button();
            btnApply = new Button();
            btnCancel = new Button();
            groupBoxFields.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numYear).BeginInit();
            groupBoxOptions.SuspendLayout();
            SuspendLayout();
            // 
            // lblInstructions
            // 
            lblInstructions.Location = new Point(12, 15);
            lblInstructions.Name = "lblInstructions";
            lblInstructions.Size = new Size(760, 30);
            lblInstructions.TabIndex = 0;
            lblInstructions.Text = "Edit multiple comics at once. Check the fields you want to update:";
            // 
            // lblSelectedCount
            // 
            lblSelectedCount.AutoSize = true;
            lblSelectedCount.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSelectedCount.Location = new Point(12, 45);
            lblSelectedCount.Name = "lblSelectedCount";
            lblSelectedCount.Size = new Size(150, 28);
            lblSelectedCount.TabIndex = 1;
            lblSelectedCount.Text = "0 comics selected";
            // 
            // groupBoxFields
            // 
            groupBoxFields.Controls.Add(chkUpdateArtist);
            groupBoxFields.Controls.Add(txtArtist);
            groupBoxFields.Controls.Add(chkUpdateWriter);
            groupBoxFields.Controls.Add(txtWriter);
            groupBoxFields.Controls.Add(chkUpdateCondition);
            groupBoxFields.Controls.Add(cmbCondition);
            groupBoxFields.Controls.Add(chkUpdateYear);
            groupBoxFields.Controls.Add(numYear);
            groupBoxFields.Controls.Add(chkUpdatePublisher);
            groupBoxFields.Controls.Add(txtPublisher);
            groupBoxFields.Controls.Add(chkUpdateTitle);
            groupBoxFields.Controls.Add(txtTitle);
            groupBoxFields.Location = new Point(12, 85);
            groupBoxFields.Name = "groupBoxFields";
            groupBoxFields.Size = new Size(760, 280);
            groupBoxFields.TabIndex = 2;
            groupBoxFields.TabStop = false;
            groupBoxFields.Text = "Fields to Update";
            // 
            // chkUpdateTitle
            // 
            chkUpdateTitle.AutoSize = true;
            chkUpdateTitle.Location = new Point(20, 35);
            chkUpdateTitle.Name = "chkUpdateTitle";
            chkUpdateTitle.Size = new Size(177, 29);
            chkUpdateTitle.TabIndex = 0;
            chkUpdateTitle.Text = "Series/Title:";
            chkUpdateTitle.UseVisualStyleBackColor = true;
            chkUpdateTitle.CheckedChanged += CheckBox_CheckedChanged;
            // 
            // txtTitle
            // 
            txtTitle.Enabled = false;
            txtTitle.Location = new Point(200, 32);
            txtTitle.Name = "txtTitle";
            txtTitle.PlaceholderText = "Enter new series/title";
            txtTitle.Size = new Size(540, 31);
            txtTitle.TabIndex = 1;
            // 
            // chkUpdatePublisher
            // 
            chkUpdatePublisher.AutoSize = true;
            chkUpdatePublisher.Location = new Point(20, 80);
            chkUpdatePublisher.Name = "chkUpdatePublisher";
            chkUpdatePublisher.Size = new Size(177, 29);
            chkUpdatePublisher.TabIndex = 2;
            chkUpdatePublisher.Text = "Publisher:";
            chkUpdatePublisher.UseVisualStyleBackColor = true;
            chkUpdatePublisher.CheckedChanged += CheckBox_CheckedChanged;
            // 
            // txtPublisher
            // 
            txtPublisher.Enabled = false;
            txtPublisher.Location = new Point(200, 77);
            txtPublisher.Name = "txtPublisher";
            txtPublisher.PlaceholderText = "Enter new publisher";
            txtPublisher.Size = new Size(540, 31);
            txtPublisher.TabIndex = 3;
            // 
            // chkUpdateYear
            // 
            chkUpdateYear.AutoSize = true;
            chkUpdateYear.Location = new Point(20, 125);
            chkUpdateYear.Name = "chkUpdateYear";
            chkUpdateYear.Size = new Size(177, 29);
            chkUpdateYear.TabIndex = 4;
            chkUpdateYear.Text = "Year:";
            chkUpdateYear.UseVisualStyleBackColor = true;
            chkUpdateYear.CheckedChanged += CheckBox_CheckedChanged;
            // 
            // numYear
            // 
            numYear.Enabled = false;
            numYear.Location = new Point(200, 122);
            numYear.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            numYear.Minimum = new decimal(new int[] { 1900, 0, 0, 0 });
            numYear.Name = "numYear";
            numYear.Size = new Size(150, 31);
            numYear.TabIndex = 5;
            numYear.Value = new decimal(new int[] { 2024, 0, 0, 0 });
            // 
            // chkUpdateCondition
            // 
            chkUpdateCondition.AutoSize = true;
            chkUpdateCondition.Location = new Point(20, 170);
            chkUpdateCondition.Name = "chkUpdateCondition";
            chkUpdateCondition.Size = new Size(177, 29);
            chkUpdateCondition.TabIndex = 6;
            chkUpdateCondition.Text = "Condition:";
            chkUpdateCondition.UseVisualStyleBackColor = true;
            chkUpdateCondition.CheckedChanged += CheckBox_CheckedChanged;
            // 
            // cmbCondition
            // 
            cmbCondition.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCondition.Enabled = false;
            cmbCondition.FormattingEnabled = true;
            cmbCondition.Items.AddRange(new object[] { "Mint", "Near Mint", "Very Fine", "Fine", "Very Good", "Good", "Fair", "Poor" });
            cmbCondition.Location = new Point(200, 167);
            cmbCondition.Name = "cmbCondition";
            cmbCondition.Size = new Size(200, 33);
            cmbCondition.TabIndex = 7;
            // 
            // chkUpdateWriter
            // 
            chkUpdateWriter.AutoSize = true;
            chkUpdateWriter.Location = new Point(20, 215);
            chkUpdateWriter.Name = "chkUpdateWriter";
            chkUpdateWriter.Size = new Size(177, 29);
            chkUpdateWriter.TabIndex = 8;
            chkUpdateWriter.Text = "Writer:";
            chkUpdateWriter.UseVisualStyleBackColor = true;
            chkUpdateWriter.CheckedChanged += CheckBox_CheckedChanged;
            // 
            // txtWriter
            // 
            txtWriter.Enabled = false;
            txtWriter.Location = new Point(200, 212);
            txtWriter.Name = "txtWriter";
            txtWriter.PlaceholderText = "Enter writer name";
            txtWriter.Size = new Size(540, 31);
            txtWriter.TabIndex = 9;
            // 
            // chkUpdateArtist
            // 
            chkUpdateArtist.AutoSize = true;
            chkUpdateArtist.Location = new Point(420, 215);
            chkUpdateArtist.Name = "chkUpdateArtist";
            chkUpdateArtist.Size = new Size(177, 29);
            chkUpdateArtist.TabIndex = 10;
            chkUpdateArtist.Text = "Artist:";
            chkUpdateArtist.UseVisualStyleBackColor = true;
            chkUpdateArtist.CheckedChanged += CheckBox_CheckedChanged;
            // 
            // txtArtist
            // 
            txtArtist.Enabled = false;
            txtArtist.Location = new Point(200, 237);
            txtArtist.Name = "txtArtist";
            txtArtist.PlaceholderText = "Enter artist name";
            txtArtist.Size = new Size(540, 31);
            txtArtist.TabIndex = 11;
            // 
            // groupBoxOptions
            // 
            groupBoxOptions.Controls.Add(lblRenameInfo);
            groupBoxOptions.Controls.Add(chkRenameFiles);
            groupBoxOptions.Location = new Point(12, 375);
            groupBoxOptions.Name = "groupBoxOptions";
            groupBoxOptions.Size = new Size(760, 100);
            groupBoxOptions.TabIndex = 3;
            groupBoxOptions.TabStop = false;
            groupBoxOptions.Text = "Options";
            // 
            // chkRenameFiles
            // 
            chkRenameFiles.AutoSize = true;
            chkRenameFiles.Location = new Point(20, 35);
            chkRenameFiles.Name = "chkRenameFiles";
            chkRenameFiles.Size = new Size(489, 29);
            chkRenameFiles.TabIndex = 0;
            chkRenameFiles.Text = "Rename comic files based on updated metadata";
            chkRenameFiles.UseVisualStyleBackColor = true;
            // 
            // lblRenameInfo
            // 
            lblRenameInfo.AutoSize = true;
            lblRenameInfo.ForeColor = Color.Gray;
            lblRenameInfo.Location = new Point(40, 65);
            lblRenameInfo.Name = "lblRenameInfo";
            lblRenameInfo.Size = new Size(450, 25);
            lblRenameInfo.TabIndex = 1;
            lblRenameInfo.Text = "Format: Title #IssueNumber (Year) - Publisher.ext";
            // 
            // lblPreviewTitle
            // 
            lblPreviewTitle.AutoSize = true;
            lblPreviewTitle.Location = new Point(12, 485);
            lblPreviewTitle.Name = "lblPreviewTitle";
            lblPreviewTitle.Size = new Size(293, 25);
            lblPreviewTitle.TabIndex = 4;
            lblPreviewTitle.Text = "Preview Changes (click Preview first):";
            // 
            // lstPreview
            // 
            lstPreview.FormattingEnabled = true;
            lstPreview.ItemHeight = 25;
            lstPreview.Location = new Point(12, 515);
            lstPreview.Name = "lstPreview";
            lstPreview.Size = new Size(760, 154);
            lstPreview.TabIndex = 5;
            // 
            // btnPreview
            // 
            btnPreview.Location = new Point(432, 680);
            btnPreview.Name = "btnPreview";
            btnPreview.Size = new Size(120, 40);
            btnPreview.TabIndex = 6;
            btnPreview.Text = "Preview";
            btnPreview.UseVisualStyleBackColor = true;
            btnPreview.Click += btnPreview_Click;
            // 
            // btnApply
            // 
            btnApply.Location = new Point(558, 680);
            btnApply.Name = "btnApply";
            btnApply.Size = new Size(120, 40);
            btnApply.TabIndex = 7;
            btnApply.Text = "Apply Changes";
            btnApply.UseVisualStyleBackColor = true;
            btnApply.Click += btnApply_Click;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(684, 680);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(88, 40);
            btnCancel.TabIndex = 8;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // BulkEditForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(784, 731);
            Controls.Add(btnCancel);
            Controls.Add(btnApply);
            Controls.Add(btnPreview);
            Controls.Add(lstPreview);
            Controls.Add(lblPreviewTitle);
            Controls.Add(groupBoxOptions);
            Controls.Add(groupBoxFields);
            Controls.Add(lblSelectedCount);
            Controls.Add(lblInstructions);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "BulkEditForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Bulk Edit Comics";
            groupBoxFields.ResumeLayout(false);
            groupBoxFields.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numYear).EndInit();
            groupBoxOptions.ResumeLayout(false);
            groupBoxOptions.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
