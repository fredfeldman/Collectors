namespace ComicBookCollector
{
    partial class ValidationResultsForm
    {
        private System.ComponentModel.IContainer components = null;
        private ListView listViewResults;
        private ColumnHeader colStatus;
        private ColumnHeader colTitle;
        private ColumnHeader colIssue;
        private ColumnHeader colSummary;
        private ColumnHeader colImages;
        private ColumnHeader colSize;
        private TextBox txtDetails;
        private Label lblSummary;
        private Button btnExport;
        private Button btnClose;
        private Button btnShowProblems;
        private Button btnShowAll;
        private SplitContainer splitContainer;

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
            splitContainer = new SplitContainer();
            listViewResults = new ListView();
            colStatus = new ColumnHeader();
            colTitle = new ColumnHeader();
            colIssue = new ColumnHeader();
            colSummary = new ColumnHeader();
            colImages = new ColumnHeader();
            colSize = new ColumnHeader();
            txtDetails = new TextBox();
            lblSummary = new Label();
            btnExport = new Button();
            btnClose = new Button();
            btnShowProblems = new Button();
            btnShowAll = new Button();
            
            ((System.ComponentModel.ISupportInitialize)splitContainer).BeginInit();
            splitContainer.Panel1.SuspendLayout();
            splitContainer.Panel2.SuspendLayout();
            splitContainer.SuspendLayout();
            SuspendLayout();

            // splitContainer
            splitContainer.Dock = DockStyle.Fill;
            splitContainer.Location = new Point(0, 50);
            splitContainer.Name = "splitContainer";
            splitContainer.Orientation = Orientation.Horizontal;
            splitContainer.Size = new Size(1000, 550);
            splitContainer.SplitterDistance = 300;
            splitContainer.TabIndex = 0;

            // listViewResults
            listViewResults.Columns.AddRange(new ColumnHeader[] { colStatus, colTitle, colIssue, colSummary, colImages, colSize });
            listViewResults.Dock = DockStyle.Fill;
            listViewResults.FullRowSelect = true;
            listViewResults.GridLines = true;
            listViewResults.Location = new Point(0, 0);
            listViewResults.Name = "listViewResults";
            listViewResults.Size = new Size(1000, 300);
            listViewResults.TabIndex = 0;
            listViewResults.UseCompatibleStateImageBehavior = false;
            listViewResults.View = View.Details;
            listViewResults.SelectedIndexChanged += listViewResults_SelectedIndexChanged;

            // colStatus
            colStatus.Text = "";
            colStatus.Width = 30;

            // colTitle
            colTitle.Text = "Title";
            colTitle.Width = 300;

            // colIssue
            colIssue.Text = "Issue #";
            colIssue.Width = 70;

            // colSummary
            colSummary.Text = "Status";
            colSummary.Width = 200;

            // colImages
            colImages.Text = "Images";
            colImages.Width = 80;

            // colSize
            colSize.Text = "File Size";
            colSize.Width = 100;

            // txtDetails
            txtDetails.Dock = DockStyle.Fill;
            txtDetails.Font = new Font("Consolas", 9F);
            txtDetails.Location = new Point(0, 0);
            txtDetails.Multiline = true;
            txtDetails.Name = "txtDetails";
            txtDetails.ReadOnly = true;
            txtDetails.ScrollBars = ScrollBars.Both;
            txtDetails.Size = new Size(1000, 246);
            txtDetails.TabIndex = 0;
            txtDetails.WordWrap = false;

            // lblSummary
            lblSummary.Dock = DockStyle.Top;
            lblSummary.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSummary.Location = new Point(0, 0);
            lblSummary.Name = "lblSummary";
            lblSummary.Padding = new Padding(10, 10, 10, 5);
            lblSummary.Size = new Size(1000, 35);
            lblSummary.TabIndex = 1;
            lblSummary.Text = "Summary";

            // btnExport
            btnExport.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnExport.Location = new Point(780, 10);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(100, 30);
            btnExport.TabIndex = 2;
            btnExport.Text = "Export Report";
            btnExport.UseVisualStyleBackColor = true;
            btnExport.Click += btnExport_Click;

            // btnClose
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.Location = new Point(890, 10);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(100, 30);
            btnClose.TabIndex = 3;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;

            // btnShowProblems
            btnShowProblems.Location = new Point(10, 10);
            btnShowProblems.Name = "btnShowProblems";
            btnShowProblems.Size = new Size(120, 30);
            btnShowProblems.TabIndex = 4;
            btnShowProblems.Text = "Show Problems";
            btnShowProblems.UseVisualStyleBackColor = true;
            btnShowProblems.Click += btnShowProblems_Click;

            // btnShowAll
            btnShowAll.Location = new Point(140, 10);
            btnShowAll.Name = "btnShowAll";
            btnShowAll.Size = new Size(120, 30);
            btnShowAll.TabIndex = 5;
            btnShowAll.Text = "Show All";
            btnShowAll.UseVisualStyleBackColor = true;
            btnShowAll.Click += btnShowAll_Click;

            // ValidationResultsForm
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 600);
            Controls.Add(splitContainer);
            Controls.Add(lblSummary);
            Controls.Add(btnExport);
            Controls.Add(btnClose);
            Controls.Add(btnShowProblems);
            Controls.Add(btnShowAll);
            Name = "ValidationResultsForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Comic Collection Validation Results";
            
            splitContainer.Panel1.ResumeLayout(false);
            splitContainer.Panel2.ResumeLayout(false);
            splitContainer.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer).EndInit();
            splitContainer.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
