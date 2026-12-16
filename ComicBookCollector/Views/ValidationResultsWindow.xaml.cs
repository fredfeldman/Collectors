using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ComicBookCollector
{
    public partial class ValidationResultsWindow : Window
    {
        /// <summary>One grid row (replaces ListViewItem + Tag).</summary>
        public sealed class ResultRow
        {
            public ResultRow(ComicValidationResult result)
            {
                Result = result;
                StatusIcon = result.GetStatusIcon();
                Title = result.Comic.Title;
                IssueNumber = result.Comic.IssueNumber.ToString();
                Summary = result.GetSummary();
                Images = $"{result.ValidImages}/{result.TotalImages}";
                FileSize = ComicValidator.FormatFileSize(result.FileSizeBytes);
                Level = !result.IsValid ? "Error" : result.Warnings.Count > 0 ? "Warning" : "Valid";
            }

            public ComicValidationResult Result { get; }
            public string StatusIcon { get; }
            public string Title { get; }
            public string IssueNumber { get; }
            public string Summary { get; }
            public string Images { get; }
            public string FileSize { get; }
            public string Level { get; }
        }

        private readonly List<ComicValidationResult> _results;

        public ValidationResultsWindow(List<ComicValidationResult> results)
        {
            _results = results;
            InitializeComponent();
            LoadResults();
        }

        private void LoadResults()
        {
            int totalComics = _results.Count;
            int validComics = _results.Count(r => r.IsValid && r.Warnings.Count == 0);
            int withWarnings = _results.Count(r => r.IsValid && r.Warnings.Count > 0);
            int invalid = _results.Count(r => !r.IsValid);

            lblSummary.Text = $"Total: {totalComics} | Perfect: {validComics} | Warnings: {withWarnings} | Errors: {invalid}";

            listViewResults.ItemsSource = _results
                .OrderBy(r => r.IsValid).ThenBy(r => r.Comic.Title)
                .Select(r => new ResultRow(r))
                .ToList();
        }

        private void ListViewResults_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (listViewResults.SelectedItem is not ResultRow row)
            {
                txtDetails.Clear();
                return;
            }

            var result = row.Result;
            var details = new StringBuilder();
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
                    details.AppendLine($"  • {issue}");
                details.AppendLine();
            }

            if (result.Warnings.Any())
            {
                details.AppendLine("⚠ WARNINGS:");
                foreach (var warning in result.Warnings)
                    details.AppendLine($"  • {warning}");
                details.AppendLine();
            }

            if (result.IsValid && !result.Issues.Any() && !result.Warnings.Any())
                details.AppendLine("✓ This comic file is valid and should display correctly.");

            txtDetails.Text = details.ToString();
        }

        private void BtnExport_Click(object sender, RoutedEventArgs e)
        {
            var fileName = Dialogs.PickSaveFile(this, "Export Validation Report",
                "Text Files|*.txt|CSV Files|*.csv|All Files|*.*",
                $"ValidationReport_{DateTime.Now:yyyyMMdd_HHmmss}.txt");
            if (fileName == null)
                return;

            try
            {
                var report = new StringBuilder();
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
                            report.AppendLine($"     - {issue}");
                    }

                    if (result.Warnings.Any())
                    {
                        report.AppendLine("   Warnings:");
                        foreach (var warning in result.Warnings)
                            report.AppendLine($"     - {warning}");
                    }

                    report.AppendLine();
                }

                File.WriteAllText(fileName, report.ToString());
                Dialogs.Info(this, "Report exported successfully!", "Export Complete");
            }
            catch (Exception ex)
            {
                Dialogs.Error(this, $"Error exporting report: {ex.Message}", "Export Error");
            }
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                e.Handled = true;
                Close();
            }
        }

        private void BtnShowProblems_Click(object sender, RoutedEventArgs e)
        {
            var problemComics = _results.Where(r => !r.IsValid || r.Warnings.Any()).ToList();

            listViewResults.ItemsSource = problemComics
                .OrderBy(r => r.IsValid).ThenBy(r => r.Comic.Title)
                .Select(r => new ResultRow(r))
                .ToList();

            lblSummary.Text = $"Showing {problemComics.Count} comic(s) with problems";
        }

        private void BtnShowAll_Click(object sender, RoutedEventArgs e)
        {
            LoadResults();
        }
    }
}
