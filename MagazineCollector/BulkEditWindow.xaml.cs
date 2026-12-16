using System.Windows;

namespace MagazineCollector
{
    public partial class BulkEditWindow : Window
    {
        private readonly List<Magazine> _selectedMagazines;
        private readonly MagazineContext _context;

        public BulkEditWindow(List<Magazine> selectedMagazines, MagazineContext context)
        {
            InitializeComponent();
            _selectedMagazines = selectedMagazines;
            _context = context;

            cmbCondition.ItemsSource = MagazineWindow.Conditions;
            lblCount.Text = $"Editing {_selectedMagazines.Count} magazine(s)";
        }

        private void Apply_Click(object sender, RoutedEventArgs e)
        {
            if (!HasAnyChanges())
            {
                MessageBox.Show(this, "Please select at least one field to update.", "No Changes",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var result = MessageBox.Show(this,
                $"Are you sure you want to apply these changes to {_selectedMagazines.Count} magazine(s)?",
                "Confirm Bulk Edit",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                ApplyChanges();
                _context.SaveChanges();
                DialogResult = true;
            }
        }

        private bool HasAnyChanges() =>
            chkPublisher.IsChecked == true || chkCategory.IsChecked == true ||
            chkCondition.IsChecked == true || chkEditor.IsChecked == true;

        private void ApplyChanges()
        {
            foreach (var magazine in _selectedMagazines)
            {
                if (chkPublisher.IsChecked == true && !string.IsNullOrWhiteSpace(txtPublisher.Text))
                    magazine.Publisher = txtPublisher.Text.Trim();

                if (chkCategory.IsChecked == true && !string.IsNullOrWhiteSpace(txtCategory.Text))
                    magazine.Category = txtCategory.Text.Trim();

                if (chkCondition.IsChecked == true && !string.IsNullOrWhiteSpace(cmbCondition.Text))
                    magazine.Condition = cmbCondition.Text;

                if (chkEditor.IsChecked == true && !string.IsNullOrWhiteSpace(txtEditor.Text))
                    magazine.Editor = txtEditor.Text.Trim();
            }
        }
    }
}
