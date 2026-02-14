namespace MagazineCollector
{
    partial class BulkEditForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblCount;
        private CheckBox chkPublisher;
        private TextBox txtPublisher;
        private CheckBox chkCategory;
        private TextBox txtCategory;
        private CheckBox chkCondition;
        private ComboBox cmbCondition;
        private CheckBox chkEditor;
        private TextBox txtEditor;
        private Button btnApply;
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
            lblCount = new Label();
            chkPublisher = new CheckBox();
            txtPublisher = new TextBox();
            chkCategory = new CheckBox();
            txtCategory = new TextBox();
            chkCondition = new CheckBox();
            cmbCondition = new ComboBox();
            chkEditor = new CheckBox();
            txtEditor = new TextBox();
            btnApply = new Button();
            btnCancel = new Button();
            SuspendLayout();

            // Count Label
            lblCount = new Label 
            { 
                Text = "Editing X magazine(s)", 
                Location = new Point(20, 20), 
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                AutoSize = true 
            };

            var lblInstructions = new Label
            {
                Text = "Check the fields you want to update and enter the new values:",
                Location = new Point(20, 50),
                AutoSize = true,
                Width = 450
            };

            // Publisher
            chkPublisher = new CheckBox { Text = "Publisher:", Location = new Point(20, 90), Width = 120 };
            chkPublisher.CheckedChanged += chkPublisher_CheckedChanged;
            txtPublisher = new TextBox { Location = new Point(145, 88), Width = 300, Enabled = false };

            // Category
            chkCategory = new CheckBox { Text = "Category:", Location = new Point(20, 125), Width = 120 };
            chkCategory.CheckedChanged += chkCategory_CheckedChanged;
            txtCategory = new TextBox { Location = new Point(145, 123), Width = 300, Enabled = false };

            // Condition
            chkCondition = new CheckBox { Text = "Condition:", Location = new Point(20, 160), Width = 120 };
            chkCondition.CheckedChanged += chkCondition_CheckedChanged;
            cmbCondition = new ComboBox { Location = new Point(145, 158), Width = 200, Enabled = false };
            cmbCondition.Items.AddRange(new object[] { "Mint", "Near Mint", "Very Fine", "Fine", "Very Good", "Good", "Fair", "Poor" });

            // Editor
            chkEditor = new CheckBox { Text = "Editor:", Location = new Point(20, 195), Width = 120 };
            chkEditor.CheckedChanged += chkEditor_CheckedChanged;
            txtEditor = new TextBox { Location = new Point(145, 193), Width = 300, Enabled = false };

            // Buttons
            btnApply = new Button { Text = "Apply Changes", Location = new Point(240, 250), Width = 120, Height = 35 };
            btnApply.Click += btnApply_Click;
            btnCancel = new Button { Text = "Cancel", Location = new Point(370, 250), Width = 100, Height = 35 };
            btnCancel.Click += btnCancel_Click;

            // Add all controls
            Controls.AddRange(new Control[] {
                lblCount, lblInstructions,
                chkPublisher, txtPublisher,
                chkCategory, txtCategory,
                chkCondition, cmbCondition,
                chkEditor, txtEditor,
                btnApply, btnCancel
            });

            // Form properties
            ClientSize = new Size(490, 310);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Bulk Edit Magazines";

            ResumeLayout(false);
            PerformLayout();
        }
    }
}
