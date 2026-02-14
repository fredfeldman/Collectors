namespace ComicBookCollector
{
    public partial class MetadataForm : Form
    {
        private readonly ComicBook _comic;

        public MetadataForm(ComicBook comic)
        {
            _comic = comic;
            InitializeComponent();
            LoadMetadata();
        }

        private void LoadMetadata()
        {
            Text = $"Metadata - {_comic.Title}";
            
            // Load cover image
            if (!string.IsNullOrEmpty(_comic.CoverImagePath) && File.Exists(_comic.CoverImagePath))
            {
                try
                {
                    pictureBoxCover.Image = Image.FromFile(_comic.CoverImagePath);
                }
                catch
                {
                    pictureBoxCover.BackColor = Color.LightGray;
                }
            }
            else
            {
                pictureBoxCover.BackColor = Color.LightGray;
            }

            // Populate metadata fields
            txtTitle.Text = _comic.Title;
            txtIssueNumber.Text = _comic.IssueNumber.ToString();
            txtPublisher.Text = _comic.Publisher;
            txtYear.Text = _comic.Year.ToString();
            txtCondition.Text = _comic.Condition;
            txtPurchasePrice.Text = _comic.PurchasePrice > 0 ? $"${_comic.PurchasePrice:F2}" : string.Empty;
            txtFilePath.Text = _comic.FilePath;
            txtNotes.Text = _comic.Notes;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
