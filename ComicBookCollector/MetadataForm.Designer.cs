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
            tabControl = new TabControl();
            tabBasic = new TabPage();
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
            tabComicVine = new TabPage();
            panelComicVine = new Panel();
            txtCredits = new TextBox();
            labelCredits = new Label();
            txtDescription = new TextBox();
            labelDescription = new Label();
            txtArtist = new TextBox();
            labelArtist = new Label();
            txtWriter = new TextBox();
            labelWriter = new Label();
            txtCoverDate = new TextBox();
            labelCoverDate = new Label();
            txtSeriesName = new TextBox();
            labelSeriesName = new Label();
            txtIssueName = new TextBox();
            labelIssueName = new Label();
            txtComicVineId = new TextBox();
            labelComicVineId = new Label();
            btnSearchComicVine = new Button();
            btnClose = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBoxCover).BeginInit();
            tabControl.SuspendLayout();
            tabBasic.SuspendLayout();
            panelMetadata.SuspendLayout();
            tabComicVine.SuspendLayout();
            panelComicVine.SuspendLayout();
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
            // tabControl
            // 
            tabControl.Controls.Add(tabBasic);
            tabControl.Controls.Add(tabComicVine);
            tabControl.Location = new Point(230, 12);
            tabControl.Name = "tabControl";
            tabControl.SelectedIndex = 0;
            tabControl.Size = new Size(560, 500);
            tabControl.TabIndex = 1;
            // 
            // tabBasic
            // 
            tabBasic.Controls.Add(panelMetadata);
            tabBasic.Location = new Point(4, 24);
            tabBasic.Name = "tabBasic";
            tabBasic.Padding = new Padding(3);
            tabBasic.Size = new Size(552, 472);
            tabBasic.TabIndex = 0;
            tabBasic.Text = "Basic Info";
            tabBasic.UseVisualStyleBackColor = true;
            // 
            // panelMetadata
            // 
            panelMetadata.AutoScroll = true;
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
            panelMetadata.Dock = DockStyle.Fill;
            panelMetadata.Location = new Point(3, 3);
            panelMetadata.Name = "panelMetadata";
            panelMetadata.Size = new Size(546, 466);
            panelMetadata.TabIndex = 0;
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
            // tabComicVine
            // 
            tabComicVine.Controls.Add(panelComicVine);
            tabComicVine.Location = new Point(4, 24);
            tabComicVine.Name = "tabComicVine";
            tabComicVine.Padding = new Padding(3);
            tabComicVine.Size = new Size(552, 472);
            tabComicVine.TabIndex = 1;
            tabComicVine.Text = "ComicVine Data";
            tabComicVine.UseVisualStyleBackColor = true;
            // 
            // panelComicVine
            // 
            panelComicVine.AutoScroll = true;
            panelComicVine.Controls.Add(txtCredits);
            panelComicVine.Controls.Add(labelCredits);
            panelComicVine.Controls.Add(txtDescription);
            panelComicVine.Controls.Add(labelDescription);
            panelComicVine.Controls.Add(txtArtist);
            panelComicVine.Controls.Add(labelArtist);
            panelComicVine.Controls.Add(txtWriter);
            panelComicVine.Controls.Add(labelWriter);
            panelComicVine.Controls.Add(txtCoverDate);
            panelComicVine.Controls.Add(labelCoverDate);
            panelComicVine.Controls.Add(txtSeriesName);
            panelComicVine.Controls.Add(labelSeriesName);
            panelComicVine.Controls.Add(txtIssueName);
            panelComicVine.Controls.Add(labelIssueName);
            panelComicVine.Controls.Add(txtComicVineId);
            panelComicVine.Controls.Add(labelComicVineId);
            panelComicVine.Dock = DockStyle.Fill;
            panelComicVine.Location = new Point(3, 3);
            panelComicVine.Name = "panelComicVine";
            panelComicVine.Size = new Size(546, 466);
            panelComicVine.TabIndex = 0;
            // 
            // txtComicVineId
            // 
            txtComicVineId.BackColor = Color.White;
            txtComicVineId.Location = new Point(120, 5);
            txtComicVineId.Name = "txtComicVineId";
            txtComicVineId.ReadOnly = true;
            txtComicVineId.Size = new Size(150, 23);
            txtComicVineId.TabIndex = 1;
            // 
            // labelComicVineId
            // 
            labelComicVineId.AutoSize = true;
            labelComicVineId.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelComicVineId.Location = new Point(10, 8);
            labelComicVineId.Name = "labelComicVineId";
            labelComicVineId.Size = new Size(95, 15);
            labelComicVineId.TabIndex = 0;
            labelComicVineId.Text = "ComicVine ID:";
            // 
            // txtIssueName
            // 
            txtIssueName.BackColor = Color.White;
            txtIssueName.Location = new Point(120, 45);
            txtIssueName.Name = "txtIssueName";
            txtIssueName.ReadOnly = true;
            txtIssueName.Size = new Size(410, 23);
            txtIssueName.TabIndex = 3;
            // 
            // labelIssueName
            // 
            labelIssueName.AutoSize = true;
            labelIssueName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelIssueName.Location = new Point(10, 48);
            labelIssueName.Name = "labelIssueName";
            labelIssueName.Size = new Size(78, 15);
            labelIssueName.TabIndex = 2;
            labelIssueName.Text = "Issue Name:";
            // 
            // txtSeriesName
            // 
            txtSeriesName.BackColor = Color.White;
            txtSeriesName.Location = new Point(120, 85);
            txtSeriesName.Name = "txtSeriesName";
            txtSeriesName.ReadOnly = true;
            txtSeriesName.Size = new Size(410, 23);
            txtSeriesName.TabIndex = 5;
            // 
            // labelSeriesName
            // 
            labelSeriesName.AutoSize = true;
            labelSeriesName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelSeriesName.Location = new Point(10, 88);
            labelSeriesName.Name = "labelSeriesName";
            labelSeriesName.Size = new Size(82, 15);
            labelSeriesName.TabIndex = 4;
            labelSeriesName.Text = "Series Name:";
            // 
            // txtCoverDate
            // 
            txtCoverDate.BackColor = Color.White;
            txtCoverDate.Location = new Point(120, 125);
            txtCoverDate.Name = "txtCoverDate";
            txtCoverDate.ReadOnly = true;
            txtCoverDate.Size = new Size(200, 23);
            txtCoverDate.TabIndex = 7;
            // 
            // labelCoverDate
            // 
            labelCoverDate.AutoSize = true;
            labelCoverDate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelCoverDate.Location = new Point(10, 128);
            labelCoverDate.Name = "labelCoverDate";
            labelCoverDate.Size = new Size(74, 15);
            labelCoverDate.TabIndex = 6;
            labelCoverDate.Text = "Cover Date:";
            // 
            // txtWriter
            // 
            txtWriter.BackColor = Color.White;
            txtWriter.Location = new Point(120, 165);
            txtWriter.Name = "txtWriter";
            txtWriter.ReadOnly = true;
            txtWriter.Size = new Size(410, 23);
            txtWriter.TabIndex = 9;
            // 
            // labelWriter
            // 
            labelWriter.AutoSize = true;
            labelWriter.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelWriter.Location = new Point(10, 168);
            labelWriter.Name = "labelWriter";
            labelWriter.Size = new Size(48, 15);
            labelWriter.TabIndex = 8;
            labelWriter.Text = "Writer:";
            // 
            // txtArtist
            // 
            txtArtist.BackColor = Color.White;
            txtArtist.Location = new Point(120, 205);
            txtArtist.Name = "txtArtist";
            txtArtist.ReadOnly = true;
            txtArtist.Size = new Size(410, 23);
            txtArtist.TabIndex = 11;
            // 
            // labelArtist
            // 
            labelArtist.AutoSize = true;
            labelArtist.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelArtist.Location = new Point(10, 208);
            labelArtist.Name = "labelArtist";
            labelArtist.Size = new Size(42, 15);
            labelArtist.TabIndex = 10;
            labelArtist.Text = "Artist:";
            // 
            // txtDescription
            // 
            txtDescription.BackColor = Color.White;
            txtDescription.Location = new Point(120, 245);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.ReadOnly = true;
            txtDescription.ScrollBars = ScrollBars.Vertical;
            txtDescription.Size = new Size(410, 80);
            txtDescription.TabIndex = 13;
            // 
            // labelDescription
            // 
            labelDescription.AutoSize = true;
            labelDescription.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelDescription.Location = new Point(10, 248);
            labelDescription.Name = "labelDescription";
            labelDescription.Size = new Size(76, 15);
            labelDescription.TabIndex = 12;
            labelDescription.Text = "Description:";
            // 
            // txtCredits
            // 
            txtCredits.BackColor = Color.White;
            txtCredits.Location = new Point(120, 345);
            txtCredits.Multiline = true;
            txtCredits.Name = "txtCredits";
            txtCredits.ReadOnly = true;
            txtCredits.ScrollBars = ScrollBars.Vertical;
            txtCredits.Size = new Size(410, 100);
            txtCredits.TabIndex = 15;
            // 
            // labelCredits
            // 
            labelCredits.AutoSize = true;
            labelCredits.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelCredits.Location = new Point(10, 348);
            labelCredits.Name = "labelCredits";
            labelCredits.Size = new Size(51, 15);
            labelCredits.TabIndex = 14;
            labelCredits.Text = "Credits:";
            // 
            // btnSearchComicVine
            // 
            btnSearchComicVine.Location = new Point(12, 518);
            btnSearchComicVine.Name = "btnSearchComicVine";
            btnSearchComicVine.Size = new Size(150, 33);
            btnSearchComicVine.TabIndex = 2;
            btnSearchComicVine.Text = "Search ComicVine";
            btnSearchComicVine.UseVisualStyleBackColor = true;
            btnSearchComicVine.Click += btnSearchComicVine_Click;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(698, 518);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(92, 33);
            btnClose.TabIndex = 3;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // MetadataForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(802, 563);
            Controls.Add(btnSearchComicVine);
            Controls.Add(btnClose);
            Controls.Add(tabControl);
            Controls.Add(pictureBoxCover);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "MetadataForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Comic Metadata";
            ((System.ComponentModel.ISupportInitialize)pictureBoxCover).EndInit();
            tabControl.ResumeLayout(false);
            tabBasic.ResumeLayout(false);
            panelMetadata.ResumeLayout(false);
            panelMetadata.PerformLayout();
            tabComicVine.ResumeLayout(false);
            panelComicVine.ResumeLayout(false);
            panelComicVine.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBoxCover;
        private TabControl tabControl;
        private TabPage tabBasic;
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
        private TabPage tabComicVine;
        private Panel panelComicVine;
        private TextBox txtComicVineId;
        private Label labelComicVineId;
        private TextBox txtIssueName;
        private Label labelIssueName;
        private TextBox txtSeriesName;
        private Label labelSeriesName;
        private TextBox txtCoverDate;
        private Label labelCoverDate;
        private TextBox txtWriter;
        private Label labelWriter;
        private TextBox txtArtist;
        private Label labelArtist;
        private TextBox txtDescription;
        private Label labelDescription;
        private TextBox txtCredits;
        private Label labelCredits;
        private Button btnSearchComicVine;
        private Button btnClose;
    }
}
