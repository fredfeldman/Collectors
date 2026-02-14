namespace DocumentManager
{
    public partial class UniversalViewerForm : Form
    {
        private string _filePath;
        private DocumentFileType _fileType;
        private Panel panelMain;
        private Panel panelToolbar;
        private Label lblInfo;
        private Button btnOpenExternal;

        public UniversalViewerForm(string filePath)
        {
            _filePath = filePath;
            _fileType = FileTypeHelper.GetFileType(filePath);
            InitializeComponent();
            InitializeCustomComponents();
            LoadDocument();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1024, 768);
            this.Text = "Document Viewer";
            this.StartPosition = FormStartPosition.CenterParent;
            this.KeyPreview = true;
            this.WindowState = FormWindowState.Maximized;

            this.ResumeLayout(false);
        }

        private void InitializeCustomComponents()
        {
            panelMain = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.White
            };

            panelToolbar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = Color.FromArgb(240, 240, 240),
                Padding = new Padding(10)
            };

            lblInfo = new Label
            {
                Location = new Point(10, 15),
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };

            btnOpenExternal = new Button
            {
                Text = "Open in Default Application",
                Location = new Point(300, 10),
                Size = new Size(200, 30),
                FlatStyle = FlatStyle.Flat
            };
            btnOpenExternal.Click += BtnOpenExternal_Click;

            panelToolbar.Controls.Add(lblInfo);
            panelToolbar.Controls.Add(btnOpenExternal);

            this.Controls.Add(panelMain);
            this.Controls.Add(panelToolbar);
        }

        private void LoadDocument()
        {
            if (!File.Exists(_filePath))
            {
                MessageBox.Show("File not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            string fileName = Path.GetFileName(_filePath);
            string fileTypeDisplay = FileTypeHelper.GetFileTypeDisplayName(_fileType);
            lblInfo.Text = $"{FileTypeHelper.GetFileTypeIcon(_fileType)} {fileTypeDisplay}: {fileName}";

            try
            {
                switch (_fileType)
                {
                    case DocumentFileType.PDF:
                        // PDFs should be opened directly via PdfViewerForm from Form1
                        // This fallback shows a message if somehow a PDF gets here
                        ShowPdfFallbackMessage();
                        break;
                    case DocumentFileType.Text:
                        LoadTextDocument();
                        break;
                    case DocumentFileType.RichText:
                        LoadRichTextDocument();
                        break;
                    case DocumentFileType.Image:
                        LoadImageDocument();
                        break;
                    default:
                        ShowUnsupportedMessage();
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading document: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowPdfFallbackMessage()
        {
            var label = new Label
            {
                Text = "PDF files are opened in the dedicated PDF viewer.\n\n" +
                       "This window will close automatically.",
                Font = new Font("Segoe UI", 12F),
                ForeColor = Color.Gray,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill
            };

            panelMain.Controls.Add(label);

            // Close this form since PDFs should be handled by PdfViewerForm
            this.BeginInvoke(new Action(() => this.Close()));
        }

        private void LoadTextDocument()
        {
            var textBox = new TextBox
            {
                Multiline = true,
                ScrollBars = ScrollBars.Both,
                Dock = DockStyle.Fill,
                Font = new Font("Consolas", 10F),
                ReadOnly = true,
                WordWrap = false
            };

            textBox.Text = File.ReadAllText(_filePath);
            panelMain.Controls.Add(textBox);
        }

        private void LoadRichTextDocument()
        {
            var richTextBox = new RichTextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                ScrollBars = RichTextBoxScrollBars.Both
            };

            richTextBox.LoadFile(_filePath);
            panelMain.Controls.Add(richTextBox);
        }

        private void LoadImageDocument()
        {
            var pictureBox = new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Black
            };

            using var image = Image.FromFile(_filePath);
            pictureBox.Image = new Bitmap(image);

            panelMain.Controls.Add(pictureBox);

            // Add zoom controls for images
            AddImageZoomControls(pictureBox);
        }

        private void AddImageZoomControls(PictureBox pictureBox)
        {
            var btnZoomIn = new Button
            {
                Text = "🔍+",
                Location = new Point(520, 10),
                Size = new Size(60, 30),
                FlatStyle = FlatStyle.Flat
            };
            btnZoomIn.Click += (s, e) =>
            {
                pictureBox.SizeMode = PictureBoxSizeMode.AutoSize;
                if (pictureBox.Image != null)
                {
                    int newWidth = (int)(pictureBox.Image.Width * 1.25);
                    int newHeight = (int)(pictureBox.Image.Height * 1.25);
                    using var oldImage = pictureBox.Image;
                    var newImage = new Bitmap(oldImage, newWidth, newHeight);
                    pictureBox.Image = newImage;
                }
            };

            var btnZoomOut = new Button
            {
                Text = "🔍-",
                Location = new Point(590, 10),
                Size = new Size(60, 30),
                FlatStyle = FlatStyle.Flat
            };
            btnZoomOut.Click += (s, e) =>
            {
                pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            };

            var btnActualSize = new Button
            {
                Text = "100%",
                Location = new Point(660, 10),
                Size = new Size(70, 30),
                FlatStyle = FlatStyle.Flat
            };
            btnActualSize.Click += (s, e) =>
            {
                pictureBox.SizeMode = PictureBoxSizeMode.AutoSize;
            };

            panelToolbar.Controls.Add(btnZoomIn);
            panelToolbar.Controls.Add(btnZoomOut);
            panelToolbar.Controls.Add(btnActualSize);
        }

        private void ShowUnsupportedMessage()
        {
            var label = new Label
            {
                Text = $"This file type ({FileTypeHelper.GetFileTypeDisplayName(_fileType)}) cannot be viewed internally.\n\n" +
                       "Click 'Open in Default Application' to view it in your system's default program.",
                Font = new Font("Segoe UI", 12F),
                ForeColor = Color.Gray,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill
            };

            panelMain.Controls.Add(label);
        }

        private void BtnOpenExternal_Click(object? sender, EventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = _filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening file: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                foreach (Control control in panelMain.Controls)
                {
                    if (control is PictureBox pb)
                    {
                        pb.Image?.Dispose();
                    }
                    control.Dispose();
                }
            }
            base.Dispose(disposing);
        }
    }
}
