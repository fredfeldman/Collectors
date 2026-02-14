namespace ComicBookCollector
{
    partial class ComicReaderForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pictureBoxPage = new PictureBox();
            panelControls = new Panel();
            btnLastPage = new Button();
            btnNext = new Button();
            lblPageNumber = new Label();
            btnPrevious = new Button();
            btnFirstPage = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBoxPage).BeginInit();
            panelControls.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBoxPage
            // 
            pictureBoxPage.Dock = DockStyle.Fill;
            pictureBoxPage.Location = new Point(0, 0);
            pictureBoxPage.Name = "pictureBoxPage";
            pictureBoxPage.Size = new Size(1024, 718);
            pictureBoxPage.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxPage.TabIndex = 0;
            pictureBoxPage.TabStop = false;
            // 
            // panelControls
            // 
            panelControls.BackColor = Color.FromArgb(64, 64, 64);
            panelControls.Controls.Add(btnLastPage);
            panelControls.Controls.Add(btnNext);
            panelControls.Controls.Add(lblPageNumber);
            panelControls.Controls.Add(btnPrevious);
            panelControls.Controls.Add(btnFirstPage);
            panelControls.Dock = DockStyle.Bottom;
            panelControls.Location = new Point(0, 718);
            panelControls.Name = "panelControls";
            panelControls.Size = new Size(1024, 50);
            panelControls.TabIndex = 1;
            // 
            // btnLastPage
            // 
            btnLastPage.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLastPage.Font = new Font("Segoe UI", 12F);
            btnLastPage.Location = new Point(944, 8);
            btnLastPage.Name = "btnLastPage";
            btnLastPage.Size = new Size(68, 34);
            btnLastPage.TabIndex = 4;
            btnLastPage.Text = "⏭";
            btnLastPage.UseVisualStyleBackColor = true;
            btnLastPage.Click += btnLastPage_Click;
            // 
            // btnNext
            // 
            btnNext.Anchor = AnchorStyles.Top;
            btnNext.Font = new Font("Segoe UI", 12F);
            btnNext.Location = new Point(546, 8);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(68, 34);
            btnNext.TabIndex = 3;
            btnNext.Text = "▶";
            btnNext.UseVisualStyleBackColor = true;
            btnNext.Click += btnNext_Click;
            // 
            // lblPageNumber
            // 
            lblPageNumber.Anchor = AnchorStyles.Top;
            lblPageNumber.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblPageNumber.ForeColor = Color.White;
            lblPageNumber.Location = new Point(410, 8);
            lblPageNumber.Name = "lblPageNumber";
            lblPageNumber.Size = new Size(130, 34);
            lblPageNumber.TabIndex = 2;
            lblPageNumber.Text = "Page 1 of 1";
            lblPageNumber.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnPrevious
            // 
            btnPrevious.Anchor = AnchorStyles.Top;
            btnPrevious.Font = new Font("Segoe UI", 12F);
            btnPrevious.Location = new Point(336, 8);
            btnPrevious.Name = "btnPrevious";
            btnPrevious.Size = new Size(68, 34);
            btnPrevious.TabIndex = 1;
            btnPrevious.Text = "◀";
            btnPrevious.UseVisualStyleBackColor = true;
            btnPrevious.Click += btnPrevious_Click;
            // 
            // btnFirstPage
            // 
            btnFirstPage.Font = new Font("Segoe UI", 12F);
            btnFirstPage.Location = new Point(12, 8);
            btnFirstPage.Name = "btnFirstPage";
            btnFirstPage.Size = new Size(68, 34);
            btnFirstPage.TabIndex = 0;
            btnFirstPage.Text = "⏮";
            btnFirstPage.UseVisualStyleBackColor = true;
            btnFirstPage.Click += btnFirstPage_Click;
            // 
            // ComicReaderForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(1024, 768);
            Controls.Add(pictureBoxPage);
            Controls.Add(panelControls);
            KeyPreview = true;
            Name = "ComicReaderForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Comic Reader";
            WindowState = FormWindowState.Maximized;
            KeyDown += ComicReaderForm_KeyDown;
            ((System.ComponentModel.ISupportInitialize)pictureBoxPage).EndInit();
            panelControls.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBoxPage;
        private Panel panelControls;
        private Button btnNext;
        private Label lblPageNumber;
        private Button btnPrevious;
        private Button btnFirstPage;
        private Button btnLastPage;
    }
}
