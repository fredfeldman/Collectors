namespace ComicBookCollector
{
    partial class PreferencesForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblLibraryFolder;
        private TextBox txtLibraryFolder;
        private Button btnBrowse;
        private CheckBox chkLockFolder;
        private Button btnSave;
        private Button btnCancel;
        private GroupBox groupBox1;
        private Label lblDescription;
        private GroupBox groupBox2;
        private Label lblApiKeyDescription;
        private TextBox txtApiKey;
        private Label lblApiKey;
        private LinkLabel linkLabelGetApiKey;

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
            groupBox1 = new GroupBox();
            lblDescription = new Label();
            chkLockFolder = new CheckBox();
            btnBrowse = new Button();
            txtLibraryFolder = new TextBox();
            lblLibraryFolder = new Label();
            btnSave = new Button();
            btnCancel = new Button();
            groupBox2 = new GroupBox();
            lblApiKeyDescription = new Label();
            txtApiKey = new TextBox();
            lblApiKey = new Label();
            linkLabelGetApiKey = new LinkLabel();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblDescription);
            groupBox1.Controls.Add(chkLockFolder);
            groupBox1.Controls.Add(btnBrowse);
            groupBox1.Controls.Add(txtLibraryFolder);
            groupBox1.Controls.Add(lblLibraryFolder);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(660, 180);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Library Settings";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.ForeColor = Color.Gray;
            lblDescription.Location = new Point(20, 35);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(580, 25);
            lblDescription.TabIndex = 0;
            lblDescription.Text = "Set the default folder where your comic book files (CBR) are stored.";
            // 
            // chkLockFolder
            // 
            chkLockFolder.AutoSize = true;
            chkLockFolder.Location = new Point(20, 135);
            chkLockFolder.Name = "chkLockFolder";
            chkLockFolder.Size = new Size(382, 29);
            chkLockFolder.TabIndex = 4;
            chkLockFolder.Text = "Lock library folder (prevent modifications)";
            chkLockFolder.UseVisualStyleBackColor = true;
            chkLockFolder.CheckedChanged += chkLockFolder_CheckedChanged;
            // 
            // btnBrowse
            // 
            btnBrowse.Location = new Point(544, 88);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new Size(100, 34);
            btnBrowse.TabIndex = 3;
            btnBrowse.Text = "Browse...";
            btnBrowse.UseVisualStyleBackColor = true;
            btnBrowse.Click += btnBrowse_Click;
            // 
            // txtLibraryFolder
            // 
            txtLibraryFolder.Location = new Point(150, 90);
            txtLibraryFolder.Name = "txtLibraryFolder";
            txtLibraryFolder.Size = new Size(388, 31);
            txtLibraryFolder.TabIndex = 2;
            // 
            // lblLibraryFolder
            // 
            lblLibraryFolder.AutoSize = true;
            lblLibraryFolder.Location = new Point(20, 93);
            lblLibraryFolder.Name = "lblLibraryFolder";
            lblLibraryFolder.Size = new Size(120, 25);
            lblLibraryFolder.TabIndex = 1;
            lblLibraryFolder.Text = "Library Folder:";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(linkLabelGetApiKey);
            groupBox2.Controls.Add(lblApiKeyDescription);
            groupBox2.Controls.Add(txtApiKey);
            groupBox2.Controls.Add(lblApiKey);
            groupBox2.Location = new Point(12, 198);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(660, 150);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            groupBox2.Text = "Comic Vine Integration";
            // 
            // lblApiKeyDescription
            // 
            lblApiKeyDescription.AutoSize = true;
            lblApiKeyDescription.ForeColor = Color.Gray;
            lblApiKeyDescription.Location = new Point(20, 35);
            lblApiKeyDescription.Name = "lblApiKeyDescription";
            lblApiKeyDescription.Size = new Size(580, 25);
            lblApiKeyDescription.TabIndex = 0;
            lblApiKeyDescription.Text = "Enter your Comic Vine API key to enable metadata search and import.";
            // 
            // lblApiKey
            // 
            lblApiKey.AutoSize = true;
            lblApiKey.Location = new Point(20, 75);
            lblApiKey.Name = "lblApiKey";
            lblApiKey.Size = new Size(75, 25);
            lblApiKey.TabIndex = 1;
            lblApiKey.Text = "API Key:";
            // 
            // txtApiKey
            // 
            txtApiKey.Location = new Point(100, 72);
            txtApiKey.Name = "txtApiKey";
            txtApiKey.PasswordChar = '●';
            txtApiKey.Size = new Size(544, 31);
            txtApiKey.TabIndex = 2;
            // 
            // linkLabelGetApiKey
            // 
            linkLabelGetApiKey.AutoSize = true;
            linkLabelGetApiKey.Location = new Point(20, 110);
            linkLabelGetApiKey.Name = "linkLabelGetApiKey";
            linkLabelGetApiKey.Size = new Size(260, 25);
            linkLabelGetApiKey.TabIndex = 3;
            linkLabelGetApiKey.TabStop = true;
            linkLabelGetApiKey.Text = "Get a free API key from Comic Vine";
            linkLabelGetApiKey.LinkClicked += linkLabelGetApiKey_LinkClicked;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(460, 360);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(100, 40);
            btnSave.TabIndex = 1;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(572, 360);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(100, 40);
            btnCancel.TabIndex = 2;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // PreferencesForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(684, 414);
            Controls.Add(groupBox2);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "PreferencesForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Preferences";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }
    }
}
