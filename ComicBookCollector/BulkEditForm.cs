using Microsoft.EntityFrameworkCore;

namespace ComicBookCollector
{
    public partial class BulkEditForm : Form
    {
        private readonly List<ComicBook> _selectedComics;
        private readonly ComicBookContext _context;
        private Dictionary<ComicBook, string> _previewedRenames = new();

        public BulkEditForm(List<ComicBook> selectedComics, ComicBookContext context)
        {
            InitializeComponent();
            _selectedComics = selectedComics;
            _context = context;

            lblSelectedCount.Text = $"{_selectedComics.Count} comic(s) selected";

            // Populate condition dropdown
            if (cmbCondition.Items.Count == 0)
            {
                cmbCondition.Items.AddRange(new object[] { "Mint", "Near Mint", "Very Fine", "Fine", "Very Good", "Good", "Fair", "Poor" });
            }
        }

        private void CheckBox_CheckedChanged(object? sender, EventArgs e)
        {
            // Enable/disable fields based on checkbox state
            txtTitle.Enabled = chkUpdateTitle.Checked;
            txtPublisher.Enabled = chkUpdatePublisher.Checked;
            numYear.Enabled = chkUpdateYear.Checked;
            cmbCondition.Enabled = chkUpdateCondition.Checked;
            txtWriter.Enabled = chkUpdateWriter.Checked;
            txtArtist.Enabled = chkUpdateArtist.Checked;
        }

