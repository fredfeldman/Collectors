using System.ComponentModel;
using System.Windows;

namespace MagazineCollector
{
    public readonly record struct ProgressInfo(int Current, int Total, string Details);

    /// <summary>
    /// Modal progress dialog that runs a job on a background thread and closes itself when done.
    /// </summary>
    public partial class ProgressWindow : Window
    {
        private bool _finished;

        private ProgressWindow(string title)
        {
            InitializeComponent();
            Title = title;
        }

        public static T Run<T>(Window owner, string title, Func<IProgress<ProgressInfo>, T> job)
        {
            var window = new ProgressWindow(title) { Owner = owner };
            T result = default!;
            Exception? error = null;

            var progress = new Progress<ProgressInfo>(window.Report);

            window.Loaded += async (_, _) =>
            {
                try
                {
                    result = await Task.Run(() => job(progress));
                }
                catch (Exception ex)
                {
                    error = ex;
                }
                window._finished = true;
                window.Close();
            };

            window.ShowDialog();

            if (error != null)
                throw error;
            return result;
        }

        private void Report(ProgressInfo info)
        {
            progressBar.Maximum = Math.Max(1, info.Total);
            progressBar.Value = info.Current;
            lblStatus.Text = $"Processing {info.Current} of {info.Total}...";
            lblDetails.Text = info.Details;
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            // The background job can't be interrupted safely, so keep the dialog up until it ends.
            if (!_finished)
                e.Cancel = true;
            base.OnClosing(e);
        }
    }
}
