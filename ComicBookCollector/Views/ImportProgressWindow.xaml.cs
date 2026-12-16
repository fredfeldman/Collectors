using System.Windows;

namespace ComicBookCollector
{
    /// <summary>
    /// Non-modal log window for long operations (import, re-link, organize, maintenance).
    /// UpdateProgress and SetComplete may be called from any thread.
    /// </summary>
    public partial class ImportProgressWindow : Window
    {
        private readonly TaskCompletionSource _closed = new(TaskCreationOptions.RunContinuationsAsynchronously);
        private bool _isClosed;

        public ImportProgressWindow(string title = "Import Progress", string status = "Importing Comic Books...")
        {
            InitializeComponent();
            Title = title;
            StatusText.Text = status;
            Closed += (s, e) =>
            {
                _isClosed = true;
                _closed.TrySetResult();
            };
        }

        /// <summary>Completes when the user closes the window.</summary>
        public Task WaitForCloseAsync() => _closed.Task;

        /// <summary>A Progress&lt;string&gt; that appends to the log (create it on the UI thread).</summary>
        public IProgress<string> CreateProgress() => new Progress<string>(UpdateProgress);

        public void UpdateProgress(string message)
        {
            if (!Dispatcher.CheckAccess())
            {
                Dispatcher.BeginInvoke(() => UpdateProgress(message));
                return;
            }

            if (_isClosed)
                return;

            LogBox.AppendText(message + Environment.NewLine);
            LogBox.ScrollToEnd();
        }

        public void SetComplete(string? status = null)
        {
            if (!Dispatcher.CheckAccess())
            {
                Dispatcher.BeginInvoke(() => SetComplete(status));
                return;
            }

            if (_isClosed)
                return;

            CloseButton.IsEnabled = true;
            Progress.IsIndeterminate = false;
            Progress.Value = Progress.Maximum;
            StatusText.Text = status ?? "Complete";
        }

        private void Close_Click(object sender, RoutedEventArgs e) => Close();
    }
}
