namespace ComicBookCollector
{
    partial class ComicVineSearchForm
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtSearch;
        private Button btnSearch;
        private ListBox lstResults;
        private Button btnSelect;
        private Button btnCancel;
        private Label lblInstructions;
        private ProgressBar progressBar;
        private Label lblStatus;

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
            txtSearch = new TextBox();
            btnSearch = new Button();
            lstResults = new ListBox();
            btnSelect = new Button();
            btnCancel = new Button();
            lblInstructions = new Label();
            progressBar = new ProgressBar();
            lblStatus = new Label();
            SuspendLayout();
            // 
            // lblInstructions
            // 
            lblInstructions.AutoSize = true;
            lblInstructions.Location = new Point(12, 15);
            lblInstructions.Name = "lblInstructions";
            lblInstructions.Size = new Size(450, 25);
            lblInstructions.TabIndex = 0;
            lblInstructions.Text = "Search Comic Vine for comic metadata:";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(12, 45);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Enter comic title (e.g., \"Amazing Spider-Man 1\")";
            txtSearch.Size = new Size(500, 31);
            txtSearch.TabIndex = 1;
            txtSearch.KeyDown += txtSearch_KeyDown;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(520, 43);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(100, 35);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // progressBar
            // 
            progressBar.Location = new Point(12, 85);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(608, 10);
            progressBar.Style = ProgressBarStyle.Marquee;
            progressBar.TabIndex = 3;
            progressBar.Visible = false;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(12, 100);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(0, 25);
            lblStatus.TabIndex = 4;
            // 
            // lstResults
            // 
            lstResults.FormattingEnabled = true;
            lstResults.ItemHeight = 25;
            lstResults.Location = new Point(12, 130);
            lstResults.Name = "lstResults";
            lstResults.Size = new Size(608, 329);
            lstResults.TabIndex = 5;
            lstResults.DoubleClick += lstResults_DoubleClick;
            // 
            // btnSelect
            // 
            btnSelect.Enabled = false;
            btnSelect.Location = new Point(420, 470);
            btnSelect.Name = "btnSelect";
            btnSelect.Size = new Size(100, 35);
            btnSelect.TabIndex = 6;
            btnSelect.Text = "Select";
            btnSelect.UseVisualStyleBackColor = true;
            btnSelect.Click += btnSelect_Click;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(520, 470);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(100, 35);
            btnCancel.TabIndex = 7;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // ComicVineSearchForm
            // 
            AcceptButton = btnSearch;
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(634, 521);
            Controls.Add(lblStatus);
            Controls.Add(progressBar);
            Controls.Add(btnCancel);
            Controls.Add(btnSelect);
            Controls.Add(lstResults);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(lblInstructions);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ComicVineSearchForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Search Comic Vine";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
