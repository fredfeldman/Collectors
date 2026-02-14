using Docnet.Core;
using Docnet.Core.Models;
using System.Drawing.Imaging;

namespace MagazineCollector
{
    public partial class PdfViewerForm : Form
    {
        private string _pdfPath;
        private int _currentPage = 0;
        private int _totalPages = 0;
        private float _zoomLevel = 1.0f;
        private bool _fitToWidth = false;  // Changed to false - Fit Page is now default

        private PictureBox pictureBoxPage;
        private Panel panelToolbar;
        private Button btnPrevious;
        private Button btnNext;
        private Button btnZoomIn;
        private Button btnZoomOut;
        private Button btnFitWidth;
        private Button btnFitPage;
        private Label lblPageInfo;
        private TextBox txtPageNumber;
        private Panel panelMain;

        public PdfViewerForm(string pdfPath)
        {
            _pdfPath = pdfPath;
            InitializeComponent();
            InitializeCustomComponents();
            this.Load += PdfViewerForm_Load;
            LoadPdf();
        }

        private void PdfViewerForm_Load(object? sender, EventArgs e)
        {
            // Recalculate Fit Page zoom after form is fully loaded and maximized
            if (_totalPages > 0)
            {
                BtnFitPage_Click(null, EventArgs.Empty);
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Form settings
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1024, 768);
            this.Text = "PDF Viewer";
            this.StartPosition = FormStartPosition.CenterParent;
            this.KeyPreview = true;

            // Start maximized
            this.WindowState = FormWindowState.Maximized;

            this.ResumeLayout(false);
        }

        private void InitializeCustomComponents()
        {
            // Main panel with auto-scroll
            panelMain = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.DarkGray
            };

            // PictureBox for displaying PDF page
            pictureBoxPage = new PictureBox
            {
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Cursor = Cursors.Hand
            };

            // Toolbar panel
            panelToolbar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = Color.FromArgb(240, 240, 240),
                Padding = new Padding(10)
            };

            // Previous button
            btnPrevious = new Button
            {
                Text = "◀ Previous",
                Location = new Point(10, 10),
                Size = new Size(100, 30),
                FlatStyle = FlatStyle.Flat
            };
            btnPrevious.Click += BtnPrevious_Click;

            // Page number input
            txtPageNumber = new TextBox
            {
                Location = new Point(120, 12),
                Size = new Size(50, 26),
                TextAlign = HorizontalAlignment.Center
            };
            txtPageNumber.KeyPress += TxtPageNumber_KeyPress;

            // Page info label
            lblPageInfo = new Label
            {
                Location = new Point(180, 15),
                Size = new Size(80, 20),
                TextAlign = ContentAlignment.MiddleLeft,
                Text = "of 0"
            };

            // Next button
            btnNext = new Button
            {
                Text = "Next ▶",
                Location = new Point(270, 10),
                Size = new Size(100, 30),
                FlatStyle = FlatStyle.Flat
            };
            btnNext.Click += BtnNext_Click;

            // Zoom In button
            btnZoomIn = new Button
            {
                Text = "🔍+",
                Location = new Point(390, 10),
                Size = new Size(60, 30),
                FlatStyle = FlatStyle.Flat
            };
            btnZoomIn.Click += BtnZoomIn_Click;

            // Zoom Out button
            btnZoomOut = new Button
            {
                Text = "🔍-",
                Location = new Point(460, 10),
                Size = new Size(60, 30),
                FlatStyle = FlatStyle.Flat
            };
            btnZoomOut.Click += BtnZoomOut_Click;

            // Fit Width button
            btnFitWidth = new Button
            {
                Text = "Fit Width",
                Location = new Point(540, 10),
                Size = new Size(90, 30),
                FlatStyle = FlatStyle.Flat
            };
            btnFitWidth.Click += BtnFitWidth_Click;

            // Fit Page button
            btnFitPage = new Button
            {
                Text = "Fit Page",
                Location = new Point(640, 10),
                Size = new Size(90, 30),
                FlatStyle = FlatStyle.Flat
            };
            btnFitPage.Click += BtnFitPage_Click;

            // Add controls to toolbar
            panelToolbar.Controls.Add(btnPrevious);
            panelToolbar.Controls.Add(txtPageNumber);
            panelToolbar.Controls.Add(lblPageInfo);
            panelToolbar.Controls.Add(btnNext);
            panelToolbar.Controls.Add(btnZoomIn);
            panelToolbar.Controls.Add(btnZoomOut);
            panelToolbar.Controls.Add(btnFitWidth);
            panelToolbar.Controls.Add(btnFitPage);

