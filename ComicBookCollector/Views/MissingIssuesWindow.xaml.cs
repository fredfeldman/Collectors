using System.IO;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;

namespace ComicBookCollector
{
    public partial class MissingIssuesWindow : Window
    {
        /// <summary>One grid row (replaces the WinForms DataTable row).</summary>
        public sealed class IssueRow
        {
            public string IssueNumber { get; init; } = string.Empty;
            public string Title { get; init; } = string.Empty;
            public string CoverDate { get; init; } = string.Empty;
            public string Status { get; init; } = string.Empty;
            public int ComicVineId { get; init; }
        }

        private readonly string _seriesTitle;
        private readonly List<ComicBook> _ownedComics;
        private readonly List<ComicVineIssue> _allIssues;
        private readonly List<IssueRow> _rows = new();
        private ICollectionView? _view;

        public MissingIssuesWindow(string seriesTitle, List<ComicBook> ownedComics, List<ComicVineIssue> allIssues)
        {
            InitializeComponent();
            _seriesTitle = seriesTitle;
            _ownedComics = ownedComics;
            _allIssues = allIssues;

            LoadIssuesData();
        }

        private void LoadIssuesData()
        {
            lblSeriesTitle.Text = $"Series: {_seriesTitle}";

            var ownedIssueNumbers = new HashSet<string>(
                _ownedComics.Select(c => c.IssueNumber.ToString().Trim()), StringComparer.OrdinalIgnoreCase);

            int ownedCount = 0;
            int missingCount = 0;

            foreach (var issue in _allIssues.OrderBy(i => ParseIssueNumber(i.IssueNumber)))
            {
                bool isOwned = ownedIssueNumbers.Contains(issue.IssueNumber.Trim());
                if (isOwned) ownedCount++; else missingCount++;

                _rows.Add(new IssueRow
                {
                    IssueNumber = issue.IssueNumber,
                    Title = issue.Name ?? "(No Title)",
                    CoverDate = issue.CoverDate ?? "",
                    Status = isOwned ? "OWNED" : "MISSING",
                    ComicVineId = issue.Id
                });
            }

            _view = CollectionViewSource.GetDefaultView(_rows);
            dataGridView.ItemsSource = _view;

            int total = _allIssues.Count;
            double Pct(int n) => total == 0 ? 0 : n * 100.0 / total;
            lblSummary.Text = $"Total Issues: {total} | Owned: {ownedCount} ({Pct(ownedCount):F1}%) | Missing: {missingCount} ({Pct(missingCount):F1}%)";

            if (missingCount > 0)
            {
                btnShowMissingOnly.Content = $"Show Missing Only ({missingCount})";
            }
            else
            {
                btnShowMissingOnly.IsEnabled = false;
                btnShowMissingOnly.Content = "No Missing Issues!";
            }
        }

        private static double ParseIssueNumber(string issueNumber)
        {
            // Sort key: first number in the issue string ("1.5", "Annual 1", ...)
            if (string.IsNullOrWhiteSpace(issueNumber))
                return 0;

            string cleaned = issueNumber.Trim().ToLower();
            cleaned = cleaned.Replace("issue ", "").Replace("#", "").Trim();

            string numberPart = "";
            foreach (char c in cleaned)
            {
                if (char.IsDigit(c) || c == '.')
                    numberPart += c;
                else if (numberPart.Length > 0)
                    break;
            }

            return double.TryParse(numberPart, out double result) ? result : 0;
        }

        private void BtnShowMissingOnly_Click(object sender, RoutedEventArgs e)
        {
            if (_view == null)
                return;

            if ((btnShowMissingOnly.Content as string ?? "").Contains("Missing Only"))
            {
                _view.Filter = o => o is IssueRow r && r.Status == "MISSING";
                btnShowMissingOnly.Content = "Show All Issues";
            }
            else
            {
                _view.Filter = null;
                btnShowMissingOnly.Content = "Show Missing Only";
            }
        }

        private void BtnExport_Click(object sender, RoutedEventArgs e)
        {
            var safeTitle = string.Concat(_seriesTitle.Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c));
            var fileName = Dialogs.PickSaveFile(this, "Export Missing Issues List",
                "CSV Files|*.csv|Text Files|*.txt|All Files|*.*",
                $"{safeTitle}_missing_issues_{DateTime.Now:yyyyMMdd}.csv");
            if (fileName == null)
                return;

            try
            {
                using var writer = new StreamWriter(fileName);
                writer.WriteLine("Issue #,Title,Cover Date,Status");

                // All rows, regardless of the current filter (as before)
                foreach (var row in _rows)
                    writer.WriteLine($"\"{row.IssueNumber}\",\"{row.Title}\",\"{row.CoverDate}\",\"{row.Status}\"");

                Dialogs.Info(this, $"Export complete!\n\nSaved to: {fileName}", "Export Successful");
            }
            catch (Exception ex)
            {
                Dialogs.Error(this, $"Failed to export:\n{ex.Message}", "Export Error");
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

        private void DataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            // Only react to double-clicks on a row (not headers/scrollbars)
            if (ItemsControl.ContainerFromElement(dataGridView, e.OriginalSource as DependencyObject) is not DataGridRow container
                || container.Item is not IssueRow row)
                return;

            if (row.Status == "OWNED")
            {
                Dialogs.Info(this, $"You already own issue #{row.IssueNumber}!", "Already Owned");
                return;
            }

            if (Dialogs.Confirm(this,
                    $"Issue #{row.IssueNumber} is missing from your collection.\n\n" +
                    $"ComicVine ID: {row.ComicVineId}\n\n" +
                    "Would you like to open the ComicVine page for this issue?",
                    "Missing Issue"))
            {
                Dialogs.OpenWithShell(this, $"https://comicvine.gamespot.com/issue/4000-{row.ComicVineId}/");
            }
        }
    }
}
