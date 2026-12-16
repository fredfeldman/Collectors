using Docnet.Core.Readers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace MagazineCollector
{
    public partial class PdfViewerWindow : Window
    {
        private enum FitMode { None, Width, Page }

        private const double PagePadding = 40;

        private readonly IDocReader _docReader;
        private readonly int _totalPages;
        private int _currentPage;
        private double _zoomLevel = 1.0;
        private FitMode _fitMode = FitMode.Page;
        private BitmapSource? _currentBitmap;

        /// <summary>
        /// Opens the PDF. Throws if the file is missing, unreadable or has no pages.
        /// </summary>
        public PdfViewerWindow(string pdfPath)
        {
            InitializeComponent();

            if (!File.Exists(pdfPath))
                throw new FileNotFoundException("PDF file not found.", pdfPath);

            _docReader = PdfRendering.OpenDocument(pdfPath);
            _totalPages = _docReader.GetPageCount();
            if (_totalPages == 0)
            {
                _docReader.Dispose();
                throw new InvalidOperationException("PDF has no pages.");
            }

            lblPageInfo.Text = $"of {_totalPages}";
            Loaded += (_, _) => RenderPage(0);
        }

        protected override void OnClosed(EventArgs e)
        {
            _docReader.Dispose();
            base.OnClosed(e);
        }

        private void RenderPage(int pageIndex)
        {
            if (pageIndex < 0 || pageIndex >= _totalPages)
                return;

            try
            {
                Mouse.OverrideCursor = Cursors.Wait;
                _currentBitmap = PdfRendering.RenderPage(_docReader, pageIndex);
                pageImage.Source = _currentBitmap;
                _currentPage = pageIndex;
                txtPageNumber.Text = (_currentPage + 1).ToString();

                ApplyZoom();
                scrollViewer.ScrollToHome();
                UpdateNavigationButtons();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Error rendering page: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                Mouse.OverrideCursor = null;
            }
        }

        /// <summary>
        /// Sizes the page image for the current zoom / fit mode. Scaling is done by WPF,
        /// so zooming doesn't need to re-render the page.
        /// </summary>
        private void ApplyZoom()
        {
            if (_currentBitmap == null)
                return;

            double width = _currentBitmap.PixelWidth;
            double height = _currentBitmap.PixelHeight;
            double availableWidth = Math.Max(1, scrollViewer.ViewportWidth - PagePadding);
            double availableHeight = Math.Max(1, scrollViewer.ViewportHeight - PagePadding);

            if (_fitMode == FitMode.Width)
                _zoomLevel = availableWidth / width;
            else if (_fitMode == FitMode.Page)
                _zoomLevel = Math.Min(availableWidth / width, availableHeight / height);

            pageImage.Width = width * _zoomLevel;
            pageImage.Height = height * _zoomLevel;
            lblZoom.Text = $"{_zoomLevel * 100:0}%";
        }

        private void UpdateNavigationButtons()
        {
            btnPrevious.IsEnabled = _currentPage > 0;
            btnNext.IsEnabled = _currentPage < _totalPages - 1;
        }

        private void Previous_Click(object sender, RoutedEventArgs e) => GoToPage(_currentPage - 1);

        private void Next_Click(object sender, RoutedEventArgs e) => GoToPage(_currentPage + 1);

        private void GoToPage(int pageIndex)
        {
            if (pageIndex >= 0 && pageIndex < _totalPages && pageIndex != _currentPage)
                RenderPage(pageIndex);
        }

        private void ZoomIn_Click(object sender, RoutedEventArgs e) => SetZoom(_zoomLevel + 0.25);

        private void ZoomOut_Click(object sender, RoutedEventArgs e) => SetZoom(_zoomLevel - 0.25);

        private void SetZoom(double zoom)
        {
            _fitMode = FitMode.None;
            _zoomLevel = Math.Clamp(zoom, 0.25, 5.0);
            ApplyZoom();
        }

        private void FitWidth_Click(object sender, RoutedEventArgs e)
        {
            _fitMode = FitMode.Width;
            ApplyZoom();
        }

        private void FitPage_Click(object sender, RoutedEventArgs e)
        {
            _fitMode = FitMode.Page;
            ApplyZoom();
        }

        private void ScrollViewer_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (_fitMode != FitMode.None)
                ApplyZoom();
        }

        private void PageNumber_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.Enter)
                return;

            e.Handled = true;
            if (int.TryParse(txtPageNumber.Text, out int pageNum))
                RenderPage(Math.Clamp(pageNum, 1, _totalPages) - 1);
            else
                txtPageNumber.Text = (_currentPage + 1).ToString();
        }

        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            bool ctrl = Keyboard.Modifiers.HasFlag(ModifierKeys.Control);
            bool inTextBox = e.OriginalSource is TextBox;

            switch (e.Key)
            {
                case Key.Left when !inTextBox:
                case Key.PageUp:
                    GoToPage(_currentPage - 1);
                    e.Handled = true;
                    break;
                case Key.Right when !inTextBox:
                case Key.PageDown:
                    GoToPage(_currentPage + 1);
                    e.Handled = true;
                    break;
                case Key.Home when !inTextBox:
                    GoToPage(0);
                    e.Handled = true;
                    break;
                case Key.End when !inTextBox:
                    GoToPage(_totalPages - 1);
                    e.Handled = true;
                    break;
                case Key.Add or Key.OemPlus when ctrl:
                    SetZoom(_zoomLevel + 0.25);
                    e.Handled = true;
                    break;
                case Key.Subtract or Key.OemMinus when ctrl:
                    SetZoom(_zoomLevel - 0.25);
                    e.Handled = true;
                    break;
                case Key.D0 or Key.NumPad0 when ctrl:
                    FitWidth_Click(sender, e);
                    e.Handled = true;
                    break;
                case Key.Escape:
                    Close();
                    e.Handled = true;
                    break;
            }
        }

        private void ScrollViewer_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            e.Handled = true;

            if (Keyboard.Modifiers.HasFlag(ModifierKeys.Control))
            {
                // Ctrl + wheel = zoom
                SetZoom(_zoomLevel + (e.Delta > 0 ? 0.25 : -0.25));
            }
            else
            {
                // Wheel alone = change page
                GoToPage(_currentPage + (e.Delta > 0 ? -1 : 1));
            }
        }
    }
}
