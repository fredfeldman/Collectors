using System.Collections.Concurrent;
using System.Windows.Media.Imaging;
using SkiaSharp;

namespace ComicBookCollector
{
    /// <summary>
    /// Thumbnail pipeline: in-memory LRU of frozen bitmaps -> persistent disk cache -> scaled decode.
    /// All members are thread-safe.
    ///
    /// Unlike the GDI+ version, evicted bitmaps are never disposed: WPF bitmaps are garbage collected,
    /// so a thumbnail that is still on screen stays valid after it leaves the LRU (no pinning needed).
    /// </summary>
    public sealed class ThumbnailService
    {
        private const int MaxEntries = 2000;
        private const long MaxMemoryBytes = 500L * 1024 * 1024;

        private sealed record Entry(string Key, BitmapSource Image, long Size);

        private readonly object _lock = new();
        private readonly Dictionary<string, LinkedListNode<Entry>> _entries = new();
        private readonly LinkedList<Entry> _lru = new(); // first = least recently used
        private long _memoryBytes;

        public ThumbnailDiskCache DiskCache { get; }
        public int Hits { get; private set; }
        public int Misses { get; private set; }
        public int Evictions { get; private set; }

        public ThumbnailService(ThumbnailDiskCache diskCache)
        {
            DiskCache = diskCache;
        }

        public int MemoryCount { get { lock (_lock) return _entries.Count; } }
        public long MemoryBytes { get { lock (_lock) return _memoryBytes; } }

        // Same key as the WinForms version: cover path + pixel size
        private static string Key(string path, int width, int height) => $"{path}_{width}x{height}";

        /// <summary>Memory cache lookup only (no I/O).</summary>
        public BitmapSource? TryGetCached(string path, int width, int height)
        {
            lock (_lock)
            {
                if (_entries.TryGetValue(Key(path, width, height), out var node))
                {
                    Hits++;
                    _lru.Remove(node);
                    _lru.AddLast(node);
                    return node.Value.Image;
                }
                return null;
            }
        }

        public bool IsCached(string path, int width, int height)
        {
            lock (_lock)
                return _entries.ContainsKey(Key(path, width, height));
        }

        private void Add(string key, BitmapSource image)
        {
            long size = (long)image.PixelWidth * image.PixelHeight * 4;
            lock (_lock)
            {
                if (_entries.ContainsKey(key))
                    return;

                while (_lru.First != null && (_entries.Count >= MaxEntries || _memoryBytes + size > MaxMemoryBytes))
                {
                    var oldest = _lru.First;
                    _lru.RemoveFirst();
                    _entries.Remove(oldest.Value.Key);
                    _memoryBytes -= oldest.Value.Size;
                    Evictions++;
                }

                _entries[key] = _lru.AddLast(new Entry(key, image, size));
                _memoryBytes += size;
            }
        }

        public enum LoadStatus { Loaded, Missing, Failed }

        /// <summary>
        /// Returns the thumbnail from memory, the disk cache, or a fresh scaled decode (written to the
        /// disk cache). Safe to call from worker threads.
        /// </summary>
        public (BitmapSource? Image, LoadStatus Status) GetOrCreate(string path, int width, int height)
        {
            var cached = TryGetCached(path, width, height);
            if (cached != null)
                return (cached, LoadStatus.Loaded);

            lock (_lock) Misses++;

            if (string.IsNullOrEmpty(path) || !File.Exists(path))
                return (null, LoadStatus.Missing);

            try
            {
                using var _ = PerformanceProfiler.Instance.Profile("Image.CreateThumbnail");

                var image = DiskCache.TryGetFromCache(path, width, height);
                if (image == null)
                {
                    using var resized = GenerateThumbnailBitmap(path, width, height);
                    if (resized != null)
                        image = ImageHelpers.ToBitmapSource(resized);
                }

                if (image == null)
                    return (null, LoadStatus.Failed);

                Add(Key(path, width, height), image);
                return (image, LoadStatus.Loaded);
            }
            catch (Exception ex)
            {
                DebugLogger.LogException($"Error creating thumbnail from {path}", ex);
                return (null, LoadStatus.Failed);
            }
        }

        /// <summary>
        /// Loads many thumbnails in parallel (call from a worker thread). Returns the result per path.
        /// </summary>
        public Dictionary<string, (BitmapSource? Image, LoadStatus Status)> LoadMany(
            IReadOnlyCollection<string> paths, int width, int height, CancellationToken cancellationToken = default)
        {
            using var _ = PerformanceProfiler.Instance.Profile("Page.PreloadThumbnails");
            var results = new ConcurrentDictionary<string, (BitmapSource?, LoadStatus)>();

            try
            {
                Parallel.ForEach(paths.Distinct(),
                    new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount, CancellationToken = cancellationToken },
                    path => results[path] = GetOrCreate(path, width, height));
            }
            catch (OperationCanceledException)
            {
                // Partial results are still useful (they are in the memory cache too)
            }

            return new Dictionary<string, (BitmapSource?, LoadStatus)>(results);
        }

        /// <summary>
        /// Decodes (with native downscaling), resizes, and saves the thumbnail to the disk cache as JPEG.
        /// Thread-safe. The caller disposes the returned bitmap.
        /// </summary>
        public SKBitmap? GenerateThumbnailBitmap(string imagePath, int targetWidth, int targetHeight)
        {
            var resized = ImageHelpers.DecodeScaledToFit(imagePath, targetWidth, targetHeight);
            if (resized == null)
                return null;

            // JPEG has no alpha channel: flatten onto white so transparent covers do not turn black
            var info = new SKImageInfo(resized.Width, resized.Height, SKColorType.Bgra8888, SKAlphaType.Premul);
            using (var surface = SKSurface.Create(info))
            {
                surface.Canvas.Clear(SKColors.White);
                surface.Canvas.DrawBitmap(resized, 0, 0);

                using var skImage = surface.Snapshot();
                using var data = skImage.Encode(SKEncodedImageFormat.Jpeg, 90);
                if (data != null)
                {
                    DiskCache.SaveToCache(imagePath, targetWidth, targetHeight, data.ToArray());
                }
            }

            return resized;
        }

        /// <summary>Drops every in-memory thumbnail (the disk cache is untouched).</summary>
        public void ClearMemory()
        {
            lock (_lock)
            {
                if (Hits + Misses > 0)
                {
                    double hitRate = (double)Hits / (Hits + Misses) * 100;
                    DebugLogger.Log($"Cache statistics before clear - Hits: {Hits}, Misses: {Misses}, Hit rate: {hitRate:F1}%, Evictions: {Evictions}");
                }

                _entries.Clear();
                _lru.Clear();
                _memoryBytes = 0;
                Hits = Misses = Evictions = 0;
            }
        }
    }
}
