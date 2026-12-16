using System.IO;
using System.Windows;
using System.Windows.Input;
using Microsoft.EntityFrameworkCore;

namespace ComicBookCollector
{
    public partial class BulkEditWindow : Window
    {
        private const int MinYear = 1900;
        private const int MaxYear = 2100;

        private readonly List<ComicBook> _selectedComics;
        private readonly ComicBookContext _context;
        private readonly Dictionary<ComicBook, string> _previewedRenames = new();

        public BulkEditWindow(List<ComicBook> selectedComics, ComicBookContext context)
        {
            InitializeComponent();
            _selectedComics = selectedComics;
            _context = context;

            lblSelectedCount.Text = $"{_selectedComics.Count} comic(s) selected";

            cmbCondition.ItemsSource = new[] { "Mint", "Near Mint", "Very Fine", "Fine", "Very Good", "Good", "Fair", "Poor" };
        }

        private int YearValue
        {
            get
            {
                var year = int.TryParse(numYear.Text.Trim(), out var y) ? y : 2024;
                return Math.Clamp(year, MinYear, MaxYear);
            }
        }

        private bool AnyFieldSelected =>
            chkUpdateTitle.IsChecked == true || chkUpdatePublisher.IsChecked == true || chkUpdateYear.IsChecked == true ||
            chkUpdateCondition.IsChecked == true || chkUpdateWriter.IsChecked == true || chkUpdateArtist.IsChecked == true;

        private void CheckBox_CheckedChanged(object sender, RoutedEventArgs e)
        {
            // Enable/disable fields based on checkbox state
            txtTitle.IsEnabled = chkUpdateTitle.IsChecked == true;
            txtPublisher.IsEnabled = chkUpdatePublisher.IsChecked == true;
            numYear.IsEnabled = chkUpdateYear.IsChecked == true;
            cmbCondition.IsEnabled = chkUpdateCondition.IsChecked == true;
            txtWriter.IsEnabled = chkUpdateWriter.IsChecked == true;
            txtArtist.IsEnabled = chkUpdateArtist.IsChecked == true;
        }

        private void Numeric_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !e.Text.All(char.IsDigit);
        }

        private void NumYear_LostFocus(object sender, RoutedEventArgs e)
        {
            numYear.Text = YearValue.ToString();
        }

        private void BtnPreview_Click(object sender, RoutedEventArgs e)
        {
            lstPreview.Items.Clear();
            _previewedRenames.Clear();

            if (!AnyFieldSelected)
            {
                Dialogs.Info(this, "Please select at least one field to update.", "No Changes");
                return;
            }

            lstPreview.Items.Add($"Preview of changes for {_selectedComics.Count} comic(s):");
            lstPreview.Items.Add(new string('─', 80));

            foreach (var comic in _selectedComics)
            {
                var changes = new List<string>();

                if (chkUpdateTitle.IsChecked == true && !string.IsNullOrWhiteSpace(txtTitle.Text))
                    changes.Add($"Title: '{comic.Title}' → '{txtTitle.Text}'");

                if (chkUpdatePublisher.IsChecked == true && !string.IsNullOrWhiteSpace(txtPublisher.Text))
                    changes.Add($"Publisher: '{comic.Publisher}' → '{txtPublisher.Text}'");

                if (chkUpdateYear.IsChecked == true)
                    changes.Add($"Year: {comic.Year} → {YearValue}");

                if (chkUpdateCondition.IsChecked == true && cmbCondition.SelectedItem != null)
                    changes.Add($"Condition: '{comic.Condition}' → '{cmbCondition.SelectedItem}'");

                if (chkUpdateWriter.IsChecked == true && !string.IsNullOrWhiteSpace(txtWriter.Text))
                    changes.Add($"Writer: '{comic.Writer}' → '{txtWriter.Text}'");

                if (chkUpdateArtist.IsChecked == true && !string.IsNullOrWhiteSpace(txtArtist.Text))
                    changes.Add($"Artist: '{comic.Artist}' → '{txtArtist.Text}'");

                if (changes.Any())
                {
                    lstPreview.Items.Add(string.Empty);
                    lstPreview.Items.Add($"{comic.Title} #{comic.IssueNumber}:");
                    foreach (var change in changes)
                        lstPreview.Items.Add($"  • {change}");

                    // Preview file rename if option is checked
                    if (chkRenameFiles.IsChecked == true && !string.IsNullOrEmpty(comic.FilePath) && File.Exists(comic.FilePath))
                    {
                        var newFileName = GenerateNewFileName(comic);
                        if (newFileName != Path.GetFileName(comic.FilePath))
                        {
                            lstPreview.Items.Add($"  • File: '{Path.GetFileName(comic.FilePath)}' → '{newFileName}'");
                            _previewedRenames[comic] = newFileName;
                        }
                    }
                }
            }

            if (lstPreview.Items.Count == 2)
            {
                lstPreview.Items.Add(string.Empty);
                lstPreview.Items.Add("No changes will be made with current selections.");
            }
        }

