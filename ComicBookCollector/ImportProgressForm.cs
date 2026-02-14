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
            if (InvokeRequired)
            {
                Invoke(new Action<string>(UpdateProgress), message);
                return;
            }

            txtProgress.AppendText(message + Environment.NewLine);
            txtProgress.SelectionStart = txtProgress.Text.Length;
            txtProgress.ScrollToCaret();
        }

        public void SetComplete()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(SetComplete));
                return;
            }

            btnClose.Enabled = true;
            progressBar.Style = ProgressBarStyle.Blocks;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
