namespace MagazineCollector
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
        private TextBox txtSearch;
        private Button btnSearch;
        private Button btnShowAll;
        private Panel topPanel;
        private Panel filterPanel;
        private Label lblTitle;
        private Label lblFilterPublisher;
        private Label lblFilterYear;
        private Label lblFilterCategory;
        private Label lblZoom;
        private ComboBox cmbFilterPublisher;
        private ComboBox cmbFilterYear;
        private ComboBox cmbFilterCategory;
        private TrackBar trackBarZoom;
        private MenuStrip menuStrip;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem preferencesToolStripMenuItem;
        private ToolStripMenuItem smartImportToolStripMenuItem;
        private ToolStripMenuItem exitToolStripMenuItem;
        private ToolStripMenuItem toolsToolStripMenuItem;
        private ToolStripMenuItem extractCoversToolStripMenuItem;
        private Button btnViewMode;
        private Button btnBackToTitles;
        private Label lblCurrentView;
        private Button btnSelectMode;
        private Button btnBulkEdit;
        private Button btnCancelSelection;
        private Label lblSelectionCount;

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            menuStrip = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            preferencesToolStripMenuItem = new ToolStripMenuItem();
            smartImportToolStripMenuItem = new ToolStripMenuItem();
            exitToolStripMenuItem = new ToolStripMenuItem();
            toolsToolStripMenuItem = new ToolStripMenuItem();
            extractCoversToolStripMenuItem = new ToolStripMenuItem();
            topPanel = new Panel();
            lblTitle = new Label();
            btnImport = new Button();
            btnAdd = new Button();
            txtSearch = new TextBox();
            btnSearch = new Button();
            btnShowAll = new Button();
            btnViewMode = new Button();
            btnBackToTitles = new Button();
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
            lblFilterCategory = new Label();
            cmbFilterCategory = new ComboBox();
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
            menuStrip.Size = new Size(1600, 33);
            menuStrip.TabIndex = 0;
            menuStrip.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { smartImportToolStripMenuItem, preferencesToolStripMenuItem, exitToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(54, 29);
            fileToolStripMenuItem.Text = "File";
            // 
            // smartImportToolStripMenuItem
            // 
            smartImportToolStripMenuItem.Name = "smartImportToolStripMenuItem";
            smartImportToolStripMenuItem.Size = new Size(201, 34);
            smartImportToolStripMenuItem.Text = "Smart Import...";
            smartImportToolStripMenuItem.Click += smartImportToolStripMenuItem_Click;
            // 
            // preferencesToolStripMenuItem
            // 
            preferencesToolStripMenuItem.Name = "preferencesToolStripMenuItem";
            preferencesToolStripMenuItem.Size = new Size(201, 34);
            preferencesToolStripMenuItem.Text = "Preferences...";
            preferencesToolStripMenuItem.Click += btnPreferences_Click;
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
            toolsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { extractCoversToolStripMenuItem });
            toolsToolStripMenuItem.Name = "toolsToolStripMenuItem";
            toolsToolStripMenuItem.Size = new Size(69, 29);
            toolsToolStripMenuItem.Text = "Tools";
            // 
            // extractCoversToolStripMenuItem
            // 
            extractCoversToolStripMenuItem.Name = "extractCoversToolStripMenuItem";
            extractCoversToolStripMenuItem.Size = new Size(280, 34);
            extractCoversToolStripMenuItem.Text = "Extract Missing Covers...";
            extractCoversToolStripMenuItem.Click += extractCoversToolStripMenuItem_Click;
            // 
            // topPanel
            // 
            topPanel.BackColor = Color.FromArgb(240, 240, 240);
            topPanel.Controls.Add(lblSelectionCount);
            topPanel.Controls.Add(btnCancelSelection);
            topPanel.Controls.Add(btnBulkEdit);
            topPanel.Controls.Add(btnSelectMode);
            topPanel.Controls.Add(lblCurrentView);
            topPanel.Controls.Add(btnBackToTitles);
            topPanel.Controls.Add(btnViewMode);
            topPanel.Controls.Add(lblTitle);
            topPanel.Controls.Add(btnImport);
            topPanel.Controls.Add(btnAdd);
            topPanel.Controls.Add(txtSearch);
            topPanel.Controls.Add(btnSearch);
            topPanel.Controls.Add(btnShowAll);
            topPanel.Dock = DockStyle.Top;
            topPanel.Location = new Point(0, 33);
            topPanel.Name = "topPanel";
            topPanel.Size = new Size(1600, 80);
            topPanel.TabIndex = 1;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(310, 45);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Magazine Collection";
            // 
            // btnImport
            // 
            btnImport.Font = new Font("Segoe UI", 10F);
            btnImport.Location = new Point(650, 20);
            btnImport.Name = "btnImport";
            btnImport.Size = new Size(140, 40);
            btnImport.TabIndex = 2;
            btnImport.Text = "Import PDFs";
            btnImport.UseVisualStyleBackColor = true;
            btnImport.Click += btnImport_Click;
            // 
            // btnAdd
            // 
            btnAdd.Font = new Font("Segoe UI", 10F);
            btnAdd.Location = new Point(350, 20);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(150, 40);
            btnAdd.TabIndex = 1;
            btnAdd.Text = "Add Magazine";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 10F);
            txtSearch.Location = new Point(810, 23);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search by title, publisher, keywords...";
            txtSearch.Size = new Size(300, 34);
            txtSearch.TabIndex = 3;
            // 
            // btnSearch
            // 
            btnSearch.Font = new Font("Segoe UI", 10F);
            btnSearch.Location = new Point(1120, 20);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(100, 40);
            btnSearch.TabIndex = 4;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnShowAll
            // 
            btnShowAll.Font = new Font("Segoe UI", 10F);
            btnShowAll.Location = new Point(1230, 20);
            btnShowAll.Name = "btnShowAll";
            btnShowAll.Size = new Size(100, 40);
            btnShowAll.TabIndex = 5;
            btnShowAll.Text = "Show All";
            btnShowAll.UseVisualStyleBackColor = true;
            btnShowAll.Click += btnShowAll_Click;
            // 
            // btnViewMode
            // 
            btnViewMode.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnViewMode.Location = new Point(1350, 20);
            btnViewMode.Name = "btnViewMode";
            btnViewMode.Size = new Size(200, 40);
            btnViewMode.TabIndex = 6;
            btnViewMode.Text = "View: All Magazines";
            btnViewMode.UseVisualStyleBackColor = true;
            btnViewMode.Click += btnViewMode_Click;
            // 
            // btnBackToTitles
            // 
            btnBackToTitles.Font = new Font("Segoe UI", 10F);
            btnBackToTitles.Location = new Point(520, 20);
            btnBackToTitles.Name = "btnBackToTitles";
            btnBackToTitles.Size = new Size(120, 40);
            btnBackToTitles.TabIndex = 7;
            btnBackToTitles.Text = "← Back";
            btnBackToTitles.UseVisualStyleBackColor = true;
            btnBackToTitles.Visible = false;
            btnBackToTitles.Click += btnBackToTitles_Click;
            // 
            // lblCurrentView
            // 
            lblCurrentView.AutoSize = true;
            lblCurrentView.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblCurrentView.Location = new Point(350, 55);
            lblCurrentView.Name = "lblCurrentView";
            lblCurrentView.Size = new Size(0, 20);
            lblCurrentView.TabIndex = 8;
            // 
            // btnSelectMode
            // 
            btnSelectMode.Font = new Font("Segoe UI", 10F);
            btnSelectMode.Location = new Point(520, 20);
            btnSelectMode.Name = "btnSelectMode";
            btnSelectMode.Size = new Size(120, 40);
            btnSelectMode.TabIndex = 9;
            btnSelectMode.Text = "Select";
            btnSelectMode.UseVisualStyleBackColor = true;
            btnSelectMode.Click += btnSelectMode_Click;
            // 
            // btnBulkEdit
            // 
            btnBulkEdit.Enabled = false;
            btnBulkEdit.Font = new Font("Segoe UI", 10F);
            btnBulkEdit.Location = new Point(520, 20);
            btnBulkEdit.Name = "btnBulkEdit";
            btnBulkEdit.Size = new Size(120, 40);
            btnBulkEdit.TabIndex = 10;
            btnBulkEdit.Text = "Bulk Edit";
            btnBulkEdit.UseVisualStyleBackColor = true;
            btnBulkEdit.Visible = false;
            btnBulkEdit.Click += btnBulkEdit_Click;
            // 
            // btnCancelSelection
            // 
            btnCancelSelection.Font = new Font("Segoe UI", 10F);
            btnCancelSelection.Location = new Point(650, 20);
            btnCancelSelection.Name = "btnCancelSelection";
            btnCancelSelection.Size = new Size(100, 40);
            btnCancelSelection.TabIndex = 11;
            btnCancelSelection.Text = "Cancel";
            btnCancelSelection.UseVisualStyleBackColor = true;
            btnCancelSelection.Visible = false;
            btnCancelSelection.Click += btnCancelSelection_Click;
            // 
            // lblSelectionCount
            // 
            lblSelectionCount.AutoSize = true;
            lblSelectionCount.Font = new Font("Segoe UI", 10F);
            lblSelectionCount.Location = new Point(760, 28);
            lblSelectionCount.Name = "lblSelectionCount";
            lblSelectionCount.Size = new Size(150, 23);
            lblSelectionCount.TabIndex = 12;
            lblSelectionCount.Text = "0 magazines selected";
            lblSelectionCount.Visible = false;
            // 
            // filterPanel
            // 
            filterPanel.BackColor = Color.FromArgb(250, 250, 250);
            filterPanel.Controls.Add(lblFilterPublisher);
            filterPanel.Controls.Add(cmbFilterPublisher);
            filterPanel.Controls.Add(lblFilterYear);
            filterPanel.Controls.Add(cmbFilterYear);
            filterPanel.Controls.Add(lblFilterCategory);
            filterPanel.Controls.Add(cmbFilterCategory);
            filterPanel.Controls.Add(lblZoom);
            filterPanel.Controls.Add(trackBarZoom);
            filterPanel.Dock = DockStyle.Top;
            filterPanel.Location = new Point(0, 113);
            filterPanel.Name = "filterPanel";
            filterPanel.Size = new Size(1600, 60);
            filterPanel.TabIndex = 2;
            // 
            // lblFilterPublisher
            // 
            lblFilterPublisher.AutoSize = true;
            lblFilterPublisher.Font = new Font("Segoe UI", 9F);
            lblFilterPublisher.Location = new Point(20, 18);
            lblFilterPublisher.Name = "lblFilterPublisher";
            lblFilterPublisher.Size = new Size(79, 20);
            lblFilterPublisher.TabIndex = 0;
            lblFilterPublisher.Text = "Publisher:";
            // 
            // cmbFilterPublisher
            // 
            cmbFilterPublisher.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilterPublisher.Font = new Font("Segoe UI", 9F);
            cmbFilterPublisher.FormattingEnabled = true;
            cmbFilterPublisher.Location = new Point(105, 15);
            cmbFilterPublisher.Name = "cmbFilterPublisher";
            cmbFilterPublisher.Size = new Size(200, 28);
            cmbFilterPublisher.TabIndex = 1;
            // 
            // lblFilterYear
            // 
            lblFilterYear.AutoSize = true;
            lblFilterYear.Font = new Font("Segoe UI", 9F);
            lblFilterYear.Location = new Point(320, 18);
            lblFilterYear.Name = "lblFilterYear";
            lblFilterYear.Size = new Size(42, 20);
            lblFilterYear.TabIndex = 2;
            lblFilterYear.Text = "Year:";
            // 
            // cmbFilterYear
            // 
            cmbFilterYear.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilterYear.Font = new Font("Segoe UI", 9F);
            cmbFilterYear.FormattingEnabled = true;
            cmbFilterYear.Location = new Point(368, 15);
            cmbFilterYear.Name = "cmbFilterYear";
            cmbFilterYear.Size = new Size(120, 28);
            cmbFilterYear.TabIndex = 3;
            // 
            // lblFilterCategory
            // 
            lblFilterCategory.AutoSize = true;
            lblFilterCategory.Font = new Font("Segoe UI", 9F);
            lblFilterCategory.Location = new Point(505, 18);
            lblFilterCategory.Name = "lblFilterCategory";
            lblFilterCategory.Size = new Size(76, 20);
            lblFilterCategory.TabIndex = 4;
            lblFilterCategory.Text = "Category:";
            // 
            // cmbFilterCategory
            // 
            cmbFilterCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilterCategory.Font = new Font("Segoe UI", 9F);
            cmbFilterCategory.FormattingEnabled = true;
            cmbFilterCategory.Location = new Point(587, 15);
            cmbFilterCategory.Name = "cmbFilterCategory";
            cmbFilterCategory.Size = new Size(200, 28);
            cmbFilterCategory.TabIndex = 5;
            // 
            // lblZoom
            // 
            lblZoom.AutoSize = true;
            lblZoom.Font = new Font("Segoe UI", 9F);
            lblZoom.Location = new Point(1300, 18);
            lblZoom.Name = "lblZoom";
            lblZoom.Size = new Size(88, 20);
            lblZoom.TabIndex = 6;
            lblZoom.Text = "Zoom: 100%";
            // 
            // trackBarZoom
            // 
            trackBarZoom.Location = new Point(1394, 10);
            trackBarZoom.Maximum = 200;
            trackBarZoom.Minimum = 50;
            trackBarZoom.Name = "trackBarZoom";
            trackBarZoom.Size = new Size(190, 69);
            trackBarZoom.TabIndex = 7;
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
            flowLayoutPanel.Padding = new Padding(10);
            flowLayoutPanel.Size = new Size(1600, 627);
            flowLayoutPanel.TabIndex = 3;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1600, 800);
            Controls.Add(flowLayoutPanel);
            Controls.Add(filterPanel);
            Controls.Add(topPanel);
            Controls.Add(menuStrip);
            MainMenuStrip = menuStrip;
            Name = "Form1";
            Text = "Magazine Collector";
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
