using SharpCompress.Archives;
using SharpCompress.Common;
using SkiaSharp;

namespace ComicBookCollector
{
    public partial class ComicReaderForm : Form
    {
        private ComicBook _comic;
        private List<string> _imageFiles = new();
        private List<Image> _loadedImages = new();
        private int _currentPage = 0;
        private List<ComicBook>? _comicList;
        private int _currentComicIndex = -1;

        public ComicReaderForm(ComicBook comic, List<ComicBook>? comicList = null, int currentIndex = -1)
        {
            _comic = comic;
            _comicList = comicList;
            _currentComicIndex = currentIndex;
            InitializeComponent();

            // Enable mouse wheel event handling
            this.MouseWheel += ComicReaderForm_MouseWheel;

            LoadComicPages();
        }

        private Image? LoadImageFromStream(Stream stream, string fileName)
        {
            try
            {
                // Check if it's a WebP file by extension or by trying SkiaSharp first for all formats
                string ext = Path.GetExtension(fileName).ToLower();

                if (ext == ".webp")
                {
                    // Use SkiaSharp for WebP
                    using var skBitmap = SKBitmap.Decode(stream);
                    if (skBitmap == null)
                    {
                        DebugLogger.Log($"SkiaSharp failed to decode WebP: {fileName}");
                        return null;
                    }

                    // Convert SKBitmap to System.Drawing.Bitmap
                    var bitmap = new Bitmap(skBitmap.Width, skBitmap.Height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
                    var bmpData = bitmap.LockBits(
                        new Rectangle(0, 0, bitmap.Width, bitmap.Height),
                        System.Drawing.Imaging.ImageLockMode.WriteOnly,
                        bitmap.PixelFormat);

                    // Copy pixels from SKBitmap to Bitmap
                    IntPtr ptr = skBitmap.GetPixels();
                    int bytes = skBitmap.Width * skBitmap.Height * 4;
                    byte[] pixelData = new byte[bytes];
                    System.Runtime.InteropServices.Marshal.Copy(ptr, pixelData, 0, bytes);
                    System.Runtime.InteropServices.Marshal.Copy(pixelData, 0, bmpData.Scan0, bytes);

                    bitmap.UnlockBits(bmpData);
                    return bitmap;
                }
                else
                {
                    // Use standard Image.FromStream for other formats (jpg, png, bmp, gif)
                    return Image.FromStream(stream, useEmbeddedColorManagement: false, validateImageData: true);
                }
            }
            catch (Exception ex)
            {
                DebugLogger.LogException($"Error loading image {fileName}", ex);
                return null;
            }
        }

        private void LoadComicPages()
        {
            try
            {
                if (string.IsNullOrEmpty(_comic.FilePath))
                {
                    MessageBox.Show("Comic path not specified.", 
                        "Invalid Path", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Close();
                    return;
                }

                // Check if FilePath is a directory (folder-based comic) or file (archive)
                bool isFolder = Directory.Exists(_comic.FilePath);
                bool isFile = File.Exists(_comic.FilePath);

                if (!isFolder && !isFile)
                {
                    MessageBox.Show("Comic file or folder not found. It may have been moved or deleted.", 
                        "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Close();
                    return;
                }

                if (isFolder)
                {
                    LoadPagesFromFolder();
                }
                else
                {
                    LoadPagesFromArchive();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading comic: {ex.Message}", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
            }
        }

        private void LoadPagesFromFolder()
        {
            DebugLogger.Log($"Loading pages from folder: {_comic.FilePath}");

            // Get all image files from the folder
            var imageFiles = Directory.GetFiles(_comic.FilePath, "*.*", SearchOption.TopDirectoryOnly)
                .Where(f => IsImageFile(Path.GetFileName(f)))
                .OrderBy(f => f, new NaturalStringComparer())
                .ToList();

            int successCount = 0;
            int errorCount = 0;

            foreach (var imagePath in imageFiles)
            {
                try
                {
                    var loadedImage = LoadImageFromFile(imagePath);

                    if (loadedImage == null)
                    {
                        DebugLogger.Log($"Failed to load image: {Path.GetFileName(imagePath)}");
                        errorCount++;
                        continue;
                    }

                    // Validate the image has valid dimensions
                    if (loadedImage.Width <= 0 || loadedImage.Height <= 0)
                    {
                        DebugLogger.Log($"Skipping invalid dimensions image: {Path.GetFileName(imagePath)}");
                        loadedImage.Dispose();
                        errorCount++;
                        continue;
                    }

                    _loadedImages.Add(loadedImage);
                    successCount++;
                }
                catch (Exception ex)
                {
                    DebugLogger.LogException($"Error loading image {Path.GetFileName(imagePath)}", ex);
                    errorCount++;
                }
            }

            if (_loadedImages.Count > 0)
            {
                DisplayPage(0);

                if (errorCount > 0)
                {
                    MessageBox.Show(
                        $"Comic loaded with {successCount} page(s).\n\n" +
                        $"Warning: {errorCount} image(s) could not be loaded (corrupted or invalid format).",
                        "Comic Loaded with Warnings",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show(
                    imageFiles.Count > 0 
                        ? "All images in the folder are corrupted or in an unsupported format." 
                        : "No images found in the folder.", 
                    "No Valid Images", 
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Error);
                Close();
            }
        }

        private void LoadPagesFromArchive()
        {
            DebugLogger.Log($"Loading pages from archive: {_comic.FilePath}");

            using var stream = File.OpenRead(_comic.FilePath);
            using var archive = ArchiveFactory.Open(stream);

            var imageEntries = archive.Entries
                .Where(e => !e.IsDirectory && IsImageFile(e.Key ?? string.Empty))
                .OrderBy(e => e.Key, new NaturalStringComparer())
                .ToList();

            int successCount = 0;
            int errorCount = 0;

            foreach (var entry in imageEntries)
            {
                try
                {
                    using var entryStream = entry.OpenEntryStream();
                    var ms = new MemoryStream();
                    entryStream.CopyTo(ms);
                    ms.Position = 0;

                    // Validate the stream has data
                    if (ms.Length == 0)
                    {
                        DebugLogger.Log($"Skipping empty image: {entry.Key}");
                        errorCount++;
                        ms.Dispose();
                        continue;
                    }

                    // Try to create the image with error handling
                    try
                    {
                        var loadedImage = LoadImageFromStream(ms, entry.Key ?? "unknown");

                        if (loadedImage == null)
                        {
                            DebugLogger.Log($"Failed to load image: {entry.Key}");
                            errorCount++;
                            ms.Dispose();
                            continue;
                        }

                        // Validate the image has valid dimensions
                        if (loadedImage.Width <= 0 || loadedImage.Height <= 0)
                        {
                            DebugLogger.Log($"Skipping invalid dimensions image: {entry.Key}");
                            loadedImage.Dispose();
                            errorCount++;
                            ms.Dispose();
                            continue;
                        }

                        _loadedImages.Add(loadedImage);
                        successCount++;
                    }
                    catch (ArgumentException ex)
                    {
                        DebugLogger.LogException($"Invalid image format in {entry.Key}", ex);
                        errorCount++;
                    }
                    finally
                    {
                        ms.Dispose();
                    }
                }
                catch (Exception ex)
                {
                    DebugLogger.LogException($"Error loading image {entry.Key}", ex);
                    errorCount++;
                }
            }

            if (_loadedImages.Count > 0)
            {
                DisplayPage(0);

                if (errorCount > 0)
                {
                    MessageBox.Show(
                        $"Comic loaded with {successCount} page(s).\n\n" +
                        $"Warning: {errorCount} image(s) could not be loaded (corrupted or invalid format).",
                        "Comic Loaded with Warnings",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show(
                    imageEntries.Count > 0 
                        ? "All images in the comic file are corrupted or in an unsupported format." 
                        : "No images found in the comic file.", 
                    "No Valid Images", 
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Error);
                Close();
            }
        }

        private Image? LoadImageFromFile(string filePath)
        {
            try
            {
                string ext = Path.GetExtension(filePath).ToLower();

                if (ext == ".webp")
                {
                    // Use SkiaSharp for WebP
                    using var skBitmap = SKBitmap.Decode(filePath);
                    if (skBitmap == null)
                    {
                        DebugLogger.Log($"SkiaSharp failed to decode WebP: {filePath}");
                        return null;
                    }

                    // Convert SKBitmap to System.Drawing.Bitmap
                    var bitmap = new Bitmap(skBitmap.Width, skBitmap.Height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
                    var bmpData = bitmap.LockBits(
                        new Rectangle(0, 0, bitmap.Width, bitmap.Height),
                        System.Drawing.Imaging.ImageLockMode.WriteOnly,
                        bitmap.PixelFormat);

                    IntPtr ptr = skBitmap.GetPixels();
                    int bytes = skBitmap.Width * skBitmap.Height * 4;
                    byte[] pixelData = new byte[bytes];
                    System.Runtime.InteropServices.Marshal.Copy(ptr, pixelData, 0, bytes);
                    System.Runtime.InteropServices.Marshal.Copy(pixelData, 0, bmpData.Scan0, bytes);

                    bitmap.UnlockBits(bmpData);
                    return bitmap;
                }
                else
                {
                    // Use standard Image.FromFile for other formats
                    return Image.FromFile(filePath);
                }
            }
            catch (Exception ex)
            {
                DebugLogger.LogException($"Error loading image file {filePath}", ex);
                return null;
            }
        }

        private void DisplayPage(int pageIndex)
        {
            if (pageIndex < 0 || pageIndex >= _loadedImages.Count)
                return;

            _currentPage = pageIndex;
            pictureBoxPage.Image = _loadedImages[_currentPage];
            lblPageNumber.Text = $"Page {_currentPage + 1} of {_loadedImages.Count}";
            btnPrevious.Enabled = _currentPage > 0;
            btnNext.Enabled = _currentPage < _loadedImages.Count - 1;
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (_currentPage > 0)
            {
                DisplayPage(_currentPage - 1);
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (_currentPage < _loadedImages.Count - 1)
            {
                DisplayPage(_currentPage + 1);
            }
            else if (_comicList != null && _currentComicIndex >= 0 && _currentComicIndex < _comicList.Count - 1)
            {
                // At the last page of current comic, load next comic
                LoadNextComic();
            }
        }

        private void btnFirstPage_Click(object sender, EventArgs e)
        {
            DisplayPage(0);
        }

        private void btnLastPage_Click(object sender, EventArgs e)
        {
            DisplayPage(_loadedImages.Count - 1);
        }

        private void ComicReaderForm_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Left:
                case Keys.PageUp:
                    btnPrevious_Click(sender, e);
                    break;
                case Keys.Right:
                case Keys.PageDown:
                case Keys.Space:
                    btnNext_Click(sender, e);
                    break;
                case Keys.Home:
                    btnFirstPage_Click(sender, e);
                    break;
                case Keys.End:
                    btnLastPage_Click(sender, e);
                    break;
                case Keys.Escape:
                    Close();
                    break;
            }
        }

        private void ComicReaderForm_MouseWheel(object? sender, MouseEventArgs e)
        {
            // Mouse wheel up (positive delta) = previous page
            // Mouse wheel down (negative delta) = next page
            if (e.Delta > 0)
            {
                // Scroll up - go to previous page or previous comic
                if (_currentPage > 0)
                {
                    DisplayPage(_currentPage - 1);
                }
                else if (_comicList != null && _currentComicIndex > 0)
                {
                    LoadPreviousComic();
                }
            }
            else if (e.Delta < 0)
            {
                // Scroll down - go to next page or next comic
                if (_currentPage < _loadedImages.Count - 1)
                {
                    DisplayPage(_currentPage + 1);
                }
                else if (_comicList != null && _currentComicIndex >= 0 && _currentComicIndex < _comicList.Count - 1)
                {
                    LoadNextComic();
                }
            }
        }

        private void LoadNextComic()
        {
            if (_comicList == null || _currentComicIndex < 0 || _currentComicIndex >= _comicList.Count - 1)
                return;

            _currentComicIndex++;
            _comic = _comicList[_currentComicIndex];
            LoadComicPages();
        }

        private void LoadPreviousComic()
        {
            if (_comicList == null || _currentComicIndex <= 0)
                return;

            _currentComicIndex--;
            _comic = _comicList[_currentComicIndex];

            // Load the comic and go to the last page
            LoadComicPages();
            if (_loadedImages.Count > 0)
            {
                DisplayPage(_loadedImages.Count - 1);
            }
        }

        private bool IsImageFile(string fileName)
        {
            string ext = Path.GetExtension(fileName).ToLower();
            return ext == ".jpg" || ext == ".jpeg" || ext == ".png" || 
                   ext == ".bmp" || ext == ".gif" || ext == ".webp";
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            foreach (var image in _loadedImages)
            {
                image.Dispose();
            }
            _loadedImages.Clear();
            base.OnFormClosing(e);
        }
    }

    public class NaturalStringComparer : IComparer<string>
    {
        public int Compare(string? x, string? y)
        {
            if (x == null && y == null) return 0;
            if (x == null) return -1;
            if (y == null) return 1;

            int x1 = 0, y1 = 0;
            while (x1 < x.Length && y1 < y.Length)
            {
                if (char.IsDigit(x[x1]) && char.IsDigit(y[y1]))
                {
                    int x2 = x1, y2 = y1;
                    while (x2 < x.Length && char.IsDigit(x[x2])) x2++;
                    while (y2 < y.Length && char.IsDigit(y[y2])) y2++;

                    int xNum = int.Parse(x.Substring(x1, x2 - x1));
                    int yNum = int.Parse(y.Substring(y1, y2 - y1));

                    if (xNum != yNum) return xNum.CompareTo(yNum);

                    x1 = x2;
                    y1 = y2;
                }
                else
                {
                    if (x[x1] != y[y1])
                        return x[x1].CompareTo(y[y1]);
                    x1++;
                    y1++;
                }
            }

            return x.Length.CompareTo(y.Length);
        }
    }
}
