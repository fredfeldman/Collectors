namespace ComicBookCollector
{
    public partial class ComicVineSearchForm : Form
    {
        private readonly ComicVineService _service;
        private List<ComicVineIssue> _searchResults = new();

        public ComicVineIssue? SelectedIssue { get; private set; }

        public ComicVineSearchForm(string apiKey, string initialSearchQuery = "")
        {
            InitializeComponent();
            _service = new ComicVineService(apiKey);
            
            if (!string.IsNullOrWhiteSpace(initialSearchQuery))
            {
                txtSearch.Text = initialSearchQuery;
            }

            lstResults.SelectedIndexChanged += (s, e) => btnSelect.Enabled = lstResults.SelectedIndex >= 0;
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            await PerformSearchAsync();
        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                _ = PerformSearchAsync();
            }
        }

        private async Task PerformSearchAsync()
        {
            var query = txtSearch.Text.Trim();
            if (string.IsNullOrWhiteSpace(query))
            {
                MessageBox.Show("Please enter a search term.", "Search", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                btnSearch.Enabled = false;
                btnSelect.Enabled = false;
                progressBar.Visible = true;
                lblStatus.Text = "Searching...";
                lstResults.Items.Clear();
                _searchResults.Clear();

                _searchResults = await _service.SearchIssuesAsync(query);

                lstResults.Items.Clear();
                if (_searchResults.Count == 0)
                {
                    lstResults.Items.Add("No results found. Try a different search term.");
                    lblStatus.Text = "No results found.";
                }
                else
                {
                    foreach (var issue in _searchResults)
                    {
                        var volumeName = issue.Volume?.Name ?? "Unknown Series";
                        var issueNum = issue.IssueNumber ?? "?";
                        var publisher = issue.Volume?.Publisher?.Name ?? "Unknown Publisher";
                        var year = issue.CoverDate?.Length >= 4 ? issue.CoverDate.Substring(0, 4) : "Unknown";
                        
                        lstResults.Items.Add($"{volumeName} #{issueNum} ({year}) - {publisher}");
                    }
                    lblStatus.Text = $"Found {_searchResults.Count} result(s).";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Search failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Search failed.";
            }
            finally
            {
                progressBar.Visible = false;
                btnSearch.Enabled = true;
            }
        }

        private async void btnSelect_Click(object sender, EventArgs e)
        {
            await SelectIssueAsync();
        }

        private async void lstResults_DoubleClick(object sender, EventArgs e)
        {
            await SelectIssueAsync();
        }

        private async Task SelectIssueAsync()
        {
            if (lstResults.SelectedIndex < 0 || lstResults.SelectedIndex >= _searchResults.Count)
                return;

            try
            {
                btnSelect.Enabled = false;
                btnSearch.Enabled = false;
                progressBar.Visible = true;
                lblStatus.Text = "Fetching detailed information...";

                var selectedIssue = _searchResults[lstResults.SelectedIndex];
                
                // Fetch full details including description and credits
                SelectedIssue = await _service.GetIssueDetailsAsync(selectedIssue.Id);

                if (SelectedIssue != null)
                {
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    MessageBox.Show("Failed to retrieve issue details.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    lblStatus.Text = "Failed to retrieve details.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to retrieve issue details: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Error retrieving details.";
            }
            finally
            {
                progressBar.Visible = false;
                btnSelect.Enabled = true;
                btnSearch.Enabled = true;
            }
        }
    }
}
