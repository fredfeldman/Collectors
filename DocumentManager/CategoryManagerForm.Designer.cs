namespace DocumentManager
{
    partial class CategoryManagerForm
    {
        private System.ComponentModel.IContainer components = null;
        private ListBox listBoxCategories;
        private TextBox txtCategoryName;
        private TextBox txtDescription;
        private Panel panelColorPreview;
        private NumericUpDown numSortOrder;
        private CheckBox chkIsDefault;
        private Button btnNew;
        private Button btnEdit;
        private Button btnSave;
        private Button btnDelete;
        private Button btnChooseColor;
        private Button btnMoveUp;
        private Button btnMoveDown;
        private Button btnImportDefaults;
        private Button btnClose;
        private Label lblCategories;
        private Label lblCategoryName;
        private Label lblDescription;
        private Label lblColor;
        private Label lblSortOrder;
        private Label lblStatus;
        private GroupBox groupBoxDetails;
        private Panel panelButtons;

        private void InitializeComponent()
        {
            listBoxCategories = new ListBox();
            txtCategoryName = new TextBox();
            txtDescription = new TextBox();
            panelColorPreview = new Panel();
            numSortOrder = new NumericUpDown();
            chkIsDefault = new CheckBox();
            btnNew = new Button();
            btnEdit = new Button();
            btnSave = new Button();
            btnDelete = new Button();
            btnChooseColor = new Button();
            btnMoveUp = new Button();
            btnMoveDown = new Button();
            btnImportDefaults = new Button();
            btnClose = new Button();
            lblCategories = new Label();
            lblCategoryName = new Label();
            lblDescription = new Label();
            lblColor = new Label();
            lblSortOrder = new Label();
            lblStatus = new Label();
            groupBoxDetails = new GroupBox();
            panelButtons = new Panel();

            ((System.ComponentModel.ISupportInitialize)numSortOrder).BeginInit();
            groupBoxDetails.SuspendLayout();
            panelButtons.SuspendLayout();
            SuspendLayout();

            // 
            // lblCategories
            // 
            lblCategories.AutoSize = true;
            lblCategories.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCategories.Location = new Point(12, 12);
            lblCategories.Name = "lblCategories";
            lblCategories.Size = new Size(92, 23);
            lblCategories.TabIndex = 0;
            lblCategories.Text = "Categories";

            // 
            // listBoxCategories
            // 
            listBoxCategories.FormattingEnabled = true;
            listBoxCategories.ItemHeight = 25;
            listBoxCategories.Location = new Point(12, 40);
            listBoxCategories.Name = "listBoxCategories";
            listBoxCategories.Size = new Size(300, 454);
            listBoxCategories.TabIndex = 1;
            listBoxCategories.SelectedIndexChanged += listBoxCategories_SelectedIndexChanged;

            // 
            // btnMoveUp
            // 
            btnMoveUp.Enabled = false;
            btnMoveUp.Location = new Point(12, 500);
            btnMoveUp.Name = "btnMoveUp";
            btnMoveUp.Size = new Size(145, 35);
            btnMoveUp.TabIndex = 2;
            btnMoveUp.Text = "↑ Move Up";
            btnMoveUp.UseVisualStyleBackColor = true;
            btnMoveUp.Click += btnMoveUp_Click;

            // 
            // btnMoveDown
            // 
            btnMoveDown.Enabled = false;
            btnMoveDown.Location = new Point(167, 500);
            btnMoveDown.Name = "btnMoveDown";
            btnMoveDown.Size = new Size(145, 35);
            btnMoveDown.TabIndex = 3;
            btnMoveDown.Text = "↓ Move Down";
            btnMoveDown.UseVisualStyleBackColor = true;
            btnMoveDown.Click += btnMoveDown_Click;

            // 
            // groupBoxDetails
            // 
            groupBoxDetails.Controls.Add(lblCategoryName);
            groupBoxDetails.Controls.Add(txtCategoryName);
            groupBoxDetails.Controls.Add(lblDescription);
            groupBoxDetails.Controls.Add(txtDescription);
            groupBoxDetails.Controls.Add(lblColor);
            groupBoxDetails.Controls.Add(panelColorPreview);
            groupBoxDetails.Controls.Add(btnChooseColor);
            groupBoxDetails.Controls.Add(lblSortOrder);
            groupBoxDetails.Controls.Add(numSortOrder);
            groupBoxDetails.Controls.Add(chkIsDefault);
            groupBoxDetails.Location = new Point(330, 12);
            groupBoxDetails.Name = "groupBoxDetails";
            groupBoxDetails.Size = new Size(470, 380);
            groupBoxDetails.TabIndex = 4;
            groupBoxDetails.TabStop = false;
            groupBoxDetails.Text = "Category Details";

            // 
            // lblCategoryName
            // 
            lblCategoryName.AutoSize = true;
            lblCategoryName.Location = new Point(15, 35);
            lblCategoryName.Name = "lblCategoryName";
            lblCategoryName.Size = new Size(126, 25);
            lblCategoryName.TabIndex = 0;
            lblCategoryName.Text = "Category Name:";

            // 
            // txtCategoryName
            // 
            txtCategoryName.Location = new Point(15, 63);
            txtCategoryName.Name = "txtCategoryName";
            txtCategoryName.Size = new Size(440, 31);
            txtCategoryName.TabIndex = 1;

            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(15, 110);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(93, 25);
            lblDescription.TabIndex = 2;
            lblDescription.Text = "Description:";

            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(15, 138);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(440, 80);
            txtDescription.TabIndex = 3;

            // 
            // lblColor
            // 
            lblColor.AutoSize = true;
            lblColor.Location = new Point(15, 235);
            lblColor.Name = "lblColor";
            lblColor.Size = new Size(54, 25);
            lblColor.TabIndex = 4;
            lblColor.Text = "Color:";

            // 
            // panelColorPreview
            // 
            panelColorPreview.BackColor = Color.White;
            panelColorPreview.BorderStyle = BorderStyle.FixedSingle;
            panelColorPreview.Location = new Point(15, 263);
            panelColorPreview.Name = "panelColorPreview";
            panelColorPreview.Size = new Size(80, 40);
            panelColorPreview.TabIndex = 5;

            // 
            // btnChooseColor
            // 
            btnChooseColor.Location = new Point(105, 263);
            btnChooseColor.Name = "btnChooseColor";
            btnChooseColor.Size = new Size(130, 40);
            btnChooseColor.TabIndex = 6;
            btnChooseColor.Text = "Choose Color";
            btnChooseColor.UseVisualStyleBackColor = true;
            btnChooseColor.Click += btnChooseColor_Click;

            // 
            // lblSortOrder
            // 
            lblSortOrder.AutoSize = true;
            lblSortOrder.Location = new Point(255, 235);
            lblSortOrder.Name = "lblSortOrder";
            lblSortOrder.Size = new Size(89, 25);
            lblSortOrder.TabIndex = 7;
            lblSortOrder.Text = "Sort Order:";

            // 
            // numSortOrder
            // 
            numSortOrder.Location = new Point(255, 267);
            numSortOrder.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numSortOrder.Name = "numSortOrder";
            numSortOrder.Size = new Size(120, 31);
            numSortOrder.TabIndex = 8;

            // 
            // chkIsDefault
            // 
            chkIsDefault.AutoSize = true;
            chkIsDefault.Location = new Point(15, 325);
            chkIsDefault.Name = "chkIsDefault";
            chkIsDefault.Size = new Size(166, 29);
            chkIsDefault.TabIndex = 9;
            chkIsDefault.Text = "Default Category";
            chkIsDefault.UseVisualStyleBackColor = true;

            // 
            // panelButtons
            // 
            panelButtons.Controls.Add(btnNew);
            panelButtons.Controls.Add(btnEdit);
            panelButtons.Controls.Add(btnSave);
            panelButtons.Controls.Add(btnDelete);
            panelButtons.Controls.Add(btnImportDefaults);
            panelButtons.Controls.Add(btnClose);
            panelButtons.Location = new Point(330, 400);
            panelButtons.Name = "panelButtons";
            panelButtons.Size = new Size(470, 135);
            panelButtons.TabIndex = 5;

            // 
            // btnNew
            // 
            btnNew.Location = new Point(15, 10);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(140, 40);
            btnNew.TabIndex = 0;
            btnNew.Text = "➕ New";
            btnNew.UseVisualStyleBackColor = true;
            btnNew.Click += btnNew_Click;

            // 
            // btnEdit
            // 
            btnEdit.Enabled = false;
            btnEdit.Location = new Point(165, 10);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(140, 40);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "✏️ Edit";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;

            // 
            // btnSave
            // 
            btnSave.Enabled = false;
            btnSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSave.Location = new Point(315, 10);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(140, 40);
            btnSave.TabIndex = 2;
            btnSave.Text = "💾 Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;

            // 
            // btnDelete
            // 
            btnDelete.Enabled = false;
            btnDelete.Location = new Point(15, 60);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(140, 40);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "🗑️ Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;

            // 
            // btnImportDefaults
            // 
            btnImportDefaults.Location = new Point(165, 60);
            btnImportDefaults.Name = "btnImportDefaults";
            btnImportDefaults.Size = new Size(140, 40);
            btnImportDefaults.TabIndex = 4;
            btnImportDefaults.Text = "📥 Import Defaults";
            btnImportDefaults.UseVisualStyleBackColor = true;
            btnImportDefaults.Click += btnImportDefaults_Click;

            // 
            // btnClose
            // 
            btnClose.Location = new Point(315, 60);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(140, 40);
            btnClose.TabIndex = 5;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;

            // 
            // lblStatus
            // 
            lblStatus.BorderStyle = BorderStyle.FixedSingle;
            lblStatus.Location = new Point(12, 545);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(788, 35);
            lblStatus.TabIndex = 6;
            lblStatus.Text = "Total Categories: 0";
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // CategoryManagerForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(820, 590);
            Controls.Add(lblStatus);
            Controls.Add(panelButtons);
            Controls.Add(groupBoxDetails);
            Controls.Add(btnMoveDown);
            Controls.Add(btnMoveUp);
            Controls.Add(listBoxCategories);
            Controls.Add(lblCategories);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "CategoryManagerForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Category Manager";
            Load += CategoryManagerForm_Load;

            ((System.ComponentModel.ISupportInitialize)numSortOrder).EndInit();
            groupBoxDetails.ResumeLayout(false);
            groupBoxDetails.PerformLayout();
            panelButtons.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
