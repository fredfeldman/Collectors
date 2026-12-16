using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using SharpCompress.Archives;

namespace ComicBookCollector
{
    public partial class ComicReaderWindow : Window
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
        private readonly Dictionary<int, Task<BitmapSource?>> _decodes = new();
        private int _currentPage;
        private readonly List<ComicBook>? _comicList;
        private int _currentComicIndex;
        private int _loadGeneration;
        private bool _isLoading;

        public ComicReaderWindow(ComicBook comic, List<ComicBook>? comicList = null, int currentIndex = -1)
        {
            InitializeComponent();
            _comic = comic;
            _comicList = comicList;
            _currentComicIndex = currentIndex;
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e) => await LoadComicPagesAsync();

        private void Window_Closed(object? sender, EventArgs e)
        {
            _loadGeneration++;
            ReleasePages();
        }

        private async Task LoadComicPagesAsync(bool startAtLastPage = false)
        {
            // Release the previous comic's pages (when moving to the next/previous comic)
            ReleasePages();
            int generation = ++_loadGeneration;
            var comic = _comic;
            Title = $"Comic Reader - {comic.Title} #{comic.IssueNumber}";
            ComicTitleText.Text = $"{comic.Title} #{comic.IssueNumber}";

            try
            {
                if (string.IsNullOrEmpty(comic.FilePath))
                {
                    Dialogs.Error(this, "Comic path not specified.", "Invalid Path");
                    Close();
                    return;
                }

                bool isFolder = Directory.Exists(comic.FilePath);
                bool isFile = !isFolder && File.Exists(comic.FilePath);

                if (!isFolder && !isFile)
                {
                    Dialogs.Error(this, "Comic file or folder not found. It may have been moved or deleted.", "Not Found");
                    Close();
                    return;
                }

                _isLoading = true;
                LoadingText.Visibility = Visibility.Visible;
                PageText.Text = "Loading...";

                // Reading the archive can take a while: do it off the UI thread
                var (pages, readErrors) = await Task.Run(() => isFolder ? LoadPagesFromFolder(comic.FilePath) : LoadPagesFromArchive(comic.FilePath));
                if (generation != _loadGeneration)
                    return;

                _isLoading = false;
                _pages = pages;

                if (_pages.Count == 0)
                {
                    Dialogs.Error(this,
                        isFolder ? "No images found in the folder." : "No images found in the comic file.",
                        "No Valid Images");
                    Close();
                    return;
                }

                await DisplayPageAsync(startAtLastPage ? _pages.Count - 1 : 0);

                if (readErrors > 0)
                {
                    Dialogs.Warn(this,
                        $"Comic loaded with {_pages.Count} page(s).\n\n" +
                        $"Warning: {readErrors} image(s) could not be read from the comic file.",
                        "Comic Loaded with Warnings");
                }
            }
            catch (Exception ex)
            {
                if (generation != _loadGeneration)
                    return;
                DebugLogger.LogException($"Loading comic {comic.FilePath}", ex);
                Dialogs.Error(this, $"Error loading comic: {ex.Message}", "Error");
                Close();
            }
            finally
            {
                if (generation == _loadGeneration)
                {
                    _isLoading = false;
                    LoadingText.Visibility = Visibility.Collapsed;
                }
            }
        }

        private static (List<PageSource>, int) LoadPagesFromFolder(string folderPath)
        {
            DebugLogger.Log($"Loading pages from folder: {folderPath}");

            // Only list the files here; each page is read and decoded when it is shown
            var pages = Directory.EnumerateFiles(folderPath, "*", SearchOption.TopDirectoryOnly)
                .Where(ImageHelpers.IsImageFile)
                .OrderBy(f => f, new NaturalStringComparer())
                .Select(f => new PageSource { Name = Path.GetFileName(f), FilePath = f })
                .ToList();

            return (pages, 0);
        }

        private static (List<PageSource>, int) LoadPagesFromArchive(string archivePath)
        {
            DebugLogger.Log($"Loading pages from archive: {archivePath}");

            using var stream = File.OpenRead(archivePath);
            using var archive = ArchiveFactory.OpenArchive(stream, new SharpCompress.Readers.ReaderOptions());

            var imageEntries = archive.Entries
                .Where(e => !e.IsDirectory && ImageHelpers.IsImageFile(e.Key ?? string.Empty))
                .OrderBy(e => e.Key ?? string.Empty, new NaturalStringComparer())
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

            return (pages, errorCount);
        }

        // Thread-safe: decodes one page into a frozen bitmap
        private static BitmapSource? DecodePage(PageSource page)
        {
            try
            {
                byte[] bytes = page.Bytes ?? File.ReadAllBytes(page.FilePath!);
                return ImageHelpers.DecodeToBitmapSource(bytes);
            }
            catch (Exception ex)
            {
                DebugLogger.LogException($"Error decoding page {page.Name}", ex);
                return null;
            }
        }

