namespace MagazineCollector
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
            btnSave = new Button();
            btnCancel = new Button();
            SuspendLayout();

            // Library Folder
            var lblLibrary = new Label { Text = "Magazine Library Folder:", Location = new Point(20, 20), AutoSize = true };
            txtLibraryFolder = new TextBox { Location = new Point(20, 45), Width = 400, ReadOnly = true };
            btnBrowseLibrary = new Button { Text = "Browse...", Location = new Point(425, 43), Width = 80, Height = 27 };
            btnBrowseLibrary.Click += btnBrowseLibrary_Click;

            chkLockLibraryFolder = new CheckBox 
            { 
                Text = "Lock library folder (prevent changes)", 
                Location = new Point(20, 75), 
                AutoSize = true 
            };

            // Thumbnail Cache
            var lblCache = new Label { Text = "Thumbnail Cache Folder:", Location = new Point(20, 110), AutoSize = true };
            txtThumbnailCache = new TextBox { Location = new Point(20, 135), Width = 400, ReadOnly = true };
            btnBrowseThumbnailCache = new Button { Text = "Browse...", Location = new Point(425, 133), Width = 80, Height = 27 };
            btnBrowseThumbnailCache.Click += btnBrowseThumbnailCache_Click;

            btnClearCache = new Button { Text = "Clear Cache", Location = new Point(20, 165), Width = 120, Height = 30 };
            btnClearCache.Click += btnClearCache_Click;

            // Verbose Logging
            chkVerboseLogging = new CheckBox 
            { 
                Text = "Enable verbose debug logging", 
                Location = new Point(20, 210), 
                AutoSize = true 
            };

            // Buttons
            btnSave = new Button { Text = "Save", Location = new Point(300, 260), Width = 100, Height = 35 };
            btnSave.Click += btnSave_Click;
            btnCancel = new Button { Text = "Cancel", Location = new Point(410, 260), Width = 100, Height = 35 };
            btnCancel.Click += btnCancel_Click;

            // Add all controls
            Controls.AddRange(new Control[] {
                lblLibrary, txtLibraryFolder, btnBrowseLibrary, chkLockLibraryFolder,
                lblCache, txtThumbnailCache, btnBrowseThumbnailCache, btnClearCache,
                chkVerboseLogging,
                btnSave, btnCancel
            });

            // Form properties
            ClientSize = new Size(530, 320);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Preferences";

            ResumeLayout(false);
            PerformLayout();
        }
    }
}
