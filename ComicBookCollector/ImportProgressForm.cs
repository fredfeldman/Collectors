namespace ComicBookCollector
{
    public partial class ImportProgressForm : Form
    {
        public ImportProgressForm()
        {
            InitializeComponent();
        }

        public void UpdateProgress(string message)
        {
            // Check if form is disposed or handle not created
            if (IsDisposed || !IsHandleCreated || Disposing)
                return;

            if (InvokeRequired)
            {
                try
                {
                    Invoke(new Action<string>(UpdateProgress), message);
                }
                catch (ObjectDisposedException)
                {
                    // Form was disposed while invoke was pending - silently ignore
                }
                catch (InvalidOperationException)
                {
                    // Handle was destroyed - silently ignore
                }
                return;
            }

            try
            {
                txtProgress.AppendText(message + Environment.NewLine);
                txtProgress.SelectionStart = txtProgress.Text.Length;
                txtProgress.ScrollToCaret();
            }
            catch (ObjectDisposedException)
            {
                // Control was disposed - silently ignore
            }
        }

        public void SetComplete()
        {
            // Check if form is disposed or handle not created
            if (IsDisposed || !IsHandleCreated || Disposing)
                return;

            if (InvokeRequired)
            {
                try
                {
                    Invoke(new Action(SetComplete));
                }
                catch (ObjectDisposedException)
                {
                    // Form was disposed while invoke was pending - silently ignore
                }
                catch (InvalidOperationException)
                {
                    // Handle was destroyed - silently ignore
                }
                return;
            }

            try
            {
                btnClose.Enabled = true;
                progressBar.Style = ProgressBarStyle.Blocks;
            }
            catch (ObjectDisposedException)
            {
                // Control was disposed - silently ignore
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
