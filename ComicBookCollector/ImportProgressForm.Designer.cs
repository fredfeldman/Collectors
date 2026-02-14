namespace ComicBookCollector
{
    partial class ImportProgressForm
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtProgress;
        private ProgressBar progressBar;
        private Button btnClose;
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
            lblStatus = new Label();
            txtProgress = new TextBox();
            progressBar = new ProgressBar();
            btnClose = new Button();
            SuspendLayout();
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblStatus.Location = new Point(12, 12);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(251, 28);
            lblStatus.TabIndex = 0;
            lblStatus.Text = "Importing Comic Books...";
            // 
            // txtProgress
            // 
            txtProgress.BackColor = Color.White;
            txtProgress.Font = new Font("Consolas", 9F);
            txtProgress.Location = new Point(12, 50);
            txtProgress.Multiline = true;
            txtProgress.Name = "txtProgress";
            txtProgress.ReadOnly = true;
            txtProgress.ScrollBars = ScrollBars.Vertical;
            txtProgress.Size = new Size(660, 300);
            txtProgress.TabIndex = 1;
            // 
            // progressBar
            // 
            progressBar.Location = new Point(12, 360);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(660, 30);
            progressBar.Style = ProgressBarStyle.Marquee;
            progressBar.TabIndex = 2;
            // 
            // btnClose
            // 
            btnClose.Enabled = false;
            btnClose.Location = new Point(562, 400);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(110, 40);
            btnClose.TabIndex = 3;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // ImportProgressForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(684, 451);
            Controls.Add(btnClose);
            Controls.Add(progressBar);
            Controls.Add(txtProgress);
            Controls.Add(lblStatus);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ImportProgressForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Import Progress";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
