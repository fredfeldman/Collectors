namespace DocumentManager
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private MenuStrip menuStrip;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem smartImportToolStripMenuItem;
        private ToolStripMenuItem preferencesToolStripMenuItem;
        private ToolStripMenuItem exitToolStripMenuItem;
        private ToolStripMenuItem toolsToolStripMenuItem;
        private ToolStripMenuItem categoryManagerToolStripMenuItem;
        private FlowLayoutPanel flowLayoutPanel;
        private Button btnAdd;
        private Button btnImport;
        private TextBox txtSearch;
        private Button btnSearch;
        private Button btnShowAll;
        private Panel topPanel;
        private Panel filterPanel;
        private Label lblTitle;
        private Label lblFilterCategory;
        private Label lblFilterYear;
        private Label lblZoom;
        private ComboBox cmbFilterCategory;
        private ComboBox cmbFilterYear;
        private TrackBar trackBarZoom;
        private TabControl tabControl;
        private TabPage tabDocuments;
        private TabPage tabFolders;
        private SplitContainer splitContainer;
        private TreeView treeViewFolders;
        private ListView listViewDetails;
        private ContextMenuStrip treeViewContextMenu;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel statusLabel;
        private ToolStripStatusLabel versionLabel;

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            menuStrip = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            smartImportToolStripMenuItem = new ToolStripMenuItem();
            preferencesToolStripMenuItem = new ToolStripMenuItem();
            exitToolStripMenuItem = new ToolStripMenuItem();
            toolsToolStripMenuItem = new ToolStripMenuItem();
            categoryManagerToolStripMenuItem = new ToolStripMenuItem();
            topPanel = new Panel();
            lblTitle = new Label();
            btnImport = new Button();
            btnAdd = new Button();
            txtSearch = new TextBox();
            btnSearch = new Button();
            btnShowAll = new Button();
            filterPanel = new Panel();
            lblFilterCategory = new Label();
            cmbFilterCategory = new ComboBox();
            lblFilterYear = new Label();
            cmbFilterYear = new ComboBox();
            lblZoom = new Label();
            trackBarZoom = new TrackBar();
            tabControl = new TabControl();
            tabDocuments = new TabPage();
            flowLayoutPanel = new FlowLayoutPanel();
            tabFolders = new TabPage();
            splitContainer = new SplitContainer();
            treeViewFolders = new TreeView();
            listViewDetails = new ListView();
            statusStrip = new StatusStrip();
            statusLabel = new ToolStripStatusLabel();
            versionLabel = new ToolStripStatusLabel();
            menuStrip.SuspendLayout();
            topPanel.SuspendLayout();
            filterPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trackBarZoom).BeginInit();
            tabControl.SuspendLayout();
            tabDocuments.SuspendLayout();
            tabFolders.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer).BeginInit();
            splitContainer.Panel1.SuspendLayout();
            splitContainer.Panel2.SuspendLayout();
            splitContainer.SuspendLayout();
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
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
            // 
            // toolsToolStripMenuItem
            // 
            toolsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { categoryManagerToolStripMenuItem });
            toolsToolStripMenuItem.Name = "toolsToolStripMenuItem";
            toolsToolStripMenuItem.Size = new Size(69, 29);
            toolsToolStripMenuItem.Text = "Tools";
            // 
            // categoryManagerToolStripMenuItem
            // 
            categoryManagerToolStripMenuItem.Name = "categoryManagerToolStripMenuItem";
            categoryManagerToolStripMenuItem.Size = new Size(245, 34);
            categoryManagerToolStripMenuItem.Text = "Category Manager...";
            categoryManagerToolStripMenuItem.Click += categoryManagerToolStripMenuItem_Click;
            // 
            // topPanel
            // 
            topPanel.BackColor = Color.FromArgb(240, 240, 240);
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
            lblTitle.Size = new Size(290, 45);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Document Manager";
            // 
            // btnAdd
            // 
            btnAdd.Font = new Font("Segoe UI", 10F);
            btnAdd.Location = new Point(350, 20);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(150, 40);
            btnAdd.TabIndex = 1;
            btnAdd.Text = "Add Document";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnImport
            // 
            btnImport.Font = new Font("Segoe UI", 10F);
            btnImport.Location = new Point(520, 20);
            btnImport.Name = "btnImport";
            btnImport.Size = new Size(140, 40);
            btnImport.TabIndex = 2;
            btnImport.Text = "Scan Documents";
            btnImport.UseVisualStyleBackColor = true;
            btnImport.Click += btnImport_Click;
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 10F);
            txtSearch.Location = new Point(680, 23);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search by title, author, tags...";
            txtSearch.Size = new Size(300, 34);
            txtSearch.TabIndex = 3;
            // 
            // btnSearch
            // 
            btnSearch.Font = new Font("Segoe UI", 10F);
            btnSearch.Location = new Point(990, 20);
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
            btnShowAll.Location = new Point(1100, 20);
            btnShowAll.Name = "btnShowAll";
            btnShowAll.Size = new Size(100, 40);
            btnShowAll.TabIndex = 5;
            btnShowAll.Text = "Show All";
            btnShowAll.UseVisualStyleBackColor = true;
            btnShowAll.Click += btnShowAll_Click;
            // 
            // filterPanel
            // 
            filterPanel.BackColor = Color.FromArgb(250, 250, 250);
            filterPanel.Controls.Add(lblFilterCategory);
            filterPanel.Controls.Add(cmbFilterCategory);
            filterPanel.Controls.Add(lblFilterYear);
            filterPanel.Controls.Add(cmbFilterYear);
            filterPanel.Controls.Add(lblZoom);
            filterPanel.Controls.Add(trackBarZoom);
            filterPanel.Dock = DockStyle.Top;
            filterPanel.Location = new Point(0, 80);
            filterPanel.Name = "filterPanel";
            filterPanel.Size = new Size(1600, 60);
            filterPanel.TabIndex = 1;
            // 
            // lblFilterCategory
            // 
            lblFilterCategory.AutoSize = true;
            lblFilterCategory.Font = new Font("Segoe UI", 9F);
            lblFilterCategory.Location = new Point(20, 18);
            lblFilterCategory.Name = "lblFilterCategory";
            lblFilterCategory.Size = new Size(76, 20);
            lblFilterCategory.TabIndex = 0;
            lblFilterCategory.Text = "Category:";
            // 
            // cmbFilterCategory
            // 
            cmbFilterCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilterCategory.Font = new Font("Segoe UI", 9F);
            cmbFilterCategory.FormattingEnabled = true;
            cmbFilterCategory.Location = new Point(102, 15);
            cmbFilterCategory.Name = "cmbFilterCategory";
            cmbFilterCategory.Size = new Size(200, 28);
            cmbFilterCategory.TabIndex = 1;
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
            // lblZoom
            // 
            lblZoom.AutoSize = true;
            lblZoom.Font = new Font("Segoe UI", 9F);
            lblZoom.Location = new Point(1300, 18);
            lblZoom.Name = "lblZoom";
            lblZoom.Size = new Size(88, 20);
            lblZoom.TabIndex = 4;
            lblZoom.Text = "Zoom: 100%";
            // 
            // trackBarZoom
            // 
            trackBarZoom.Location = new Point(1394, 10);
            trackBarZoom.Maximum = 200;
            trackBarZoom.Minimum = 50;
            trackBarZoom.Name = "trackBarZoom";
            trackBarZoom.Size = new Size(190, 69);
            trackBarZoom.TabIndex = 5;
            trackBarZoom.TickFrequency = 25;
            trackBarZoom.Value = 100;
            trackBarZoom.Scroll += trackBarZoom_Scroll;
            // 
            // tabControl
            // 
            tabControl.Controls.Add(tabDocuments);
            tabControl.Controls.Add(tabFolders);
            tabControl.Dock = DockStyle.Fill;
            tabControl.Location = new Point(0, 140);
            tabControl.Name = "tabControl";
            tabControl.SelectedIndex = 0;
            tabControl.Size = new Size(1600, 636);
            tabControl.TabIndex = 2;
            // 
            // tabDocuments
            // 
            tabDocuments.Controls.Add(flowLayoutPanel);
            tabDocuments.Location = new Point(4, 34);
            tabDocuments.Name = "tabDocuments";
            tabDocuments.Padding = new Padding(3);
            tabDocuments.Size = new Size(1592, 622);
            tabDocuments.TabIndex = 0;
            tabDocuments.Text = "Documents";
            tabDocuments.UseVisualStyleBackColor = true;
            // 
            // flowLayoutPanel
            // 
            flowLayoutPanel.AutoScroll = true;
            flowLayoutPanel.BackColor = Color.White;
            flowLayoutPanel.Dock = DockStyle.Fill;
            flowLayoutPanel.Location = new Point(3, 3);
            flowLayoutPanel.Name = "flowLayoutPanel";
            flowLayoutPanel.Padding = new Padding(10);
            flowLayoutPanel.Size = new Size(1586, 616);
            flowLayoutPanel.TabIndex = 0;
            // 
            // tabFolders
            // 
            tabFolders.Controls.Add(splitContainer);
            tabFolders.Location = new Point(4, 34);
            tabFolders.Name = "tabFolders";
            tabFolders.Padding = new Padding(3);
            tabFolders.Size = new Size(1592, 622);
            tabFolders.TabIndex = 1;
            tabFolders.Text = "Folders";
            tabFolders.UseVisualStyleBackColor = true;
            // 
            // splitContainer
            // 
            splitContainer.Dock = DockStyle.Fill;
            splitContainer.Location = new Point(3, 3);
            splitContainer.Name = "splitContainer";
            // 
            // splitContainer.Panel1
            // 
            splitContainer.Panel1.Controls.Add(treeViewFolders);
            // 
            // splitContainer.Panel2
            // 
            splitContainer.Panel2.Controls.Add(listViewDetails);
            splitContainer.Size = new Size(1586, 616);
            splitContainer.SplitterDistance = 400;
            splitContainer.TabIndex = 0;
            // 
            // treeViewFolders
            // 
            treeViewFolders.Dock = DockStyle.Fill;
            treeViewFolders.Location = new Point(0, 0);
            treeViewFolders.Name = "treeViewFolders";
            treeViewFolders.Size = new Size(400, 616);
            treeViewFolders.TabIndex = 0;
            treeViewFolders.AllowDrop = true;
            treeViewFolders.AfterSelect += treeViewFolders_AfterSelect;
            treeViewFolders.MouseDown += treeViewFolders_MouseDown;
            treeViewFolders.DragEnter += treeViewFolders_DragEnter;
            treeViewFolders.DragOver += treeViewFolders_DragOver;
            treeViewFolders.DragDrop += treeViewFolders_DragDrop;
            // 
            // listViewDetails
            // 
            listViewDetails.Dock = DockStyle.Fill;
            listViewDetails.FullRowSelect = true;
            listViewDetails.GridLines = true;
            listViewDetails.Location = new Point(0, 0);
            listViewDetails.Name = "listViewDetails";
            listViewDetails.Size = new Size(1182, 616);
            listViewDetails.TabIndex = 0;
            listViewDetails.UseCompatibleStateImageBehavior = false;
            listViewDetails.View = View.Details;
            listViewDetails.DoubleClick += listViewDetails_DoubleClick;
            // 
            // statusStrip
            // 
            statusStrip.ImageScalingSize = new Size(24, 24);
            statusStrip.Items.AddRange(new ToolStripItem[] { statusLabel, versionLabel });
            statusStrip.Location = new Point(0, 776);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(1600, 26);
            statusStrip.TabIndex = 3;
            statusStrip.Text = "statusStrip1";
            statusStrip.Dock = DockStyle.Bottom;
            // 
            // statusLabel
            // 
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(1535, 19);
            statusLabel.Spring = true;
            statusLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // versionLabel
            // 
            versionLabel.Name = "versionLabel";
            versionLabel.Size = new Size(50, 19);
            versionLabel.Text = "v1.0.0.0";
            versionLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1600, 800);
            Controls.Add(tabControl);
            Controls.Add(filterPanel);
            Controls.Add(topPanel);
            Controls.Add(menuStrip);
            Controls.Add(statusStrip);
            MainMenuStrip = menuStrip;
            Name = "Form1";
            Text = "Document Manager";
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            topPanel.ResumeLayout(false);
            topPanel.PerformLayout();
            filterPanel.ResumeLayout(false);
            filterPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trackBarZoom).EndInit();
            tabControl.ResumeLayout(false);
            tabDocuments.ResumeLayout(false);
            tabFolders.ResumeLayout(false);
            splitContainer.Panel1.ResumeLayout(false);
            splitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer).EndInit();
            splitContainer.ResumeLayout(false);
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
