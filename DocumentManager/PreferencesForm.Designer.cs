namespace DocumentManager
{
    partial class PreferencesForm
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtLibraryFolder;
        private Button btnBrowseLibrary;
        private CheckBox chkLockLibraryFolder;
        private TextBox txtThumbnailCache;
        private Button btnBrowseThumbnailCache;
        private Button btnClearCache;
        private CheckBox chkVerboseLogging;
        private Button btnClearLog;
        private Button btnSave;
        private Button btnCancel;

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
            txtLibraryFolder = new TextBox();
            btnBrowseLibrary = new Button();
            chkLockLibraryFolder = new CheckBox();
            txtThumbnailCache = new TextBox();
            btnBrowseThumbnailCache = new Button();
            btnClearCache = new Button();
            chkVerboseLogging = new CheckBox();
            btnClearLog = new Button();
            btnSave = new Button();
            btnCancel = new Button();
            SuspendLayout();

            // Library Folder Section
            var lblLibrary = new Label 
            { 
                Text = "Document Library Folder:", 
                Location = new Point(20, 20), 
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };
            
            var lblLibraryDesc = new Label
            {
                Text = "Default location for storing and scanning documents",
                Location = new Point(20, 42),
                Size = new Size(500, 20),
                ForeColor = Color.Gray,
                Font = new Font("Segoe UI", 8F)
            };

            txtLibraryFolder = new TextBox 
            { 
                Location = new Point(20, 65), 
                Width = 400, 
                ReadOnly = true,
                BackColor = SystemColors.Window
            };
            
            btnBrowseLibrary = new Button 
            { 
                Text = "Browse...", 
                Location = new Point(425, 63), 
                Width = 80, 
                Height = 27 
            };
            btnBrowseLibrary.Click += btnBrowseLibrary_Click;

            chkLockLibraryFolder = new CheckBox 
            { 
                Text = "Lock library folder (prevent changes during import)", 
                Location = new Point(20, 95), 
                AutoSize = true 
            };

            // Separator line
            var separator1 = new Label
            {
                BorderStyle = BorderStyle.Fixed3D,
                Location = new Point(20, 125),
                Size = new Size(485, 2)
            };

            // Thumbnail Cache Section
            var lblCache = new Label 
            { 
                Text = "Thumbnail Cache Folder:", 
                Location = new Point(20, 140), 
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };
            
            var lblCacheDesc = new Label
            {
                Text = "Location for storing thumbnail preview images",
                Location = new Point(20, 162),
                Size = new Size(500, 20),
                ForeColor = Color.Gray,
                Font = new Font("Segoe UI", 8F)
            };

            txtThumbnailCache = new TextBox 
            { 
                Location = new Point(20, 185), 
                Width = 400, 
                ReadOnly = true,
                BackColor = SystemColors.Window
            };
            
            btnBrowseThumbnailCache = new Button 
            { 
                Text = "Browse...", 
                Location = new Point(425, 183), 
                Width = 80, 
                Height = 27 
            };
            btnBrowseThumbnailCache.Click += btnBrowseThumbnailCache_Click;

            btnClearCache = new Button 
            { 
                Text = "Clear Thumbnail Cache", 
                Location = new Point(20, 215), 
                Width = 160, 
                Height = 30 
            };
            btnClearCache.Click += btnClearCache_Click;

            // Separator line
            var separator2 = new Label
            {
                BorderStyle = BorderStyle.Fixed3D,
                Location = new Point(20, 260),
                Size = new Size(485, 2)
            };

            // Debug Logging Section
            var lblDebug = new Label 
            { 
                Text = "Debug Settings:", 
                Location = new Point(20, 275), 
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };

            chkVerboseLogging = new CheckBox 
            { 
                Text = "Enable verbose debug logging", 
                Location = new Point(20, 300), 
                AutoSize = true 
            };

            var lblDebugDesc = new Label
            {
                Text = "Logs detailed information to help troubleshoot issues",
                Location = new Point(40, 322),
                Size = new Size(465, 20),
                ForeColor = Color.Gray,
                Font = new Font("Segoe UI", 8F)
            };

            btnClearLog = new Button 
            { 
                Text = "Clear Debug Log", 
                Location = new Point(20, 345), 
                Width = 160, 
                Height = 30 
            };
            btnClearLog.Click += btnClearLog_Click;

            // Action Buttons
            btnSave = new Button 
            { 
                Text = "Save", 
                Location = new Point(300, 400), 
                Width = 100, 
                Height = 35,
                DialogResult = DialogResult.None
            };
            btnSave.Click += btnSave_Click;
            
            btnCancel = new Button 
            { 
                Text = "Cancel", 
                Location = new Point(410, 400), 
                Width = 100, 
                Height = 35,
                DialogResult = DialogResult.Cancel
            };
            btnCancel.Click += btnCancel_Click;

            // Add all controls
            Controls.AddRange(new Control[] {
                lblLibrary, lblLibraryDesc, txtLibraryFolder, btnBrowseLibrary, chkLockLibraryFolder,
                separator1,
                lblCache, lblCacheDesc, txtThumbnailCache, btnBrowseThumbnailCache, btnClearCache,
                separator2,
                lblDebug, chkVerboseLogging, lblDebugDesc, btnClearLog,
                btnSave, btnCancel
            });

            // Form properties
            ClientSize = new Size(530, 460);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Preferences - Document Manager";
            AcceptButton = btnSave;
            CancelButton = btnCancel;

            ResumeLayout(false);
            PerformLayout();
        }
    }
}