        private void btnPreview_Click(object sender, EventArgs e)
        {
            lstPreview.Items.Clear();
            _previewedRenames.Clear();

            // Validate that at least one field is selected
            if (!chkUpdateTitle.Checked && !chkUpdatePublisher.Checked && !chkUpdateYear.Checked &&
                !chkUpdateCondition.Checked && !chkUpdateWriter.Checked && !chkUpdateArtist.Checked)
            {
                MessageBox.Show("Please select at least one field to update.", "No Changes", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            lstPreview.Items.Add($"Preview of changes for {_selectedComics.Count} comic(s):");
            lstPreview.Items.Add(new string('─', 80));

            foreach (var comic in _selectedComics)
            {
                var changes = new List<string>();

                if (chkUpdateTitle.Checked && !string.IsNullOrWhiteSpace(txtTitle.Text))
                {
                    changes.Add($"Title: '{comic.Title}' → '{txtTitle.Text}'");
                }

                if (chkUpdatePublisher.Checked && !string.IsNullOrWhiteSpace(txtPublisher.Text))
                {
                    changes.Add($"Publisher: '{comic.Publisher}' → '{txtPublisher.Text}'");
                }

                if (chkUpdateYear.Checked)
                {
                    changes.Add($"Year: {comic.Year} → {numYear.Value}");
                }

                if (chkUpdateCondition.Checked && cmbCondition.SelectedItem != null)
                {
                    changes.Add($"Condition: '{comic.Condition}' → '{cmbCondition.SelectedItem}'");
                }

                if (chkUpdateWriter.Checked && !string.IsNullOrWhiteSpace(txtWriter.Text))
                {
                    changes.Add($"Writer: '{comic.Writer}' → '{txtWriter.Text}'");
                }

                if (chkUpdateArtist.Checked && !string.IsNullOrWhiteSpace(txtArtist.Text))
                {
                    changes.Add($"Artist: '{comic.Artist}' → '{txtArtist.Text}'");
                }

                if (changes.Any())
                {
                    lstPreview.Items.Add($"\n{comic.Title} #{comic.IssueNumber}:");
                    foreach (var change in changes)
                    {
                        lstPreview.Items.Add($"  • {change}");
                    }

                    // Preview file rename if option is checked
                    if (chkRenameFiles.Checked && !string.IsNullOrEmpty(comic.FilePath) && File.Exists(comic.FilePath))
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
                lstPreview.Items.Add("\nNo changes will be made with current selections.");
            }
        }

        private string GenerateNewFileName(ComicBook comic)
        {
            // Use updated values if checked, otherwise use current values
            var title = chkUpdateTitle.Checked && !string.IsNullOrWhiteSpace(txtTitle.Text) 
                ? txtTitle.Text : comic.Title;
            var publisher = chkUpdatePublisher.Checked && !string.IsNullOrWhiteSpace(txtPublisher.Text) 
                ? txtPublisher.Text : comic.Publisher;
            var year = chkUpdateYear.Checked ? (int)numYear.Value : comic.Year;

            var extension = Path.GetExtension(comic.FilePath);
            var fileName = ArchiveCreator.GenerateArchiveFileName(title, comic.IssueNumber, year, publisher);
            return fileName + extension;
        }

        private async void btnApply_Click(object sender, EventArgs e)
        {
            // Validate that at least one field is selected
            if (!chkUpdateTitle.Checked && !chkUpdatePublisher.Checked && !chkUpdateYear.Checked &&
                !chkUpdateCondition.Checked && !chkUpdateWriter.Checked && !chkUpdateArtist.Checked)
            {
                MessageBox.Show("Please select at least one field to update.", "No Changes", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Confirm the changes
            var result = MessageBox.Show(
                $"Apply changes to {_selectedComics.Count} comic(s)?\n\n" +
                (chkRenameFiles.Checked ? "Files will be renamed if they exist.\n\n" : "") +
                "This action cannot be undone.",
                "Confirm Bulk Edit",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                btnApply.Enabled = false;
                btnPreview.Enabled = false;
                btnCancel.Enabled = false;
                Cursor = Cursors.WaitCursor;

                int updateCount = 0;
                int renameCount = 0;
                var errors = new List<string>();

                foreach (var comic in _selectedComics)
                {
                    try
                    {
                        bool updated = false;

                        // Update fields
                        if (chkUpdateTitle.Checked && !string.IsNullOrWhiteSpace(txtTitle.Text))
                        {
                            comic.Title = txtTitle.Text.Trim();
                            updated = true;
                        }

                        if (chkUpdatePublisher.Checked && !string.IsNullOrWhiteSpace(txtPublisher.Text))
                        {
                            comic.Publisher = txtPublisher.Text.Trim();
                            updated = true;
                        }

                        if (chkUpdateYear.Checked)
                        {
                            comic.Year = (int)numYear.Value;
                            updated = true;
                        }

                        if (chkUpdateCondition.Checked && cmbCondition.SelectedItem != null)
                        {
                            comic.Condition = cmbCondition.SelectedItem.ToString() ?? string.Empty;
                            updated = true;
                        }

                        if (chkUpdateWriter.Checked && !string.IsNullOrWhiteSpace(txtWriter.Text))
                        {
                            comic.Writer = txtWriter.Text.Trim();
                            updated = true;
                        }

                        if (chkUpdateArtist.Checked && !string.IsNullOrWhiteSpace(txtArtist.Text))
                        {
                            comic.Artist = txtArtist.Text.Trim();
                            updated = true;
                        }

                        if (updated)
                        {
                            updateCount++;
                        }

                        // Rename file if option is checked
                        if (chkRenameFiles.Checked && !string.IsNullOrEmpty(comic.FilePath) && File.Exists(comic.FilePath))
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

                // Save all changes to database
                await _context.SaveChangesAsync();

                // Show results
                var message = $"Bulk edit completed!\n\n" +
                             $"Comics updated: {updateCount}\n" +
                             $"Files renamed: {renameCount}";

                if (errors.Any())
                {
                    message += $"\n\nErrors ({errors.Count}):\n" + string.Join("\n", errors.Take(5));
                    if (errors.Count > 5)
                    {
                        message += $"\n... and {errors.Count - 5} more errors.";
                    }
                }

                MessageBox.Show(message, "Bulk Edit Complete", 
                    errors.Any() ? MessageBoxButtons.OK : MessageBoxButtons.OK,
                    errors.Any() ? MessageBoxIcon.Warning : MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error during bulk edit: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnApply.Enabled = true;
                btnPreview.Enabled = true;
                btnCancel.Enabled = true;
                Cursor = Cursors.Default;
            }
        }
    }
}
