namespace ComicBookCollector
{
    partial class MetadataForm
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
            pictureBoxCover = new PictureBox();
            panelMetadata = new Panel();
            txtNotes = new TextBox();
            label8 = new Label();
            txtFilePath = new TextBox();
            label7 = new Label();
            txtPurchasePrice = new TextBox();
            label6 = new Label();
            txtCondition = new TextBox();
            label5 = new Label();
            txtYear = new TextBox();
            label4 = new Label();
            txtPublisher = new TextBox();
            label3 = new Label();
            txtIssueNumber = new TextBox();
            label2 = new Label();
            txtTitle = new TextBox();
            label1 = new Label();
            btnClose = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBoxCover).BeginInit();
            panelMetadata.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBoxCover
            // 
            pictureBoxCover.BorderStyle = BorderStyle.FixedSingle;
            pictureBoxCover.Location = new Point(12, 12);
            pictureBoxCover.Name = "pictureBoxCover";
            pictureBoxCover.Size = new Size(200, 300);
            pictureBoxCover.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxCover.TabIndex = 0;
            pictureBoxCover.TabStop = false;
            // 
            // panelMetadata
            // 
            panelMetadata.Controls.Add(txtNotes);
            panelMetadata.Controls.Add(label8);
            panelMetadata.Controls.Add(txtFilePath);
            panelMetadata.Controls.Add(label7);
            panelMetadata.Controls.Add(txtPurchasePrice);
            panelMetadata.Controls.Add(label6);
            panelMetadata.Controls.Add(txtCondition);
            panelMetadata.Controls.Add(label5);
            panelMetadata.Controls.Add(txtYear);
            panelMetadata.Controls.Add(label4);
            panelMetadata.Controls.Add(txtPublisher);
            panelMetadata.Controls.Add(label3);
            panelMetadata.Controls.Add(txtIssueNumber);
            panelMetadata.Controls.Add(label2);
            panelMetadata.Controls.Add(txtTitle);
            panelMetadata.Controls.Add(label1);
            panelMetadata.Location = new Point(230, 12);
            panelMetadata.Name = "panelMetadata";
            panelMetadata.Size = new Size(442, 400);
            panelMetadata.TabIndex = 1;
            // 
            // txtNotes
            // 
            txtNotes.BackColor = Color.White;
            txtNotes.Location = new Point(120, 285);
            txtNotes.Multiline = true;
            txtNotes.Name = "txtNotes";
            txtNotes.ReadOnly = true;
            txtNotes.ScrollBars = ScrollBars.Vertical;
            txtNotes.Size = new Size(310, 100);
            txtNotes.TabIndex = 15;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label8.Location = new Point(10, 288);
            label8.Name = "label8";
            label8.Size = new Size(44, 15);
            label8.TabIndex = 14;
            label8.Text = "Notes:";
            // 
            // txtFilePath
            // 
            txtFilePath.BackColor = Color.White;
            txtFilePath.Location = new Point(120, 245);
            txtFilePath.Name = "txtFilePath";
            txtFilePath.ReadOnly = true;
            txtFilePath.Size = new Size(310, 23);
            txtFilePath.TabIndex = 13;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label7.Location = new Point(10, 248);
            label7.Name = "label7";
            label7.Size = new Size(58, 15);
            label7.TabIndex = 12;
            label7.Text = "File Path:";
            // 
            // txtPurchasePrice
            // 
            txtPurchasePrice.BackColor = Color.White;
            txtPurchasePrice.Location = new Point(120, 205);
            txtPurchasePrice.Name = "txtPurchasePrice";
            txtPurchasePrice.ReadOnly = true;
            txtPurchasePrice.Size = new Size(150, 23);
            txtPurchasePrice.TabIndex = 11;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label6.Location = new Point(10, 208);
            label6.Name = "label6";
            label6.Size = new Size(93, 15);
            label6.TabIndex = 10;
            label6.Text = "Purchase Price:";
            // 
            // txtCondition
            // 
            txtCondition.BackColor = Color.White;
            txtCondition.Location = new Point(120, 165);
            txtCondition.Name = "txtCondition";
            txtCondition.ReadOnly = true;
            txtCondition.Size = new Size(150, 23);
            txtCondition.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label5.Location = new Point(10, 168);
            label5.Name = "label5";
            label5.Size = new Size(65, 15);
            label5.TabIndex = 8;
            label5.Text = "Condition:";
            // 
            // txtYear
            // 
            txtYear.BackColor = Color.White;
            txtYear.Location = new Point(120, 125);
            txtYear.Name = "txtYear";
            txtYear.ReadOnly = true;
            txtYear.Size = new Size(100, 23);
            txtYear.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label4.Location = new Point(10, 128);
            label4.Name = "label4";
            label4.Size = new Size(35, 15);
            label4.TabIndex = 6;
            label4.Text = "Year:";
            // 
            // txtPublisher
            // 
            txtPublisher.BackColor = Color.White;
            txtPublisher.Location = new Point(120, 85);
            txtPublisher.Name = "txtPublisher";
            txtPublisher.ReadOnly = true;
            txtPublisher.Size = new Size(310, 23);
            txtPublisher.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label3.Location = new Point(10, 88);
            label3.Name = "label3";
            label3.Size = new Size(63, 15);
            label3.TabIndex = 4;
            label3.Text = "Publisher:";
            // 
            // txtIssueNumber
            // 
            txtIssueNumber.BackColor = Color.White;
            txtIssueNumber.Location = new Point(120, 45);
            txtIssueNumber.Name = "txtIssueNumber";
            txtIssueNumber.ReadOnly = true;
            txtIssueNumber.Size = new Size(100, 23);
            txtIssueNumber.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.Location = new Point(10, 48);
            label2.Name = "label2";
            label2.Size = new Size(86, 15);
            label2.TabIndex = 2;
            label2.Text = "Issue Number:";
            // 
            // txtTitle
            // 
            txtTitle.BackColor = Color.White;
            txtTitle.Location = new Point(120, 5);
            txtTitle.Name = "txtTitle";
            txtTitle.ReadOnly = true;
            txtTitle.Size = new Size(310, 23);
            txtTitle.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.Location = new Point(10, 8);
            label1.Name = "label1";
            label1.Size = new Size(35, 15);
            label1.TabIndex = 0;
            label1.Text = "Title:";
            // 
            // btnClose
            // 
            btnClose.Location = new Point(580, 418);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(92, 33);
            btnClose.TabIndex = 2;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // MetadataForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(684, 461);
            Controls.Add(btnClose);
            Controls.Add(panelMetadata);
            Controls.Add(pictureBoxCover);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "MetadataForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Comic Metadata";
            ((System.ComponentModel.ISupportInitialize)pictureBoxCover).EndInit();
            panelMetadata.ResumeLayout(false);
            panelMetadata.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBoxCover;
        private Panel panelMetadata;
        private Label label1;
        private TextBox txtTitle;
        private Label label2;
        private TextBox txtIssueNumber;
        private TextBox txtPublisher;
        private Label label3;
        private TextBox txtYear;
        private Label label4;
        private TextBox txtCondition;
        private Label label5;
        private TextBox txtPurchasePrice;
        private Label label6;
        private TextBox txtFilePath;
        private Label label7;
        private TextBox txtNotes;
        private Label label8;
        private Button btnClose;
    }
}
