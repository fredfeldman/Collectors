namespace MagazineCollector
{
    public partial class BulkEditForm : Form
    {
        private List<Magazine> _selectedMagazines;
        private MagazineContext _context;

        public BulkEditForm(List<Magazine> selectedMagazines, MagazineContext context)
        {
            InitializeComponent();
            _selectedMagazines = selectedMagazines;
            _context = context;

            lblCount.Text = $"Editing {_selectedMagazines.Count} magazine(s)";
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            if (!HasAnyChanges())
            {
                MessageBox.Show("Please select at least one field to update.", "No Changes",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show(
                $"Are you sure you want to apply these changes to {_selectedMagazines.Count} magazine(s)?",
                "Confirm Bulk Edit",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                ApplyChanges();
                _context.SaveChanges();
                DialogResult = DialogResult.OK;
                Close();
            }
        }

        private bool HasAnyChanges()
        {
            return chkPublisher.Checked || chkCategory.Checked || 
                   chkCondition.Checked || chkEditor.Checked;
        }

        private void ApplyChanges()
        {
            foreach (var magazine in _selectedMagazines)
            {
                if (chkPublisher.Checked && !string.IsNullOrWhiteSpace(txtPublisher.Text))
                {
                    magazine.Publisher = txtPublisher.Text.Trim();
                }

                if (chkCategory.Checked && !string.IsNullOrWhiteSpace(txtCategory.Text))
                {
                    magazine.Category = txtCategory.Text.Trim();
                }

                if (chkCondition.Checked && !string.IsNullOrWhiteSpace(cmbCondition.Text))
                {
                    magazine.Condition = cmbCondition.Text;
                }

                if (chkEditor.Checked && !string.IsNullOrWhiteSpace(txtEditor.Text))
                {
                    magazine.Editor = txtEditor.Text.Trim();
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void chkPublisher_CheckedChanged(object sender, EventArgs e)
        {
            txtPublisher.Enabled = chkPublisher.Checked;
        }

        private void chkCategory_CheckedChanged(object sender, EventArgs e)
        {
            txtCategory.Enabled = chkCategory.Checked;
        }

        private void chkCondition_CheckedChanged(object sender, EventArgs e)
        {
            cmbCondition.Enabled = chkCondition.Checked;
        }

        private void chkEditor_CheckedChanged(object sender, EventArgs e)
        {
            txtEditor.Enabled = chkEditor.Checked;
        }
    }
}
