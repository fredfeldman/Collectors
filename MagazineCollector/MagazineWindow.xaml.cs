using Microsoft.Win32;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace MagazineCollector
{
    public partial class MagazineWindow : Window
    {
        public static readonly string[] Conditions =
            { "Mint", "Near Mint", "Very Fine", "Fine", "Very Good", "Good", "Fair", "Poor" };

        public Magazine Magazine { get; }

        public MagazineWindow(Magazine? magazine = null)
        {
            InitializeComponent();
            cmbCondition.ItemsSource = Conditions;

            if (magazine != null)
            {
                Magazine = magazine;
                Title = "Edit Magazine";
                LoadMagazineData();
            }
            else
            {
                Magazine = new Magazine();
                Title = "Add New Magazine";
                txtYear.Text = DateTime.Now.Year.ToString();
            }
        }

        private void LoadMagazineData()
        {
            txtTitle.Text = Magazine.Title;
            txtIssueNumber.Text = Magazine.IssueNumber.ToString();
            txtPublisher.Text = Magazine.Publisher;
            txtYear.Text = (Magazine.Year > 0 ? Magazine.Year : DateTime.Now.Year).ToString();
            txtMonth.Text = Magazine.Month.ToString();
            cmbCondition.Text = Magazine.Condition;
            txtCoverPath.Text = Magazine.CoverImagePath;
            txtFilePath.Text = Magazine.FilePath;
            txtPrice.Text = Magazine.PurchasePrice.ToString("0.00", CultureInfo.CurrentCulture);
            txtNotes.Text = Magazine.Notes;
            txtCategory.Text = Magazine.Category;
            txtEditor.Text = Magazine.Editor;
            txtPageCount.Text = Magazine.PageCount.ToString();
            txtKeywords.Text = Magazine.Keywords;
            txtCoverPage.Text = (Magazine.CoverPageIndex > 0 ? Magazine.CoverPageIndex : 1).ToString();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                ShowValidationError("Please enter a title.", txtTitle);
                return;
            }

            if (!TryReadInt(txtIssueNumber, "Issue number", 0, 99999, out int issue) ||
                !TryReadInt(txtYear, "Year", 1800, 2100, out int year) ||
                !TryReadInt(txtMonth, "Month", 0, 12, out int month) ||
                !TryReadInt(txtPageCount, "Page count", 0, 9999, out int pageCount) ||
                !TryReadInt(txtCoverPage, "Cover page #", 1, 9999, out int coverPage))
            {
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, NumberStyles.Currency, CultureInfo.CurrentCulture, out decimal price) ||
                price < 0 || price > 999999)
            {
                ShowValidationError("Purchase price must be a number between 0 and 999,999.", txtPrice);
                return;
            }

            Magazine.Title = txtTitle.Text.Trim();
            Magazine.IssueNumber = issue;
            Magazine.Publisher = txtPublisher.Text.Trim();
            Magazine.Year = year;
            Magazine.Month = month;
            Magazine.Condition = cmbCondition.Text;
            Magazine.CoverImagePath = txtCoverPath.Text.Trim();
            Magazine.FilePath = txtFilePath.Text.Trim();
            Magazine.PurchasePrice = Math.Round(price, 2);
            Magazine.Notes = txtNotes.Text.Trim();
            Magazine.Category = txtCategory.Text.Trim();
            Magazine.Editor = txtEditor.Text.Trim();
            Magazine.PageCount = pageCount;
            Magazine.Keywords = txtKeywords.Text.Trim();
            Magazine.CoverPageIndex = coverPage;

            DialogResult = true;
        }

        private bool TryReadInt(TextBox box, string name, int min, int max, out int value)
        {
            string text = box.Text.Trim();
            if (text.Length == 0)
            {
                value = min;
                return true;
            }

            if (int.TryParse(text, out value) && value >= min && value <= max)
                return true;

            ShowValidationError($"{name} must be a whole number between {min} and {max}.", box);
            return false;
        }

        private void ShowValidationError(string message, Control focusTarget)
        {
            MessageBox.Show(this, message, "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            focusTarget.Focus();
        }

        private void BrowseCover_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif|All Files|*.*",
                Title = "Select Cover Image"
            };

            if (dialog.ShowDialog(this) == true)
                txtCoverPath.Text = dialog.FileName;
        }

        private void BrowseFile_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Filter = "PDF Files|*.pdf|All Files|*.*",
                Title = "Select Magazine PDF"
            };

            if (dialog.ShowDialog(this) == true)
                txtFilePath.Text = dialog.FileName;
        }
    }
}
