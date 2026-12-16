using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace ComicBookCollector
{
    /// <summary>
    /// Searches Comic Vine and returns the chosen issue with full details.
    /// </summary>
    public partial class ComicVineSearchWindow : Window
    {
        private readonly ComicVineService _service;
        private List<ComicVineIssue> _searchResults = new();
        private bool _busy;
        private bool _closed;

        public ComicVineIssue? SelectedIssue { get; private set; }

        public ComicVineSearchWindow(string apiKey, string initialSearchQuery = "")
        {
            InitializeComponent();
            _service = new ComicVineService(apiKey);

            if (!string.IsNullOrWhiteSpace(initialSearchQuery))
                txtSearch.Text = initialSearchQuery;

            Loaded += (_, _) =>
            {
                txtSearch.Focus();
                txtSearch.SelectAll();
            };
            Closed += (_, _) => _closed = true;
        }

        private void SetBusy(bool busy, string? status = null)
        {
            _busy = busy;
            btnSearch.IsEnabled = !busy;
            btnSelect.IsEnabled = !busy && lstResults.SelectedIndex >= 0;
            progressBar.Visibility = busy ? Visibility.Visible : Visibility.Collapsed;
            if (status != null)
                lblStatus.Text = status;
        }

        private void LstResults_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            btnSelect.IsEnabled = !_busy && lstResults.SelectedIndex >= 0;
        }

        private async void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            await PerformSearchAsync();
        }

        private async Task PerformSearchAsync()
        {
            var query = txtSearch.Text.Trim();
            if (string.IsNullOrWhiteSpace(query))
            {
                Dialogs.Info(this, "Please enter a search term.", "Search");
                return;
            }

            try
            {
                lstResults.Items.Clear();
                _searchResults.Clear();
                SetBusy(true, "Searching...");

                var results = await _service.SearchIssuesAsync(query);
                if (_closed)
                    return;
                _searchResults = results;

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
                        var issueNum = string.IsNullOrEmpty(issue.IssueNumber) ? "?" : issue.IssueNumber;
                        var publisher = issue.Volume?.Publisher?.Name ?? "Unknown Publisher";
                        var year = issue.CoverDate?.Length >= 4 ? issue.CoverDate.Substring(0, 4) : "Unknown";

                        lstResults.Items.Add($"{volumeName} #{issueNum} ({year}) - {publisher}");
                    }
                    lblStatus.Text = $"Found {_searchResults.Count} result(s).";
                }
            }
            catch (Exception ex)
            {
                if (_closed)
                    return;
                Dialogs.Error(this, $"Search failed: {ex.Message}", "Error");
                lblStatus.Text = "Search failed.";
            }
            finally
            {
                if (!_closed)
                    SetBusy(false);
            }
        }

        private async void BtnSelect_Click(object sender, RoutedEventArgs e)
        {
            await SelectIssueAsync();
        }

        private async void LstResults_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            // Only react to double-clicks on an item, not the scrollbar or empty space
            if (e.OriginalSource is not DependencyObject source
                || FindAncestor<ListBoxItem>(source) == null
                || _busy)
                return;

            await SelectIssueAsync();
        }

        private static T? FindAncestor<T>(DependencyObject? node) where T : DependencyObject
        {
            while (node != null)
            {
                if (node is T match)
                    return match;
                node = node is Visual or System.Windows.Media.Media3D.Visual3D
                    ? VisualTreeHelper.GetParent(node)
                    : LogicalTreeHelper.GetParent(node);
            }
            return null;
        }

        private async Task SelectIssueAsync()
        {
            int index = lstResults.SelectedIndex;
            if (index < 0 || index >= _searchResults.Count)
                return;

            try
            {
                SetBusy(true, "Fetching detailed information...");

                var selectedIssue = _searchResults[index];

                // Full details include description and credits
                var details = await _service.GetIssueDetailsAsync(selectedIssue.Id);
                if (_closed)
                    return;

                if (details != null)
                {
                    SelectedIssue = details;
                    DialogResult = true;
                    return;
                }

                Dialogs.Error(this, "Failed to retrieve issue details.", "Error");
                lblStatus.Text = "Failed to retrieve details.";
            }
            catch (Exception ex)
            {
                if (_closed)
                    return;
                Dialogs.Error(this, $"Failed to retrieve issue details: {ex.Message}", "Error");
                lblStatus.Text = "Error retrieving details.";
            }
            finally
            {
                if (!_closed)
                    SetBusy(false);
            }
        }
    }
}
