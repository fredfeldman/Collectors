namespace DocumentManager
{
    public partial class DocumentForm : Form
    {
        public Document? Document { get; private set; }
        private bool _isEditMode;
        private AppSettings _settings;

        public DocumentForm(Document? document = null)
        {
            InitializeComponent();
            _isEditMode = document != null;
            _settings = AppSettings.Load();

            // Load categories from database
            LoadCategories();

            if (_isEditMode && document != null)
            {
                Document = document;
                LoadDocumentData();
                Text = "Edit Document";
            }
            else
            {
                Document = new Document();
                Text = "Add New Document";
            }
        }

        private void LoadCategories()
        {
            using var context = new DocumentContext();
            var categoryNames = CategoryInitializer.GetCategoryNames(context);

            // Clear and repopulate category dropdown
            cmbCategory.Items.Clear();

            // If no categories in database, use defaults as fallback
            if (categoryNames.Any())
            {
                cmbCategory.Items.AddRange(categoryNames.ToArray());
            }
            else
            {
                cmbCategory.Items.AddRange(DefaultCategories.GetAll());
            }
        }

        private void LoadDocumentData()
        {
            if (Document == null) return;

            txtTitle.Text = Document.Title;
            txtAuthor.Text = Document.Author;
            cmbCategory.Text = Document.Category;
            numYear.Value = Document.Year > 0 ? Document.Year : DateTime.Now.Year;
            txtTags.Text = Document.Tags;
            txtFilePath.Text = Document.FilePath;
            txtCoverPath.Text = Document.CoverImagePath;
            numPageCount.Value = Document.PageCount;
            txtNotes.Text = Document.Notes;
            numCoverPage.Value = Document.CoverPageIndex > 0 ? Document.CoverPageIndex : 1;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Please enter a title.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTitle.Focus();
                return;
            }

            if (Document == null) return;

            Document.Title = txtTitle.Text.Trim();
            Document.Author = txtAuthor.Text.Trim();
            Document.Category = cmbCategory.Text.Trim();
            Document.Year = (int)numYear.Value;
            Document.Tags = txtTags.Text.Trim();
            Document.FilePath = txtFilePath.Text.Trim();
            Document.FileType = FileTypeHelper.GetFileTypeString(txtFilePath.Text.Trim());
            Document.CoverImagePath = txtCoverPath.Text.Trim();
            Document.PageCount = (int)numPageCount.Value;
            Document.Notes = txtNotes.Text.Trim();
            Document.CoverPageIndex = (int)numCoverPage.Value;

            if (!_isEditMode)
            {
                Document.DateAdded = DateTime.Now;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnBrowseCover_Click(object sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif|All Files|*.*",
                Title = "Select Cover Image"
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                txtCoverPath.Text = dialog.FileName;
            }
        }

        private void btnBrowseFile_Click(object sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Filter = FileTypeHelper.GetImportFilter(),
                Title = "Select Document File"
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                txtFilePath.Text = dialog.FileName;
            }
        }

        private void btnExtractCover_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtFilePath.Text) || !File.Exists(txtFilePath.Text))
            {
                MessageBox.Show("Please select a valid file first.", "No File",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                this.Cursor = Cursors.WaitCursor;

                int coverPageIndex = (int)numCoverPage.Value;
                var coverPath = ThumbnailExtractor.ExtractThumbnail(
                    txtFilePath.Text,
                    _settings.ThumbnailCachePath,
                    coverPageIndex);

                if (coverPath != null)
                {
                    txtCoverPath.Text = coverPath;
                    int pageCount = ThumbnailExtractor.GetPageCount(txtFilePath.Text);
                    if (pageCount > 0)
                    {
                        numPageCount.Value = pageCount;
                    }
                    MessageBox.Show("Thumbnail extracted successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Failed to extract thumbnail. Check the debug log for details.",
                        "Extraction Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error extracting thumbnail: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }
    }
}
