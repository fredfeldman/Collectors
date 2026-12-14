using SharpCompress.Archives;
using SharpCompress.Common;

namespace ComicBookCollector
{
    public partial class ComicReaderForm : Form
    {
        /// <summary>
        /// One page of the comic: either still-compressed image bytes (from an archive)
        /// or a file path (folder comics). Pages are decoded only when needed.
        /// </summary>
        private sealed class PageSource
        {
            public string Name { get; init; } = string.Empty;
            public byte[]? Bytes { get; init; }
            public string? FilePath { get; init; }
        }

        // How many pages either side of the current one stay decoded
        private const int DecodeWindow = 1;

        private ComicBook _comic;
        private List<PageSource> _pages = new();
        private readonly Dictionary<int, Image> _decodedPages = new();
        private readonly Dictionary<int, Task<Image?>> _pendingDecodes = new();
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

        private void LoadComicPages(bool startAtLastPage = false)
        {
            // Release the previous comic's pages (when moving to the next/previous comic)
            ReleasePages();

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
                bool isFile = !isFolder && File.Exists(_comic.FilePath);

                if (!isFolder && !isFile)
                {
                    MessageBox.Show("Comic file or folder not found. It may have been moved or deleted.", 
                        "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Close();
                    return;
                }

                int readErrors = isFolder ? LoadPagesFromFolder() : LoadPagesFromArchive();

                if (_pages.Count == 0)
                {
                    MessageBox.Show(
                        isFolder ? "No images found in the folder." : "No images found in the comic file.",
                        "No Valid Images",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    Close();
                    return;
                }

                DisplayPage(startAtLastPage ? _pages.Count - 1 : 0);

                if (readErrors > 0)
                {
                    MessageBox.Show(
                        $"Comic loaded with {_pages.Count} page(s).\n\n" +
                        $"Warning: {readErrors} image(s) could not be read from the comic file.",
                        "Comic Loaded with Warnings",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading comic: {ex.Message}", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
            }
        }

        private int LoadPagesFromFolder()
        {
            DebugLogger.Log($"Loading pages from folder: {_comic.FilePath}");

            // Only list the files here; each page is read and decoded when it is shown
            _pages = Directory.EnumerateFiles(_comic.FilePath, "*", SearchOption.TopDirectoryOnly)
                .Where(ImageHelpers.IsImageFile)
                .OrderBy(f => f, new NaturalStringComparer())
                .Select(f => new PageSource { Name = Path.GetFileName(f), FilePath = f })
                .ToList();

            return 0;
        }

        private int LoadPagesFromArchive()
        {
            DebugLogger.Log($"Loading pages from archive: {_comic.FilePath}");

            using var stream = File.OpenRead(_comic.FilePath);
            using var archive = ArchiveFactory.Open(stream);

            var imageEntries = archive.Entries
                .Where(e => !e.IsDirectory && ImageHelpers.IsImageFile(e.Key ?? string.Empty))
                .OrderBy(e => e.Key, new NaturalStringComparer())
                .ToList();

            // Keep the pages compressed (roughly the archive's size) instead of fully decoded bitmaps
            // (tens of MB each). Entries are read in order, which also suits solid RAR archives.
            var pages = new List<PageSource>(imageEntries.Count);
            int errorCount = 0;

            foreach (var entry in imageEntries)
            {
                try
                {
                    using var entryStream = entry.OpenEntryStream();
                    using var ms = entry.Size > 0 && entry.Size < int.MaxValue
                        ? new MemoryStream((int)entry.Size)
                        : new MemoryStream();
                    entryStream.CopyTo(ms);

                    if (ms.Length == 0)
                    {
                        DebugLogger.Log($"Skipping empty image: {entry.Key}");
                        errorCount++;
                        continue;
                    }

                    pages.Add(new PageSource { Name = entry.Key ?? "unknown", Bytes = ms.ToArray() });
                }
                catch (Exception ex)
                {
                    DebugLogger.LogException($"Error reading image {entry.Key}", ex);
                    errorCount++;
                }
            }

            _pages = pages;
            return errorCount;
        }

        // Thread-safe: decodes one page into a self-contained image
        private static Image? DecodePage(PageSource page)
        {
            try
            {
                byte[] bytes = page.Bytes ?? File.ReadAllBytes(page.FilePath!);
                return ImageHelpers.DecodeToImage(bytes, page.Name);
            }
            catch (Exception ex)
            {
                DebugLogger.LogException($"Error decoding page {page.Name}", ex);
                return null;
            }
        }

        private Image? GetDecodedPage(int pageIndex)
        {
            if (_decodedPages.TryGetValue(pageIndex, out var image))
                return image;

            Image? decoded;
            if (_pendingDecodes.Remove(pageIndex, out var pending))
            {
                // Prefetch already started: wait for it (it runs on the thread pool, so this cannot deadlock)
                decoded = pending.GetAwaiter().GetResult();
            }
            else
            {
                decoded = DecodePage(_pages[pageIndex]);
            }

            if (decoded != null)
            {
                _decodedPages[pageIndex] = decoded;
            }
            return decoded;
        }

        private void PrefetchPage(int pageIndex)
        {
            if (pageIndex < 0 || pageIndex >= _pages.Count ||
                _decodedPages.ContainsKey(pageIndex) || _pendingDecodes.ContainsKey(pageIndex))
                return;

            var page = _pages[pageIndex];
            _pendingDecodes[pageIndex] = Task.Run(() => DecodePage(page));
        }

        // Dispose decoded pages (and abandon prefetches) outside the window around the current page
        private void TrimDecodedPages(int centerPage)
        {
            foreach (var index in _decodedPages.Keys.Where(i => Math.Abs(i - centerPage) > DecodeWindow).ToList())
            {
                var image = _decodedPages[index];
                if (!ReferenceEquals(pictureBoxPage.Image, image))
                {
                    image.Dispose();
                    _decodedPages.Remove(index);
                }
            }

            foreach (var index in _pendingDecodes.Keys.Where(i => Math.Abs(i - centerPage) > DecodeWindow).ToList())
            {
                DisposeWhenDone(_pendingDecodes[index]);
                _pendingDecodes.Remove(index);
            }
        }

        private static void DisposeWhenDone(Task<Image?> task)
        {
            task.ContinueWith(t =>
            {
                if (t.Status == TaskStatus.RanToCompletion)
                    t.Result?.Dispose();
            }, TaskScheduler.Default);
        }

        private void ReleasePages()
        {
            pictureBoxPage.Image = null;

            foreach (var image in _decodedPages.Values)
            {
                image.Dispose();
            }
            _decodedPages.Clear();

            foreach (var pending in _pendingDecodes.Values)
            {
                DisposeWhenDone(pending);
            }
            _pendingDecodes.Clear();

            _pages = new List<PageSource>();
            _currentPage = 0;
        }

        private void DisplayPage(int pageIndex)
        {
            if (pageIndex < 0 || pageIndex >= _pages.Count)
                return;

            _currentPage = pageIndex;
            var image = GetDecodedPage(pageIndex);
            pictureBoxPage.Image = image;

            lblPageNumber.Text = image != null
                ? $"Page {_currentPage + 1} of {_pages.Count}"
                : $"Page {_currentPage + 1} of {_pages.Count} (could not be loaded)";
            btnPrevious.Enabled = _currentPage > 0;
            btnNext.Enabled = _currentPage < _pages.Count - 1;

            TrimDecodedPages(pageIndex);

            // Decode the neighbours in the background so turning the page is instant
            PrefetchPage(pageIndex + 1);
            PrefetchPage(pageIndex - 1);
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
            if (_currentPage < _pages.Count - 1)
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
            DisplayPage(_pages.Count - 1);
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
                if (_currentPage < _pages.Count - 1)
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
            LoadComicPages(startAtLastPage: true);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            ReleasePages();
            base.OnFormClosing(e);
        }
    }

    public class NaturalStringComparer : IComparer<string>
    {
        /// <summary>
        /// Compares strings with digit runs ordered by numeric value ("page2" &lt; "page10").
        /// Digit runs are compared without parsing, so arbitrarily long numbers cannot overflow
        /// and no substrings are allocated.
        /// </summary>
        public int Compare(string? x, string? y)
        {
            if (x == null && y == null) return 0;
            if (x == null) return -1;
            if (y == null) return 1;

            int x1 = 0, y1 = 0;
            while (x1 < x.Length && y1 < y.Length)
            {
                if (char.IsAsciiDigit(x[x1]) && char.IsAsciiDigit(y[y1]))
                {
                    int x2 = x1, y2 = y1;
                    while (x2 < x.Length && char.IsAsciiDigit(x[x2])) x2++;
                    while (y2 < y.Length && char.IsAsciiDigit(y[y2])) y2++;

                    // Ignore leading zeros, then the longer run is the larger number
                    int xs = x1, ys = y1;
                    while (xs < x2 - 1 && x[xs] == '0') xs++;
                    while (ys < y2 - 1 && y[ys] == '0') ys++;

                    int xLen = x2 - xs, yLen = y2 - ys;
                    if (xLen != yLen) return xLen.CompareTo(yLen);

                    int digits = x.AsSpan(xs, xLen).SequenceCompareTo(y.AsSpan(ys, yLen));
                    if (digits != 0) return digits;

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
