namespace ComicBookCollector
{
    public partial class ValidationResultsForm : Form
    {
        private List<ComicValidationResult> _results;

        public ValidationResultsForm(List<ComicValidationResult> results)
        {
            _results = results;
            InitializeComponent();
            LoadResults();
        }

        private void LoadResults()
        {
            // Summary statistics
            int totalComics = _results.Count;
            int validComics = _results.Count(r => r.IsValid && r.Warnings.Count == 0);
            int withWarnings = _results.Count(r => r.IsValid && r.Warnings.Count > 0);
            int invalid = _results.Count(r => !r.IsValid);

            lblSummary.Text = $"Total: {totalComics} | Perfect: {validComics} | Warnings: {withWarnings} | Errors: {invalid}";

            // Load into ListView
            listViewResults.Items.Clear();
            
            foreach (var result in _results.OrderBy(r => r.IsValid).ThenBy(r => r.Comic.Title))
            {
                var item = new ListViewItem(result.GetStatusIcon());
                item.SubItems.Add(result.Comic.Title);
                item.SubItems.Add(result.Comic.IssueNumber.ToString());
                item.SubItems.Add(result.GetSummary());
                item.SubItems.Add($"{result.ValidImages}/{result.TotalImages}");
                item.SubItems.Add(ComicValidator.FormatFileSize(result.FileSizeBytes));
                item.Tag = result;

                // Color code based on status
                if (!result.IsValid)
                {
                    item.BackColor = Color.FromArgb(255, 220, 220); // Light red
                }
                else if (result.Warnings.Count > 0)
                {
                    item.BackColor = Color.FromArgb(255, 255, 220); // Light yellow
                }
                else
                {
                    item.BackColor = Color.FromArgb(220, 255, 220); // Light green
                }

                listViewResults.Items.Add(item);
            }
        }

        private void listViewResults_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listViewResults.SelectedItems.Count == 0)
            {
                txtDetails.Clear();
                return;
            }

            var result = (ComicValidationResult)listViewResults.SelectedItems[0].Tag;
            
            var details = new System.Text.StringBuilder();
            details.AppendLine($"Comic: {result.Comic.Title} #{result.Comic.IssueNumber}");
            details.AppendLine($"Publisher: {result.Comic.Publisher}");
            details.AppendLine($"File: {result.Comic.FilePath}");
            details.AppendLine($"Size: {ComicValidator.FormatFileSize(result.FileSizeBytes)}");
            details.AppendLine($"Archive Type: {result.ArchiveType}");
            details.AppendLine();
            details.AppendLine($"Images: {result.ValidImages} valid, {result.CorruptedImages} corrupted, {result.TotalImages} total");
            details.AppendLine();

            if (result.Issues.Any())
            {
                details.AppendLine("❌ ERRORS:");
                foreach (var issue in result.Issues)
                {
                    details.AppendLine($"  • {issue}");
                }
                details.AppendLine();
            }

            if (result.Warnings.Any())
            {
                details.AppendLine("⚠ WARNINGS:");
                foreach (var warning in result.Warnings)
                {
                    details.AppendLine($"  • {warning}");
                }
                details.AppendLine();
            }

            if (result.IsValid && !result.Issues.Any() && !result.Warnings.Any())
            {
                details.AppendLine("✓ This comic file is valid and should display correctly.");
            }

            txtDetails.Text = details.ToString();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            using var dialog = new SaveFileDialog
            {
                Filter = "Text Files|*.txt|CSV Files|*.csv|All Files|*.*",
                DefaultExt = "txt",
                FileName = $"ValidationReport_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var report = new System.Text.StringBuilder();
                    report.AppendLine("Comic Book Collection Validation Report");
                    report.AppendLine($"Generated: {DateTime.Now}");
                    report.AppendLine(new string('=', 80));
                    report.AppendLine();
                    report.AppendLine(lblSummary.Text);
                    report.AppendLine();
                    report.AppendLine(new string('=', 80));
                    report.AppendLine();

                    foreach (var result in _results.OrderBy(r => r.IsValid).ThenBy(r => r.Comic.Title))
                    {
                        report.AppendLine($"{result.GetStatusIcon()} {result.Comic.Title} #{result.Comic.IssueNumber}");
                        report.AppendLine($"   Status: {result.GetSummary()}");
                        report.AppendLine($"   File: {result.Comic.FilePath}");
                        report.AppendLine($"   Size: {ComicValidator.FormatFileSize(result.FileSizeBytes)}");
                        report.AppendLine($"   Images: {result.ValidImages}/{result.TotalImages} valid");

                        if (result.Issues.Any())
                        {
                            report.AppendLine("   Errors:");
                            foreach (var issue in result.Issues)
                            {
                                report.AppendLine($"     - {issue}");
                            }
                        }

                        if (result.Warnings.Any())
                        {
                            report.AppendLine("   Warnings:");
                            foreach (var warning in result.Warnings)
                            {
                                report.AppendLine($"     - {warning}");
                            }
                        }

                        report.AppendLine();
                    }

                    File.WriteAllText(dialog.FileName, report.ToString());
                    MessageBox.Show("Report exported successfully!", "Export Complete", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error exporting report: {ex.Message}", "Export Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnShowProblems_Click(object sender, EventArgs e)
        {
            // Filter to show only comics with issues or warnings
            listViewResults.Items.Clear();
            
            var problemComics = _results.Where(r => !r.IsValid || r.Warnings.Any()).ToList();
            
            foreach (var result in problemComics.OrderBy(r => r.IsValid).ThenBy(r => r.Comic.Title))
            {
                var item = new ListViewItem(result.GetStatusIcon());
                item.SubItems.Add(result.Comic.Title);
                item.SubItems.Add(result.Comic.IssueNumber.ToString());
                item.SubItems.Add(result.GetSummary());
                item.SubItems.Add($"{result.ValidImages}/{result.TotalImages}");
                item.SubItems.Add(ComicValidator.FormatFileSize(result.FileSizeBytes));
                item.Tag = result;

                if (!result.IsValid)
                {
                    item.BackColor = Color.FromArgb(255, 220, 220);
                }
                else if (result.Warnings.Count > 0)
                {
                    item.BackColor = Color.FromArgb(255, 255, 220);
                }

                listViewResults.Items.Add(item);
            }

            lblSummary.Text = $"Showing {problemComics.Count} comic(s) with problems";
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            LoadResults();
        }
    }
}
