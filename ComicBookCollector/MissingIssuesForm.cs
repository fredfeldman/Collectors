using System.Data;

namespace ComicBookCollector
{
    public partial class MissingIssuesForm : Form
    {
        private readonly string _seriesTitle;
        private readonly List<ComicBook> _ownedComics;
        private readonly List<ComicVineIssue> _allIssues;
        private DataTable _issuesTable;

        public MissingIssuesForm(string seriesTitle, List<ComicBook> ownedComics, List<ComicVineIssue> allIssues)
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

            // Create a set of owned issue numbers for quick lookup
            var ownedIssueNumbers = new HashSet<string>(_ownedComics.Select(c => c.IssueNumber.ToString().Trim()), StringComparer.OrdinalIgnoreCase);

            // Create DataTable for grid
            _issuesTable = new DataTable();
            _issuesTable.Columns.Add("Issue #", typeof(string));
            _issuesTable.Columns.Add("Title", typeof(string));
            _issuesTable.Columns.Add("Cover Date", typeof(string));
            _issuesTable.Columns.Add("Status", typeof(string));
            _issuesTable.Columns.Add("ComicVine ID", typeof(int));

            int ownedCount = 0;
            int missingCount = 0;

            foreach (var issue in _allIssues.OrderBy(i => ParseIssueNumber(i.IssueNumber)))
            {
                bool isOwned = ownedIssueNumbers.Contains(issue.IssueNumber.Trim());
                string status = isOwned ? "OWNED" : "MISSING";

                if (isOwned)
                    ownedCount++;
                else
                    missingCount++;

                var row = _issuesTable.NewRow();
                row["Issue #"] = issue.IssueNumber;
                row["Title"] = issue.Name ?? "(No Title)";
                row["Cover Date"] = issue.CoverDate ?? "";
                row["Status"] = status;
                row["ComicVine ID"] = issue.Id;
                _issuesTable.Rows.Add(row);
            }

            dataGridView.DataSource = _issuesTable;

            // Format the grid - ensure columns exist before formatting
            if (dataGridView.Columns.Count > 0)
            {
                // Set AutoSizeColumnsMode to None before setting widths
                dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

                if (dataGridView.Columns["ComicVine ID"] != null)
                    dataGridView.Columns["ComicVine ID"].Visible = false;

                if (dataGridView.Columns["Issue #"] != null)
                {
                    dataGridView.Columns["Issue #"].Width = 80;
                    dataGridView.Columns["Issue #"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                }

                if (dataGridView.Columns["Title"] != null)
                {
                    dataGridView.Columns["Title"].Width = 350;
                    dataGridView.Columns["Title"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }

                if (dataGridView.Columns["Cover Date"] != null)
                {
                    dataGridView.Columns["Cover Date"].Width = 120;
                    dataGridView.Columns["Cover Date"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                }

                if (dataGridView.Columns["Status"] != null)
                {
                    dataGridView.Columns["Status"].Width = 100;
                    dataGridView.Columns["Status"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                }
            }

            // Color code rows
            foreach (DataGridViewRow row in dataGridView.Rows)
            {
                if (row.Cells["Status"].Value?.ToString() == "MISSING")
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 230, 230); // Light red
                    row.DefaultCellStyle.ForeColor = Color.DarkRed;
                }
                else
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(230, 255, 230); // Light green
                    row.DefaultCellStyle.ForeColor = Color.DarkGreen;
                }
            }

            // Update summary
            lblSummary.Text = $"Total Issues: {_allIssues.Count} | Owned: {ownedCount} ({ownedCount * 100.0 / _allIssues.Count:F1}%) | Missing: {missingCount} ({missingCount * 100.0 / _allIssues.Count:F1}%)";

            // Update button text
            if (missingCount > 0)
            {
                btnShowMissingOnly.Text = $"Show Missing Only ({missingCount})";
            }
            else
            {
                btnShowMissingOnly.Enabled = false;
                btnShowMissingOnly.Text = "No Missing Issues!";
            }
        }

        private double ParseIssueNumber(string issueNumber)
        {
            // Try to parse issue number for proper sorting
            // Handle special cases like "1.5", "Annual 1", etc.
            if (string.IsNullOrWhiteSpace(issueNumber))
                return 0;

            // Remove common prefixes
            string cleaned = issueNumber.Trim().ToLower();
            cleaned = cleaned.Replace("issue ", "").Replace("#", "").Trim();

            // Try to extract first number
            string numberPart = "";
            foreach (char c in cleaned)
            {
                if (char.IsDigit(c) || c == '.')
                    numberPart += c;
                else if (numberPart.Length > 0)
                    break;
            }

            if (double.TryParse(numberPart, out double result))
                return result;

            return 0;
        }

        private void btnShowMissingOnly_Click(object sender, EventArgs e)
        {
            if (btnShowMissingOnly.Text.Contains("Missing Only"))
            {
                // Filter to show missing only
                (_issuesTable.DefaultView as DataView)!.RowFilter = "Status = 'MISSING'";
                btnShowMissingOnly.Text = "Show All Issues";
            }
            else
            {
                // Show all issues
                (_issuesTable.DefaultView as DataView)!.RowFilter = "";
                btnShowMissingOnly.Text = $"Show Missing Only";
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            using var dialog = new SaveFileDialog
            {
                Filter = "CSV Files|*.csv|Text Files|*.txt|All Files|*.*",
                Title = "Export Missing Issues List",
                FileName = $"{_seriesTitle}_missing_issues_{DateTime.Now:yyyyMMdd}.csv"
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using var writer = new StreamWriter(dialog.FileName);
                    
                    // Write header
                    writer.WriteLine("Issue #,Title,Cover Date,Status");

                    // Write data
                    foreach (DataRow row in _issuesTable.Rows)
                    {
                        writer.WriteLine($"\"{row["Issue #"]}\",\"{row["Title"]}\",\"{row["Cover Date"]}\",\"{row["Status"]}\"");
                    }

                    MessageBox.Show($"Export complete!\n\nSaved to: {dialog.FileName}", 
                        "Export Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to export:\n{ex.Message}", 
                        "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void dataGridView_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dataGridView.Rows[e.RowIndex];
            int comicVineId = Convert.ToInt32(row.Cells["ComicVine ID"].Value);
            string issueNumber = row.Cells["Issue #"].Value?.ToString() ?? "";
            string status = row.Cells["Status"].Value?.ToString() ?? "";

            if (status == "OWNED")
            {
                MessageBox.Show($"You already own issue #{issueNumber}!", 
                    "Already Owned", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                var result = MessageBox.Show(
                    $"Issue #{issueNumber} is missing from your collection.\n\n" +
                    $"ComicVine ID: {comicVineId}\n\n" +
                    "Would you like to open the ComicVine page for this issue?",
                    "Missing Issue",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        var url = $"https://comicvine.gamespot.com/issue/4000-{comicVineId}/";
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                        {
                            FileName = url,
                            UseShellExecute = true
                        });
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Failed to open browser:\n{ex.Message}", 
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
