namespace ComicBookCollector
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private FlowLayoutPanel flowLayoutPanel;
        private Button btnAdd;
        private Button btnImport;
        private Button btnRelink;
        private Button btnOrganize;
        private Button btnCreateArchive;
        private TextBox txtSearch;
        private Button btnSearch;
        private Button btnShowAll;
        private Panel topPanel;
        private Panel filterPanel;
        private Label lblTitle;
        private Label lblFilterPublisher;
        private Label lblFilterYear;
        private Label lblFilterCondition;
        private Label lblZoom;
        private ComboBox cmbFilterPublisher;
        private ComboBox cmbFilterYear;
        private ComboBox cmbFilterCondition;
        private TrackBar trackBarZoom;
        private Button btnApplyFilters;
        private Button btnClearFilters;
        private MenuStrip menuStrip;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem preferencesToolStripMenuItem;
        private ToolStripMenuItem exitToolStripMenuItem;
        private ToolStripMenuItem viewDebugLogToolStripMenuItem;
        private ToolStripMenuItem toolsToolStripMenuItem;
        private ToolStripMenuItem validateComicsToolStripMenuItem;
        private Button btnViewMode;
        private Button btnBackToSeries;
        private Label lblCurrentView;
        private Button btnSelectMode;
        private Button btnBulkEdit;
        private Button btnCancelSelection;
        private Label lblSelectionCount;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            preferencesToolStripMenuItem = new ToolStripMenuItem();
            viewDebugLogToolStripMenuItem = new ToolStripMenuItem();
            exitToolStripMenuItem = new ToolStripMenuItem();
            toolsToolStripMenuItem = new ToolStripMenuItem();
            validateComicsToolStripMenuItem = new ToolStripMenuItem();
            topPanel = new Panel();
            lblTitle = new Label();
            btnImport = new Button();
            btnRelink = new Button();
            btnOrganize = new Button();
            btnCreateArchive = new Button();
            btnAdd = new Button();
            txtSearch = new TextBox();
            btnSearch = new Button();
            btnShowAll = new Button();
            btnViewMode = new Button();
            btnBackToSeries = new Button();
            lblCurrentView = new Label();
            btnSelectMode = new Button();
            btnBulkEdit = new Button();
            btnCancelSelection = new Button();
            lblSelectionCount = new Label();
            filterPanel = new Panel();
            lblFilterPublisher = new Label();
            cmbFilterPublisher = new ComboBox();
            lblFilterYear = new Label();
            cmbFilterYear = new ComboBox();
            lblFilterCondition = new Label();
            cmbFilterCondition = new ComboBox();
            btnApplyFilters = new Button();
            btnClearFilters = new Button();
            lblZoom = new Label();
            trackBarZoom = new TrackBar();
            flowLayoutPanel = new FlowLayoutPanel();
            menuStrip.SuspendLayout();
            topPanel.SuspendLayout();
            filterPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trackBarZoom).BeginInit();
            SuspendLayout();
            // 
            // menuStrip
            // 
            menuStrip.ImageScalingSize = new Size(24, 24);
            menuStrip.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, toolsToolStripMenuItem });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Size = new Size(2018, 33);
            menuStrip.TabIndex = 0;
            menuStrip.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { preferencesToolStripMenuItem, viewDebugLogToolStripMenuItem, exitToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(54, 29);
            fileToolStripMenuItem.Text = "File";
            // 
            // preferencesToolStripMenuItem
            // 
            preferencesToolStripMenuItem.Name = "preferencesToolStripMenuItem";
            preferencesToolStripMenuItem.Size = new Size(201, 34);
            preferencesToolStripMenuItem.Text = "Preferences...";
            preferencesToolStripMenuItem.Click += preferencesToolStripMenuItem_Click;
            // 
            // viewDebugLogToolStripMenuItem
            // 
            viewDebugLogToolStripMenuItem.Name = "viewDebugLogToolStripMenuItem";
            viewDebugLogToolStripMenuItem.Size = new Size(201, 34);
            viewDebugLogToolStripMenuItem.Text = "View Debug Log...";
            viewDebugLogToolStripMenuItem.Click += viewDebugLogToolStripMenuItem_Click;
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(201, 34);
            exitToolStripMenuItem.Text = "Exit";
            exitToolStripMenuItem.Click += (s, e) => Close();
            // 
            // toolsToolStripMenuItem
            // 
            toolsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { validateComicsToolStripMenuItem });
            toolsToolStripMenuItem.Name = "toolsToolStripMenuItem";
            toolsToolStripMenuItem.Size = new Size(69, 29);
            toolsToolStripMenuItem.Text = "Tools";
            // 
            // validateComicsToolStripMenuItem
            // 
            validateComicsToolStripMenuItem.Name = "validateComicsToolStripMenuItem";
            validateComicsToolStripMenuItem.Size = new Size(250, 34);
            validateComicsToolStripMenuItem.Text = "Validate Comic Files...";
            validateComicsToolStripMenuItem.Click += validateComicsToolStripMenuItem_Click;
            // 
            // topPanel
            // 
            topPanel.BackColor = Color.FromArgb(240, 240, 240);
            topPanel.Controls.Add(lblSelectionCount);
            topPanel.Controls.Add(btnCancelSelection);
            topPanel.Controls.Add(btnBulkEdit);
            topPanel.Controls.Add(btnSelectMode);
            topPanel.Controls.Add(lblCurrentView);
            topPanel.Controls.Add(btnBackToSeries);
            topPanel.Controls.Add(btnViewMode);
            topPanel.Controls.Add(lblTitle);
            topPanel.Controls.Add(btnImport);
            topPanel.Controls.Add(btnRelink);
            topPanel.Controls.Add(btnOrganize);
            topPanel.Controls.Add(btnCreateArchive);
            topPanel.Controls.Add(btnAdd);
            topPanel.Controls.Add(txtSearch);
            topPanel.Controls.Add(btnSearch);
            topPanel.Controls.Add(btnShowAll);
            topPanel.Dock = DockStyle.Top;
            topPanel.Location = new Point(0, 33);
            topPanel.Name = "topPanel";
            topPanel.Size = new Size(2018, 80);
            topPanel.TabIndex = 1;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(298, 45);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Comic Collection";
            // 
            // btnImport
            // 
            btnImport.Font = new Font("Segoe UI", 10F);
            btnImport.Location = new Point(790, 20);
            btnImport.Name = "btnImport";
            btnImport.Size = new Size(160, 40);
            btnImport.TabIndex = 2;
            btnImport.Text = "Import CBR/CBZ";
            btnImport.UseVisualStyleBackColor = true;
            btnImport.Click += btnImport_Click;
            // 
            // btnRelink
            // 
            btnRelink.Font = new Font("Segoe UI", 10F);
            btnRelink.Location = new Point(960, 20);
            btnRelink.Name = "btnRelink";
            btnRelink.Size = new Size(130, 40);
            btnRelink.TabIndex = 3;
            btnRelink.Text = "Re-link Files";
            btnRelink.UseVisualStyleBackColor = true;
            btnRelink.Click += btnRelink_Click;
            // 
            // btnOrganize
            // 
            btnOrganize.Font = new Font("Segoe UI", 10F);
            btnOrganize.Location = new Point(1100, 20);
            btnOrganize.Name = "btnOrganize";
            btnOrganize.Size = new Size(150, 40);
            btnOrganize.TabIndex = 4;
            btnOrganize.Text = "Organize Files";
            btnOrganize.UseVisualStyleBackColor = true;
            btnOrganize.Click += btnOrganize_Click;
            // 
            // btnCreateArchive
            // 
            btnCreateArchive.Font = new Font("Segoe UI", 10F);
            btnCreateArchive.Location = new Point(1260, 20);
            btnCreateArchive.Name = "btnCreateArchive";
            btnCreateArchive.Size = new Size(170, 40);
            btnCreateArchive.TabIndex = 5;
            btnCreateArchive.Text = "Create Archive...";
            btnCreateArchive.UseVisualStyleBackColor = true;
            btnCreateArchive.Click += btnCreateArchive_Click;
            // 
            // btnAdd
            // 
            btnAdd.Font = new Font("Segoe UI", 10F);
            btnAdd.Location = new Point(350, 20);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(150, 40);
            btnAdd.TabIndex = 1;
            btnAdd.Text = "Add Comic";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 10F);
            txtSearch.Location = new Point(1180, 23);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search by title or publisher...";
            txtSearch.Size = new Size(300, 34);
            txtSearch.TabIndex = 5;
            // 
            // btnSearch
            // 
            btnSearch.Font = new Font("Segoe UI", 10F);
            btnSearch.Location = new Point(1490, 20);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(100, 40);
            btnSearch.TabIndex = 6;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnShowAll
            // 
            btnShowAll.Font = new Font("Segoe UI", 10F);
            btnShowAll.Location = new Point(1600, 20);
            btnShowAll.Name = "btnShowAll";
            btnShowAll.Size = new Size(100, 40);
            btnShowAll.TabIndex = 7;
            btnShowAll.Text = "Show All";
            btnShowAll.UseVisualStyleBackColor = true;
            btnShowAll.Click += btnShowAll_Click;
            // 
            // btnViewMode
            // 
            btnViewMode.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnViewMode.Location = new Point(1720, 20);
            btnViewMode.Name = "btnViewMode";
            btnViewMode.Size = new Size(150, 40);
            btnViewMode.TabIndex = 8;
            btnViewMode.Text = "View: All Comics";
            btnViewMode.UseVisualStyleBackColor = true;
            btnViewMode.Click += btnViewMode_Click;
            // 
            // btnBackToSeries
            // 
            btnBackToSeries.Font = new Font("Segoe UI", 10F);
            btnBackToSeries.Location = new Point(1880, 20);
            btnBackToSeries.Name = "btnBackToSeries";
            btnBackToSeries.Size = new Size(130, 40);
            btnBackToSeries.TabIndex = 9;
            btnBackToSeries.Text = "← Back to Series";
            btnBackToSeries.UseVisualStyleBackColor = true;
            btnBackToSeries.Visible = false;
            btnBackToSeries.Click += btnBackToSeries_Click;
            // 
            // lblCurrentView
            // 
            lblCurrentView.AutoSize = true;
            lblCurrentView.Font = new Font("Segoe UI", 10F, FontStyle.Italic);
            lblCurrentView.ForeColor = Color.DarkSlateGray;
            lblCurrentView.Location = new Point(1720, 65);
            lblCurrentView.Name = "lblCurrentView";
            lblCurrentView.Size = new Size(0, 28);
            lblCurrentView.TabIndex = 10;
            // 
            // btnSelectMode
            // 
            btnSelectMode.Font = new Font("Segoe UI", 10F);
            btnSelectMode.Location = new Point(350, 20);
            btnSelectMode.Name = "btnSelectMode";
            btnSelectMode.Size = new Size(150, 40);
            btnSelectMode.TabIndex = 11;
            btnSelectMode.Text = "Select Comics";
            btnSelectMode.UseVisualStyleBackColor = true;
            btnSelectMode.Click += btnSelectMode_Click;
            // 
            // btnBulkEdit
            // 
            btnBulkEdit.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnBulkEdit.Location = new Point(510, 20);
            btnBulkEdit.Name = "btnBulkEdit";
            btnBulkEdit.Size = new Size(150, 40);
            btnBulkEdit.TabIndex = 12;
            btnBulkEdit.Text = "Bulk Edit...";
            btnBulkEdit.UseVisualStyleBackColor = true;
            btnBulkEdit.Visible = false;
            btnBulkEdit.Click += btnBulkEdit_Click;
            // 
            // btnCancelSelection
            // 
            btnCancelSelection.Font = new Font("Segoe UI", 10F);
            btnCancelSelection.Location = new Point(670, 20);
            btnCancelSelection.Name = "btnCancelSelection";
            btnCancelSelection.Size = new Size(110, 40);
            btnCancelSelection.TabIndex = 13;
            btnCancelSelection.Text = "Cancel";
            btnCancelSelection.UseVisualStyleBackColor = true;
            btnCancelSelection.Visible = false;
            btnCancelSelection.Click += btnCancelSelection_Click;
            // 
            // lblSelectionCount
            // 
            lblSelectionCount.AutoSize = true;
            lblSelectionCount.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSelectionCount.ForeColor = Color.DarkBlue;
            lblSelectionCount.Location = new Point(350, 65);
            lblSelectionCount.Name = "lblSelectionCount";
            lblSelectionCount.Size = new Size(0, 28);
            lblSelectionCount.TabIndex = 14;
            lblSelectionCount.Visible = false;
            // 
            // filterPanel
            // 
            filterPanel.BackColor = Color.FromArgb(250, 250, 250);
            filterPanel.BorderStyle = BorderStyle.FixedSingle;
            filterPanel.Controls.Add(lblFilterPublisher);
            filterPanel.Controls.Add(cmbFilterPublisher);
            filterPanel.Controls.Add(lblFilterYear);
            filterPanel.Controls.Add(cmbFilterYear);
            filterPanel.Controls.Add(lblFilterCondition);
            filterPanel.Controls.Add(cmbFilterCondition);
            filterPanel.Controls.Add(btnApplyFilters);
            filterPanel.Controls.Add(btnClearFilters);
            filterPanel.Controls.Add(lblZoom);
            filterPanel.Controls.Add(trackBarZoom);
            filterPanel.Dock = DockStyle.Top;
            filterPanel.Location = new Point(0, 113);
            filterPanel.Name = "filterPanel";
            filterPanel.Size = new Size(2018, 60);
            filterPanel.TabIndex = 3;
            // 
            // lblFilterPublisher
            // 
            lblFilterPublisher.AutoSize = true;
            lblFilterPublisher.Location = new Point(20, 18);
            lblFilterPublisher.Name = "lblFilterPublisher";
            lblFilterPublisher.Size = new Size(85, 25);
            lblFilterPublisher.TabIndex = 0;
            lblFilterPublisher.Text = "Publisher:";
            // 
            // cmbFilterPublisher
            // 
            cmbFilterPublisher.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilterPublisher.FormattingEnabled = true;
            cmbFilterPublisher.Location = new Point(110, 15);
            cmbFilterPublisher.Name = "cmbFilterPublisher";
            cmbFilterPublisher.Size = new Size(200, 33);
            cmbFilterPublisher.TabIndex = 1;
            // 
            // lblFilterYear
            // 
            lblFilterYear.AutoSize = true;
            lblFilterYear.Location = new Point(330, 18);
            lblFilterYear.Name = "lblFilterYear";
            lblFilterYear.Size = new Size(47, 25);
            lblFilterYear.TabIndex = 2;
            lblFilterYear.Text = "Year:";
            // 
            // cmbFilterYear
            // 
            cmbFilterYear.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilterYear.FormattingEnabled = true;
            cmbFilterYear.Location = new Point(380, 15);
            cmbFilterYear.Name = "cmbFilterYear";
            cmbFilterYear.Size = new Size(120, 33);
            cmbFilterYear.TabIndex = 3;
            // 
            // lblFilterCondition
            // 
            lblFilterCondition.AutoSize = true;
            lblFilterCondition.Location = new Point(520, 18);
            lblFilterCondition.Name = "lblFilterCondition";
            lblFilterCondition.Size = new Size(90, 25);
            lblFilterCondition.TabIndex = 4;
            lblFilterCondition.Text = "Condition:";
            // 
            // cmbFilterCondition
            // 
            cmbFilterCondition.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilterCondition.FormattingEnabled = true;
            cmbFilterCondition.Location = new Point(615, 15);
            cmbFilterCondition.Name = "cmbFilterCondition";
            cmbFilterCondition.Size = new Size(150, 33);
            cmbFilterCondition.TabIndex = 5;
            // 
            // btnApplyFilters
            // 
            btnApplyFilters.Location = new Point(790, 13);
            btnApplyFilters.Name = "btnApplyFilters";
            btnApplyFilters.Size = new Size(120, 35);
            btnApplyFilters.TabIndex = 6;
            btnApplyFilters.Text = "Apply Filters";
            btnApplyFilters.UseVisualStyleBackColor = true;
            btnApplyFilters.Click += btnApplyFilters_Click;
            // 
            // btnClearFilters
            // 
            btnClearFilters.Location = new Point(920, 13);
            btnClearFilters.Name = "btnClearFilters";
            btnClearFilters.Size = new Size(120, 35);
            btnClearFilters.TabIndex = 7;
            btnClearFilters.Text = "Clear Filters";
            btnClearFilters.UseVisualStyleBackColor = true;
            btnClearFilters.Click += btnClearFilters_Click;
            // 
            // lblZoom
            // 
            lblZoom.AutoSize = true;
            lblZoom.Location = new Point(1070, 18);
            lblZoom.Name = "lblZoom";
            lblZoom.Size = new Size(58, 25);
            lblZoom.TabIndex = 8;
            lblZoom.Text = "Zoom:";
            // 
            // trackBarZoom
            // 
            trackBarZoom.Location = new Point(1135, 13);
            trackBarZoom.Maximum = 300;
            trackBarZoom.Minimum = 50;
            trackBarZoom.Name = "trackBarZoom";
            trackBarZoom.Size = new Size(200, 69);
            trackBarZoom.TabIndex = 9;
            trackBarZoom.TickFrequency = 25;
            trackBarZoom.Value = 100;
            trackBarZoom.Scroll += trackBarZoom_Scroll;
            // 
            // flowLayoutPanel
            // 
            flowLayoutPanel.AutoScroll = true;
            flowLayoutPanel.BackColor = Color.White;
            flowLayoutPanel.Dock = DockStyle.Fill;
            flowLayoutPanel.Location = new Point(0, 173);
            flowLayoutPanel.Name = "flowLayoutPanel";
            flowLayoutPanel.Padding = new Padding(20);
            flowLayoutPanel.Size = new Size(2018, 937);
            flowLayoutPanel.TabIndex = 4;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(2018, 1110);
            Controls.Add(flowLayoutPanel);
            Controls.Add(filterPanel);
            Controls.Add(topPanel);
            Controls.Add(menuStrip);
            MainMenuStrip = menuStrip;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Comic Book Collector";
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            topPanel.ResumeLayout(false);
            topPanel.PerformLayout();
            filterPanel.ResumeLayout(false);
            filterPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trackBarZoom).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