            // Add picture box to main panel
            panelMain.Controls.Add(pictureBoxPage);

            // Add panels to form
            this.Controls.Add(panelMain);
            this.Controls.Add(panelToolbar);

            // Event handlers
            this.KeyDown += PdfViewerForm_KeyDown;
            pictureBoxPage.MouseWheel += PictureBoxPage_MouseWheel;
        }

        private void LoadPdf()
        {
            try
            {
                if (!File.Exists(_pdfPath))
                {
                    MessageBox.Show("PDF file not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                    return;
                }

                // Get page count
                using (var library = DocLib.Instance)
                using (var docReader = library.GetDocReader(_pdfPath, new PageDimensions(1080, 1920)))
                {
                    _totalPages = docReader.GetPageCount();

                    // Calculate initial zoom for Fit Page mode
                    if (_totalPages > 0)
                    {
                        using (var pageReader = docReader.GetPageReader(0))
                        {
                            int width = pageReader.GetPageWidth();
                            int height = pageReader.GetPageHeight();

                            int availableWidth = panelMain.ClientSize.Width - 40;
                            int availableHeight = panelMain.ClientSize.Height - 40;

                            double widthRatio = (double)availableWidth / width;
                            double heightRatio = (double)availableHeight / height;
                            _zoomLevel = (float)Math.Min(widthRatio, heightRatio);
                        }
                    }
                }

                lblPageInfo.Text = $"of {_totalPages}";
                txtPageNumber.Text = "1";

                if (_totalPages > 0)
                {
                    RenderPage(0);
                }
                else
                {
                    MessageBox.Show("PDF has no pages.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading PDF: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }

        private void RenderPage(int pageIndex)
        {
            if (pageIndex < 0 || pageIndex >= _totalPages)
                return;

            try
            {
                this.Cursor = Cursors.WaitCursor;
                btnPrevious.Enabled = false;
                btnNext.Enabled = false;

                // Open document fresh for each render
                using (var library = DocLib.Instance)
                using (var docReader = library.GetDocReader(_pdfPath, new PageDimensions(1080, 1920)))
                using (var pageReader = docReader.GetPageReader(pageIndex))
                {
                    var rawBytes = pageReader.GetImage();
                    int width = pageReader.GetPageWidth();
                    int height = pageReader.GetPageHeight();

                    // Calculate display size based on zoom and fit mode
                    int displayWidth = width;
                    int displayHeight = height;

                    if (_fitToWidth)
                    {
                        int availableWidth = panelMain.ClientSize.Width - 40;
                        double ratio = (double)availableWidth / width;
                        displayWidth = availableWidth;
                        displayHeight = (int)(height * ratio);
                    }
                    else
                    {
                        displayWidth = (int)(width * _zoomLevel);
                        displayHeight = (int)(height * _zoomLevel);
                    }

                    // Create bitmap from raw bytes
                    using (var bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb))
                    {
                        var bitmapData = bitmap.LockBits(
                            new Rectangle(0, 0, width, height),
                            ImageLockMode.WriteOnly,
                            bitmap.PixelFormat);

                        try
                        {
                            System.Runtime.InteropServices.Marshal.Copy(rawBytes, 0, bitmapData.Scan0, rawBytes.Length);
                        }
                        finally
                        {
                            bitmap.UnlockBits(bitmapData);
                        }

                        // Dispose previous image
                        pictureBoxPage.Image?.Dispose();

                        // Create scaled image
                        var scaledImage = new Bitmap(displayWidth, displayHeight);
                        using (var graphics = Graphics.FromImage(scaledImage))
                        {
                            graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                            graphics.DrawImage(bitmap, 0, 0, displayWidth, displayHeight);
                        }

                        pictureBoxPage.Image = scaledImage;
                        pictureBoxPage.Size = new Size(displayWidth, displayHeight);
                        pictureBoxPage.Location = new Point(
                            Math.Max(0, (panelMain.ClientSize.Width - displayWidth) / 2),
                            10
                        );
                    }
                }

                _currentPage = pageIndex;
                txtPageNumber.Text = (_currentPage + 1).ToString();

                UpdateNavigationButtons();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error rendering page: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
                btnPrevious.Enabled = true;
                btnNext.Enabled = true;
            }
        }

        private void UpdateNavigationButtons()
        {
            btnPrevious.Enabled = _currentPage > 0;
            btnNext.Enabled = _currentPage < _totalPages - 1;
        }

        private void BtnPrevious_Click(object? sender, EventArgs e)
        {
            if (_currentPage > 0)
            {
                RenderPage(_currentPage - 1);
            }
        }

        private void BtnNext_Click(object? sender, EventArgs e)
        {
            if (_currentPage < _totalPages - 1)
            {
                RenderPage(_currentPage + 1);
            }
        }

        private void BtnZoomIn_Click(object? sender, EventArgs e)
        {
            _fitToWidth = false;
            _zoomLevel = Math.Min(_zoomLevel + 0.25f, 5.0f);
            RenderPage(_currentPage);
        }

        private void BtnZoomOut_Click(object? sender, EventArgs e)
        {
            _fitToWidth = false;
            _zoomLevel = Math.Max(_zoomLevel - 0.25f, 0.25f);
            RenderPage(_currentPage);
        }

        private void BtnFitWidth_Click(object? sender, EventArgs e)
        {
            _fitToWidth = true;
            RenderPage(_currentPage);
        }

        private void BtnFitPage_Click(object? sender, EventArgs e)
        {
            _fitToWidth = false;

            try
            {
                using (var library = DocLib.Instance)
                using (var docReader = library.GetDocReader(_pdfPath, new PageDimensions(1080, 1920)))
                using (var pageReader = docReader.GetPageReader(_currentPage))
                {
                    int width = pageReader.GetPageWidth();
                    int height = pageReader.GetPageHeight();

                    int availableWidth = panelMain.ClientSize.Width - 40;
                    int availableHeight = panelMain.ClientSize.Height - 40;

                    double widthRatio = (double)availableWidth / width;
                    double heightRatio = (double)availableHeight / height;
                    _zoomLevel = (float)Math.Min(widthRatio, heightRatio);
                }
            }
            catch
            {
                // If page reading fails, just use default zoom
            }

            RenderPage(_currentPage);
        }

        private void TxtPageNumber_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                if (int.TryParse(txtPageNumber.Text, out int pageNum))
                {
                    pageNum = Math.Max(1, Math.Min(pageNum, _totalPages));
                    RenderPage(pageNum - 1);
                }
                else
                {
                    txtPageNumber.Text = (_currentPage + 1).ToString();
                }
            }
        }

        private void PdfViewerForm_KeyDown(object? sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Left:
                case Keys.PageUp:
                    BtnPrevious_Click(null, EventArgs.Empty);
                    e.Handled = true;
                    break;
                case Keys.Right:
                case Keys.PageDown:
                    BtnNext_Click(null, EventArgs.Empty);
                    e.Handled = true;
                    break;
                case Keys.Home:
                    RenderPage(0);
                    e.Handled = true;
                    break;
                case Keys.End:
                    RenderPage(_totalPages - 1);
                    e.Handled = true;
                    break;
                case Keys.Add:
                case Keys.Oemplus:
                    if (e.Control)
                    {
                        BtnZoomIn_Click(null, EventArgs.Empty);
                        e.Handled = true;
                    }
                    break;
                case Keys.Subtract:
                case Keys.OemMinus:
                    if (e.Control)
                    {
                        BtnZoomOut_Click(null, EventArgs.Empty);
                        e.Handled = true;
                    }
                    break;
                case Keys.D0:
                    if (e.Control)
                    {
                        BtnFitWidth_Click(null, EventArgs.Empty);
                        e.Handled = true;
                    }
                    break;
            }
        }

        private void PictureBoxPage_MouseWheel(object? sender, MouseEventArgs e)
        {
            if (ModifierKeys == Keys.Control)
            {
                // Ctrl + Wheel = Zoom
                if (e.Delta > 0)
                {
                    BtnZoomIn_Click(null, EventArgs.Empty);
                }
                else
                {
                    BtnZoomOut_Click(null, EventArgs.Empty);
                }
            }
            else
            {
                // Mouse wheel alone = Change page
                if (e.Delta > 0)
                {
                    // Scroll up = Previous page
                    BtnPrevious_Click(null, EventArgs.Empty);
                }
                else
                {
                    // Scroll down = Next page
                    BtnNext_Click(null, EventArgs.Empty);
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                pictureBoxPage?.Image?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