        private string GenerateNewFileName(ComicBook comic)
        {
            // Use updated values if checked, otherwise use current values
            var title = chkUpdateTitle.IsChecked == true && !string.IsNullOrWhiteSpace(txtTitle.Text)
                ? txtTitle.Text : comic.Title;
            var publisher = chkUpdatePublisher.IsChecked == true && !string.IsNullOrWhiteSpace(txtPublisher.Text)
                ? txtPublisher.Text : comic.Publisher;
            var year = chkUpdateYear.IsChecked == true ? YearValue : comic.Year;

            var extension = Path.GetExtension(comic.FilePath);
            var fileName = ArchiveCreator.GenerateArchiveFileName(title, comic.IssueNumber, year, publisher);
            return fileName + extension;
        }

        private async void BtnApply_Click(object sender, RoutedEventArgs e)
        {
            if (!AnyFieldSelected)
            {
                Dialogs.Info(this, "Please select at least one field to update.", "No Changes");
                return;
            }

            var confirmed = Dialogs.Confirm(this,
                $"Apply changes to {_selectedComics.Count} comic(s)?\n\n" +
                (chkRenameFiles.IsChecked == true ? "Files will be renamed if they exist.\n\n" : "") +
                "This action cannot be undone.",
                "Confirm Bulk Edit");
            if (!confirmed)
                return;

            var succeeded = false;
            try
            {
                btnApply.IsEnabled = false;
                btnPreview.IsEnabled = false;
                btnCancel.IsEnabled = false;
                Cursor = Cursors.Wait;

                int updateCount = 0;
                int renameCount = 0;
                var errors = new List<string>();

                foreach (var comic in _selectedComics)
                {
                    try
                    {
                        bool updated = false;

                        if (chkUpdateTitle.IsChecked == true && !string.IsNullOrWhiteSpace(txtTitle.Text))
                        {
                            comic.Title = txtTitle.Text.Trim();
                            updated = true;
                        }

                        if (chkUpdatePublisher.IsChecked == true && !string.IsNullOrWhiteSpace(txtPublisher.Text))
                        {
                            comic.Publisher = txtPublisher.Text.Trim();
                            updated = true;
                        }

                        if (chkUpdateYear.IsChecked == true)
                        {
                            comic.Year = YearValue;
                            updated = true;
                        }

                        if (chkUpdateCondition.IsChecked == true && cmbCondition.SelectedItem != null)
                        {
                            comic.Condition = cmbCondition.SelectedItem.ToString() ?? string.Empty;
                            updated = true;
                        }

                        if (chkUpdateWriter.IsChecked == true && !string.IsNullOrWhiteSpace(txtWriter.Text))
                        {
                            comic.Writer = txtWriter.Text.Trim();
                            updated = true;
                        }

                        if (chkUpdateArtist.IsChecked == true && !string.IsNullOrWhiteSpace(txtArtist.Text))
                        {
                            comic.Artist = txtArtist.Text.Trim();
                            updated = true;
                        }

                        if (updated)
                            updateCount++;

                        // Rename file if option is checked
                        if (chkRenameFiles.IsChecked == true && !string.IsNullOrEmpty(comic.FilePath) && File.Exists(comic.FilePath))
                        {
                            try
                            {
                                var newFileName = GenerateNewFileName(comic);
                                var currentFileName = Path.GetFileName(comic.FilePath);

                                if (newFileName != currentFileName)
                                {
                                    var directory = Path.GetDirectoryName(comic.FilePath);
                                    var newFilePath = Path.Combine(directory!, newFileName);

                                    // Avoid overwriting existing files
                                    if (File.Exists(newFilePath))
                                    {
                                        var fileNameWithoutExt = Path.GetFileNameWithoutExtension(newFileName);
                                        var extension = Path.GetExtension(newFileName);
                                        int counter = 1;
                                        while (File.Exists(newFilePath))
                                        {
                                            newFilePath = Path.Combine(directory!, $"{fileNameWithoutExt}_{counter}{extension}");
                                            counter++;
                                        }
                                    }

                                    File.Move(comic.FilePath, newFilePath);
                                    comic.FilePath = newFilePath;
                                    renameCount++;
                                }
                            }
                            catch (Exception ex)
                            {
                                errors.Add($"Failed to rename file for '{comic.Title} #{comic.IssueNumber}': {ex.Message}");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        errors.Add($"Failed to update '{comic.Title} #{comic.IssueNumber}': {ex.Message}");
                    }
                }

                await _context.SaveChangesAsync();

                var message = $"Bulk edit completed!\n\n" +
                              $"Comics updated: {updateCount}\n" +
                              $"Files renamed: {renameCount}";

                if (errors.Any())
                {
                    message += $"\n\nErrors ({errors.Count}):\n" + string.Join("\n", errors.Take(5));
                    if (errors.Count > 5)
                        message += $"\n... and {errors.Count - 5} more errors.";
                    Dialogs.Warn(this, message, "Bulk Edit Complete");
                }
                else
                {
                    Dialogs.Info(this, message, "Bulk Edit Complete");
                }

                succeeded = true;
            }
            catch (Exception ex)
            {
                DebugLogger.LogException("Bulk edit", ex);
                Dialogs.Error(this, $"Error during bulk edit: {ex.Message}", "Error");
            }
            finally
            {
                btnApply.IsEnabled = true;
                btnPreview.IsEnabled = true;
                btnCancel.IsEnabled = true;
                Cursor = null;
            }

            if (succeeded)
                DialogResult = true; // closes the window
        }
    }
}