        /// <summary>Starts (or reuses) the background decode of a page.</summary>
        private Task<BitmapSource?> GetDecodeTask(int pageIndex)
        {
            if (!_decodes.TryGetValue(pageIndex, out var task))
            {
                var page = _pages[pageIndex];
                task = Task.Run(() => DecodePage(page));
                _decodes[pageIndex] = task;
            }
            return task;
        }

        private async Task DisplayPageAsync(int pageIndex)
        {
            if (pageIndex < 0 || pageIndex >= _pages.Count)
                return;

            _currentPage = pageIndex;
            int generation = _loadGeneration;
            UpdateNavigation();

            var decodeTask = GetDecodeTask(pageIndex);
            if (!decodeTask.IsCompleted)
                LoadingText.Visibility = Visibility.Visible;

            var image = await decodeTask;

            // The user may have turned the page (or closed the comic) while this one decoded
            if (generation != _loadGeneration || pageIndex != _currentPage)
                return;

            LoadingText.Visibility = Visibility.Collapsed;
            PageImage.Source = image;
            PageText.Text = image != null
                ? $"Page {_currentPage + 1} of {_pages.Count}"
                : $"Page {_currentPage + 1} of {_pages.Count} (could not be loaded)";

            // Drop decoded pages outside the window; decode the neighbours so turning the page is instant
            foreach (int index in _decodes.Keys.Where(i => Math.Abs(i - pageIndex) > DecodeWindow).ToList())
                _decodes.Remove(index);
            if (pageIndex + 1 < _pages.Count)
                _ = GetDecodeTask(pageIndex + 1);
            if (pageIndex > 0)
                _ = GetDecodeTask(pageIndex - 1);
        }

        private void UpdateNavigation()
        {
            PageText.Text = $"Page {_currentPage + 1} of {_pages.Count}";
            bool hasNextComic = _comicList != null && _currentComicIndex >= 0 && _currentComicIndex < _comicList.Count - 1;
            FirstButton.IsEnabled = PreviousButton.IsEnabled = _currentPage > 0;
            NextButton.IsEnabled = _currentPage < _pages.Count - 1 || hasNextComic;
            LastButton.IsEnabled = _currentPage < _pages.Count - 1;
        }

        private void ReleasePages()
        {
            PageImage.Source = null;
            _decodes.Clear(); // in-flight decodes finish on the pool and are then collected
            _pages = new List<PageSource>();
            _currentPage = 0;
        }

        // ===== Navigation =====

        private async void GoPrevious()
        {
            if (_isLoading)
                return;
            if (_currentPage > 0)
                await DisplayPageAsync(_currentPage - 1);
            else if (_comicList != null && _currentComicIndex > 0)
                await LoadAdjacentComicAsync(-1);
        }

        private async void GoNext()
        {
            if (_isLoading)
                return;
            if (_currentPage < _pages.Count - 1)
                await DisplayPageAsync(_currentPage + 1);
            else if (_comicList != null && _currentComicIndex >= 0 && _currentComicIndex < _comicList.Count - 1)
                await LoadAdjacentComicAsync(+1); // past the last page: next comic
        }

        private async Task LoadAdjacentComicAsync(int direction)
        {
            _currentComicIndex += direction;
            _comic = _comicList![_currentComicIndex];
            // Going back opens the previous comic at its last page
            await LoadComicPagesAsync(startAtLastPage: direction < 0);
        }

        private void Previous_Click(object sender, RoutedEventArgs e)
        {
            // The button only pages within the comic (as before); the wheel also crosses comics
            if (_currentPage > 0)
                GoPrevious();
        }

        private void Next_Click(object sender, RoutedEventArgs e) => GoNext();

        private async void First_Click(object sender, RoutedEventArgs e) => await DisplayPageAsync(0);

        private async void Last_Click(object sender, RoutedEventArgs e) => await DisplayPageAsync(_pages.Count - 1);

        private async void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.Left:
                case Key.PageUp:
                    if (_currentPage > 0)
                        GoPrevious();
                    break;
                case Key.Right:
                case Key.PageDown:
                case Key.Space:
                    GoNext();
                    break;
                case Key.Home:
                    await DisplayPageAsync(0);
                    break;
                case Key.End:
                    await DisplayPageAsync(_pages.Count - 1);
                    break;
                case Key.Escape:
                    Close();
                    break;
                default:
                    return;
            }
            e.Handled = true;
        }

        private void Window_MouseWheel(object sender, MouseWheelEventArgs e)
        {
            // Wheel up = previous page (or previous comic), wheel down = next page (or next comic)
            if (e.Delta > 0)
                GoPrevious();
            else if (e.Delta < 0)
                GoNext();
            e.Handled = true;
        }
    }
}
