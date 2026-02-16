namespace ComicBookCollector
{
    partial class LibrarySelectionForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            librariesListBox = new ListBox();
            lblTitle = new Label();
            btnOpen = new Button();
            btnNew = new Button();
            btnRename = new Button();
            btnDelete = new Button();
            btnCancel = new Button();
            lblStats = new Label();
            lblInstructions = new Label();
            SuspendLayout();
            // 
            // librariesListBox
            // 
            librariesListBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            librariesListBox.Font = new Font("Segoe UI", 11F);
            librariesListBox.FormattingEnabled = true;
            librariesListBox.ItemHeight = 20;
            librariesListBox.Location = new Point(12, 85);
            librariesListBox.Name = "librariesListBox";
            librariesListBox.Size = new Size(560, 244);
            librariesListBox.TabIndex = 0;
            librariesListBox.SelectedIndexChanged += LibrariesListBox_SelectedIndexChanged;
            librariesListBox.DoubleClick += LibrariesListBox_DoubleClick;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(12, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(222, 25);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Select Library to Open";
            // 
            // btnOpen
            // 
            btnOpen.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnOpen.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnOpen.Location = new Point(478, 380);
            btnOpen.Name = "btnOpen";
            btnOpen.Size = new Size(94, 35);
            btnOpen.TabIndex = 2;
            btnOpen.Text = "Open";
            btnOpen.UseVisualStyleBackColor = true;
            btnOpen.Click += BtnOpen_Click;
            // 
            // btnNew
            // 
            btnNew.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnNew.Location = new Point(12, 380);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(94, 35);
            btnNew.TabIndex = 3;
            btnNew.Text = "New...";
            btnNew.UseVisualStyleBackColor = true;
            btnNew.Click += BtnNew_Click;
            // 
            // btnRename
            // 
            btnRename.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnRename.Location = new Point(112, 380);
            btnRename.Name = "btnRename";
            btnRename.Size = new Size(94, 35);
            btnRename.TabIndex = 4;
            btnRename.Text = "Rename...";
            btnRename.UseVisualStyleBackColor = true;
            btnRename.Click += BtnRename_Click;
            // 
            // btnDelete
            // 
            btnDelete.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnDelete.Location = new Point(212, 380);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 35);
            btnDelete.TabIndex = 5;
            btnDelete.Text = "Delete...";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += BtnDelete_Click;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancel.Location = new Point(378, 380);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(94, 35);
            btnCancel.TabIndex = 6;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += BtnCancel_Click;
            // 
            // lblStats
            // 
            lblStats.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblStats.Font = new Font("Segoe UI", 9F);
            lblStats.ForeColor = SystemColors.GrayText;
            lblStats.Location = new Point(12, 340);
            lblStats.Name = "lblStats";
            lblStats.Size = new Size(560, 30);
            lblStats.TabIndex = 7;
            lblStats.Text = "Select a library to view details";
            // 
            // lblInstructions
            // 
            lblInstructions.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblInstructions.Font = new Font("Segoe UI", 9F);
            lblInstructions.ForeColor = SystemColors.GrayText;
            lblInstructions.Location = new Point(12, 50);
            lblInstructions.Name = "lblInstructions";
            lblInstructions.Size = new Size(560, 25);
            lblInstructions.TabIndex = 8;
            lblInstructions.Text = "Each library has its own database and settings. Create multiple libraries to organize different collections.";
            // 
            // LibrarySelectionForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(584, 427);
            Controls.Add(lblInstructions);
            Controls.Add(lblStats);
            Controls.Add(btnCancel);
            Controls.Add(btnDelete);
            Controls.Add(btnRename);
            Controls.Add(btnNew);
            Controls.Add(btnOpen);
            Controls.Add(lblTitle);
            Controls.Add(librariesListBox);
            MinimumSize = new Size(600, 400);
            Name = "LibrarySelectionForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Comic Book Collector - Select Library";
            Load += LibrarySelectionForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox librariesListBox;
        private Label lblTitle;
        private Button btnOpen;
        private Button btnNew;
        private Button btnRename;
        private Button btnDelete;
        private Button btnCancel;
        private Label lblStats;
        private Label lblInstructions;
    }
}
