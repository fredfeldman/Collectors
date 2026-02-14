namespace DocumentManager
{
    partial class SmartImportForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblSourceFolder;
        private System.Windows.Forms.TextBox txtSource;
        private System.Windows.Forms.Button btnBrowseSource;
        private System.Windows.Forms.Label lblDestination;
        private System.Windows.Forms.TextBox txtDestination;
        private System.Windows.Forms.GroupBox grpOptions;
        private System.Windows.Forms.CheckBox chkPreserveStructure;
        private System.Windows.Forms.CheckBox chkAutoRename;
        private System.Windows.Forms.CheckBox chkOverwrite;
        private System.Windows.Forms.CheckBox chkDeleteSource;
        private System.Windows.Forms.CheckBox chkExtractThumbnails;
        private System.Windows.Forms.Label lblOperation;
        private System.Windows.Forms.Button btnPreview;
        private System.Windows.Forms.ListBox lstPreview;
        private System.Windows.Forms.Button btnImport;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Label lblProgress;
        private System.Windows.Forms.Label lblInstructions;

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
            lblSourceFolder = new System.Windows.Forms.Label();
            txtSource = new System.Windows.Forms.TextBox();
            btnBrowseSource = new System.Windows.Forms.Button();
            lblDestination = new System.Windows.Forms.Label();
            txtDestination = new System.Windows.Forms.TextBox();
            grpOptions = new System.Windows.Forms.GroupBox();
            lblOperation = new System.Windows.Forms.Label();
            chkExtractThumbnails = new System.Windows.Forms.CheckBox();
            chkDeleteSource = new System.Windows.Forms.CheckBox();
            chkOverwrite = new System.Windows.Forms.CheckBox();
            chkAutoRename = new System.Windows.Forms.CheckBox();
            chkPreserveStructure = new System.Windows.Forms.CheckBox();
            btnPreview = new System.Windows.Forms.Button();
            lstPreview = new System.Windows.Forms.ListBox();
            btnImport = new System.Windows.Forms.Button();
            btnCancel = new System.Windows.Forms.Button();
            progressBar = new System.Windows.Forms.ProgressBar();
            lblProgress = new System.Windows.Forms.Label();
            lblInstructions = new System.Windows.Forms.Label();
            grpOptions.SuspendLayout();
            SuspendLayout();
            // 
            // lblInstructions
            // 
            lblInstructions.AutoSize = true;
            lblInstructions.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblInstructions.Location = new System.Drawing.Point(12, 12);
            lblInstructions.MaximumSize = new System.Drawing.Size(760, 0);
            lblInstructions.Name = "lblInstructions";
            lblInstructions.Size = new System.Drawing.Size(750, 40);
            lblInstructions.TabIndex = 0;
            lblInstructions.Text = "Smart Import will move or copy files from a source folder to your library, preserving folder structure and preventing conflicts. " +
                                    "Select a source folder, configure options, preview the changes, then import.";
            // 
            // lblSourceFolder
            // 
            lblSourceFolder.AutoSize = true;
            lblSourceFolder.Location = new System.Drawing.Point(12, 65);
            lblSourceFolder.Name = "lblSourceFolder";
            lblSourceFolder.Size = new System.Drawing.Size(130, 25);
            lblSourceFolder.TabIndex = 1;
            lblSourceFolder.Text = "Source Folder:";
            // 
            // txtSource
            // 
            txtSource.Location = new System.Drawing.Point(12, 93);
            txtSource.Name = "txtSource";
            txtSource.ReadOnly = true;
            txtSource.Size = new System.Drawing.Size(640, 31);
            txtSource.TabIndex = 2;
            // 
            // btnBrowseSource
            // 
            btnBrowseSource.Location = new System.Drawing.Point(658, 91);
            btnBrowseSource.Name = "btnBrowseSource";
            btnBrowseSource.Size = new System.Drawing.Size(120, 35);
            btnBrowseSource.TabIndex = 3;
            btnBrowseSource.Text = "Browse...";
            btnBrowseSource.UseVisualStyleBackColor = true;
            btnBrowseSource.Click += btnBrowseSource_Click;
            // 
            // lblDestination
            // 
            lblDestination.AutoSize = true;
            lblDestination.Location = new System.Drawing.Point(12, 140);
            lblDestination.Name = "lblDestination";
            lblDestination.Size = new System.Drawing.Size(173, 25);
            lblDestination.TabIndex = 4;
            lblDestination.Text = "Destination (Library):";
            // 
            // txtDestination
            // 
            txtDestination.BackColor = System.Drawing.SystemColors.Control;
            txtDestination.Location = new System.Drawing.Point(12, 168);
            txtDestination.Name = "txtDestination";
            txtDestination.ReadOnly = true;
            txtDestination.Size = new System.Drawing.Size(766, 31);
            txtDestination.TabIndex = 5;
            // 
            // grpOptions
            // 
            grpOptions.Controls.Add(lblOperation);
            grpOptions.Controls.Add(chkExtractThumbnails);
            grpOptions.Controls.Add(chkDeleteSource);
            grpOptions.Controls.Add(chkOverwrite);
            grpOptions.Controls.Add(chkAutoRename);
            grpOptions.Controls.Add(chkPreserveStructure);
            grpOptions.Location = new System.Drawing.Point(12, 215);
            grpOptions.Name = "grpOptions";
            grpOptions.Size = new System.Drawing.Size(766, 180);
            grpOptions.TabIndex = 6;
            grpOptions.TabStop = false;
            grpOptions.Text = "Import Options";
            // 
            // lblOperation
            // 
            lblOperation.AutoSize = true;
            lblOperation.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblOperation.ForeColor = System.Drawing.Color.Green;
            lblOperation.Location = new System.Drawing.Point(15, 145);
            lblOperation.Name = "lblOperation";
            lblOperation.Size = new System.Drawing.Size(180, 28);
            lblOperation.TabIndex = 5;
            lblOperation.Text = "Operation: COPY files";
            // 
            // chkExtractThumbnails
            // 
            chkExtractThumbnails.AutoSize = true;
            chkExtractThumbnails.Checked = true;
            chkExtractThumbnails.CheckState = System.Windows.Forms.CheckState.Checked;
            chkExtractThumbnails.Location = new System.Drawing.Point(400, 75);
            chkExtractThumbnails.Name = "chkExtractThumbnails";
            chkExtractThumbnails.Size = new System.Drawing.Size(333, 29);
            chkExtractThumbnails.TabIndex = 4;
            chkExtractThumbnails.Text = "Extract thumbnails after importing";
            chkExtractThumbnails.UseVisualStyleBackColor = true;
            chkExtractThumbnails.CheckedChanged += chkExtractThumbnails_CheckedChanged;
            // 
            // chkDeleteSource
            // 
            chkDeleteSource.AutoSize = true;
            chkDeleteSource.ForeColor = System.Drawing.Color.Red;
            chkDeleteSource.Location = new System.Drawing.Point(400, 35);
            chkDeleteSource.Name = "chkDeleteSource";
            chkDeleteSource.Size = new System.Drawing.Size(342, 29);
            chkDeleteSource.TabIndex = 3;
            chkDeleteSource.Text = "Delete source files after import (MOVE)";
            chkDeleteSource.UseVisualStyleBackColor = true;
            chkDeleteSource.CheckedChanged += chkDeleteSource_CheckedChanged;
            // 
            // chkOverwrite
            // 
            chkOverwrite.AutoSize = true;
            chkOverwrite.Location = new System.Drawing.Point(15, 115);
            chkOverwrite.Name = "chkOverwrite";
            chkOverwrite.Size = new System.Drawing.Size(228, 29);
            chkOverwrite.TabIndex = 2;
            chkOverwrite.Text = "Overwrite existing files";
            chkOverwrite.UseVisualStyleBackColor = true;
            chkOverwrite.CheckedChanged += chkOverwrite_CheckedChanged;
            // 
            // chkAutoRename
            // 
            chkAutoRename.AutoSize = true;
            chkAutoRename.Checked = true;
            chkAutoRename.CheckState = System.Windows.Forms.CheckState.Checked;
            chkAutoRename.Location = new System.Drawing.Point(15, 75);
            chkAutoRename.Name = "chkAutoRename";
            chkAutoRename.Size = new System.Drawing.Size(342, 29);
            chkAutoRename.TabIndex = 1;
            chkAutoRename.Text = "Auto-rename conflicts (recommended)";
            chkAutoRename.UseVisualStyleBackColor = true;
            chkAutoRename.CheckedChanged += chkAutoRename_CheckedChanged;
            // 
            // chkPreserveStructure
            // 
            chkPreserveStructure.AutoSize = true;
            chkPreserveStructure.Checked = true;
            chkPreserveStructure.CheckState = System.Windows.Forms.CheckState.Checked;
            chkPreserveStructure.Location = new System.Drawing.Point(15, 35);
            chkPreserveStructure.Name = "chkPreserveStructure";
            chkPreserveStructure.Size = new System.Drawing.Size(259, 29);
            chkPreserveStructure.TabIndex = 0;
            chkPreserveStructure.Text = "Preserve folder structure";
            chkPreserveStructure.UseVisualStyleBackColor = true;
            chkPreserveStructure.CheckedChanged += chkPreserveStructure_CheckedChanged;
            // 
            // btnPreview
            // 
            btnPreview.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnPreview.Location = new System.Drawing.Point(12, 410);
            btnPreview.Name = "btnPreview";
            btnPreview.Size = new System.Drawing.Size(150, 40);
            btnPreview.TabIndex = 7;
            btnPreview.Text = "Preview Import";
            btnPreview.UseVisualStyleBackColor = true;
            btnPreview.Click += btnPreview_Click;
            // 
            // lstPreview
            // 
            lstPreview.Font = new System.Drawing.Font("Consolas", 9F);
            lstPreview.FormattingEnabled = true;
            lstPreview.ItemHeight = 22;
            lstPreview.Location = new System.Drawing.Point(12, 460);
            lstPreview.Name = "lstPreview";
            lstPreview.Size = new System.Drawing.Size(766, 224);
            lstPreview.TabIndex = 8;
            // 
            // progressBar
            // 
            progressBar.Location = new System.Drawing.Point(12, 695);
            progressBar.Name = "progressBar";
            progressBar.Size = new System.Drawing.Size(766, 30);
            progressBar.TabIndex = 9;
            progressBar.Visible = false;
            // 
            // lblProgress
            // 
            lblProgress.AutoSize = true;
            lblProgress.Location = new System.Drawing.Point(12, 735);
            lblProgress.Name = "lblProgress";
            lblProgress.Size = new System.Drawing.Size(115, 25);
            lblProgress.TabIndex = 10;
            lblProgress.Text = "Processing...";
            lblProgress.Visible = false;
            // 
            // btnImport
            // 
            btnImport.Enabled = false;
            btnImport.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnImport.Location = new System.Drawing.Point(528, 770);
            btnImport.Name = "btnImport";
            btnImport.Size = new System.Drawing.Size(120, 40);
            btnImport.TabIndex = 11;
            btnImport.Text = "Import";
            btnImport.UseVisualStyleBackColor = true;
            btnImport.Click += btnImport_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new System.Drawing.Point(658, 770);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new System.Drawing.Size(120, 40);
            btnCancel.TabIndex = 12;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // SmartImportForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(790, 820);
            Controls.Add(btnCancel);
            Controls.Add(btnImport);
            Controls.Add(lblProgress);
            Controls.Add(progressBar);
            Controls.Add(lstPreview);
            Controls.Add(btnPreview);
            Controls.Add(grpOptions);
            Controls.Add(txtDestination);
            Controls.Add(lblDestination);
            Controls.Add(btnBrowseSource);
            Controls.Add(txtSource);
            Controls.Add(lblSourceFolder);
            Controls.Add(lblInstructions);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SmartImportForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Smart Import - Move Files to Library";
            grpOptions.ResumeLayout(false);
            grpOptions.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
