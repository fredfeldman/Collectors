using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Media.Imaging;

namespace ComicBookCollector
{
    /// <summary>
    /// Manages persistent disk cache for thumbnail images to survive app restarts.
    /// Uses MD5 hash of (filepath + size + modification date) as cache key, so an edited
    /// source image automatically gets a new entry (stale entries age out via LRU cleanup).
    ///
    /// The cache owns its directory exclusively: cleanup only ever deletes files that
    /// match the cache's own naming pattern.
    /// </summary>
    public class ThumbnailDiskCache
    {
        private const string CacheExtension = ".jpg";
        private const string CacheSearchPattern = "*" + CacheExtension;
        private const long DEFAULT_MAX_CACHE_SIZE_MB = 1000; // 1 GB default

        // Refresh an entry's timestamp on hit at most once per day (keeps LRU order without a write per hit)
        private static readonly TimeSpan TouchInterval = TimeSpan.FromDays(1);

        // Legacy entries were "<32 hex chars>.png" stored next to the extracted cover images
        private static readonly Regex LegacyEntryName = new("^[0-9a-f]{32}\\.png$", RegexOptions.Compiled | RegexOptions.IgnoreCase);

        private readonly string _cacheDirectory;
        private readonly long _maxCacheSizeBytes;
        private readonly object _cacheLock = new object();
        private long _currentSizeBytes;
        private int _cleanupScheduled;

        /// <summary>
        /// Creates a disk cache with default location under application folder.
        /// </summary>
        public ThumbnailDiskCache(long maxCacheSizeMB = DEFAULT_MAX_CACHE_SIZE_MB)
            : this(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Cache"), maxCacheSizeMB)
        {
        }

        /// <summary>
        /// Creates a disk cache with a custom cache directory path (for multi-library support).
        /// The directory must be dedicated to this cache.
        /// </summary>
        public ThumbnailDiskCache(string cacheDirectory, long maxCacheSizeMB = DEFAULT_MAX_CACHE_SIZE_MB)
        {
            _cacheDirectory = cacheDirectory;
            _maxCacheSizeBytes = maxCacheSizeMB * 1024 * 1024;

            Directory.CreateDirectory(_cacheDirectory);

            // One directory scan at startup; afterwards the size is tracked incrementally.
            _currentSizeBytes = EnumerateCacheFiles().Sum(f => f.Length);

            DebugLogger.Log($"Disk cache initialized at: {_cacheDirectory} ({_currentSizeBytes / (1024 * 1024)} MB, max {maxCacheSizeMB} MB)");
        }

        public string CacheDirectory => _cacheDirectory;

        /// <summary>
        /// Deletes thumbnail entries written by older versions, which stored "&lt;md5&gt;.png" files in the
        /// same folder as the extracted cover images. Only files matching that exact pattern are removed.
        /// </summary>
        public static void DeleteLegacyEntries(string legacyDirectory)
        {
            try
            {
                if (!Directory.Exists(legacyDirectory))
                    return;

                int removed = 0;
                foreach (var file in Directory.EnumerateFiles(legacyDirectory, "*.png", SearchOption.TopDirectoryOnly))
                {
                    if (!LegacyEntryName.IsMatch(Path.GetFileName(file)))
                        continue;
                    try
                    {
                        File.Delete(file);
                        removed++;
                    }
                    catch (Exception ex)
                    {
                        DebugLogger.LogException($"Error deleting legacy cache file: {file}", ex);
                    }
                }

                if (removed > 0)
                    DebugLogger.Log($"Removed {removed} legacy thumbnail cache files from {legacyDirectory}");
            }
            catch (Exception ex)
            {
                DebugLogger.LogException("Error removing legacy cache entries", ex);
            }
        }

        private IEnumerable<FileInfo> EnumerateCacheFiles()
        {
            var directoryInfo = new DirectoryInfo(_cacheDirectory);
            return directoryInfo.Exists
                ? directoryInfo.EnumerateFiles(CacheSearchPattern)
                : Enumerable.Empty<FileInfo>();
        }

        /// <summary>
        /// Builds the cache file path for a source file and thumbnail size, or null if the source is unreadable.
        /// </summary>
        private string? GetCachePath(string sourceFilePath, int width, int height)
        {
            try
            {
                var fileInfo = new FileInfo(sourceFilePath);
                if (!fileInfo.Exists)
                    return null;

                string keyData = $"{sourceFilePath}|{width}x{height}|{fileInfo.LastWriteTimeUtc.Ticks}";
                string hash = Convert.ToHexString(MD5.HashData(Encoding.UTF8.GetBytes(keyData))).ToLowerInvariant();
                return Path.Combine(_cacheDirectory, hash + CacheExtension);
            }
            catch (Exception ex)
            {
                DebugLogger.LogException($"Error generating cache key for {sourceFilePath}", ex);
                return null;
            }
        }

        /// <summary>
        /// Returns true if a cached thumbnail exists for this source file and size.
        /// </summary>
        public bool Contains(string sourceFilePath, int width, int height)
        {
            string? cachePath = GetCachePath(sourceFilePath, width, height);
            return cachePath != null && File.Exists(cachePath);
        }

        /// <summary>
        /// Try to load a cached thumbnail from disk.
        /// Returns a frozen bitmap (safe to use from any thread), or null on a cache miss.
        /// </summary>
        public BitmapSource? TryGetFromCache(string sourceFilePath, int width, int height)
        {
            string? cachePath = GetCachePath(sourceFilePath, width, height);
            if (cachePath == null)
                return null;

            try
            {
                var cacheFile = new FileInfo(cachePath);
                if (!cacheFile.Exists)
                    return null;

                byte[] bytes = File.ReadAllBytes(cachePath);
                var image = ImageHelpers.DecodeToBitmapSource(bytes);

                // Approximate LRU: refresh the timestamp occasionally instead of writing on every hit
                if (image != null && DateTime.UtcNow - cacheFile.LastWriteTimeUtc > TouchInterval)
                {
                    try { File.SetLastWriteTimeUtc(cachePath, DateTime.UtcNow); } catch { /* best effort */ }
                }

                return image;
            }
            catch (Exception ex)
            {
                DebugLogger.LogException($"Error loading from disk cache: {sourceFilePath}", ex);
                return null;
            }
        }

        /// <summary>
        /// Save an encoded thumbnail (JPEG bytes) to the disk cache. Thread-safe.
        /// </summary>
        public void SaveToCache(string sourceFilePath, int width, int height, byte[] encodedImage)
        {
            string? cachePath = GetCachePath(sourceFilePath, width, height);
            if (cachePath == null || encodedImage.Length == 0)
                return;

            try
            {
                // Write to a temp file then move, so a reader never sees a partially written entry
                string tempPath = cachePath + "." + Environment.CurrentManagedThreadId + ".tmp";
                File.WriteAllBytes(tempPath, encodedImage);

                long previousSize = 0;
                lock (_cacheLock)
                {
                    var existing = new FileInfo(cachePath);
                    if (existing.Exists)
                        previousSize = existing.Length;
                    File.Move(tempPath, cachePath, overwrite: true);
                }

                long newTotal = Interlocked.Add(ref _currentSizeBytes, encodedImage.Length - previousSize);
                if (newTotal > _maxCacheSizeBytes && Interlocked.CompareExchange(ref _cleanupScheduled, 1, 0) == 0)
                {
                    Task.Run(CleanupCache);
                }
            }
            catch (Exception ex)
            {
                DebugLogger.LogException($"Error saving to disk cache: {sourceFilePath}", ex);
            }
        }

        /// <summary>
        /// Get current cache size in bytes (tracked incrementally, no directory scan).
        /// </summary>
        public long GetCacheSize() => Interlocked.Read(ref _currentSizeBytes);

        /// <summary>
        /// Get number of cached files.
        /// </summary>
        public int GetCacheFileCount()
        {
            try
            {
                return EnumerateCacheFiles().Count();
            }
            catch (Exception ex)
            {
                DebugLogger.LogException("Error counting cache files", ex);
                return 0;
            }
        }

        /// <summary>
        /// Remove the oldest entries until the cache is at 80% of its maximum size.
        /// </summary>
        private void CleanupCache()
        {
            try
            {
                lock (_cacheLock)
                {
                    var files = EnumerateCacheFiles().ToList();
                    long currentSize = files.Sum(f => f.Length);

                    if (currentSize > _maxCacheSizeBytes)
                    {
                        DebugLogger.Log($"Cache size ({currentSize / (1024 * 1024)} MB) exceeds maximum ({_maxCacheSizeBytes / (1024 * 1024)} MB), cleaning up...");

                        long target = _maxCacheSizeBytes * 80 / 100;
                        int removedCount = 0;

                        foreach (var file in files.OrderBy(f => f.LastWriteTimeUtc))
                        {
                            if (currentSize <= target)
                                break;

                            try
                            {
                                long fileSize = file.Length;
                                file.Delete();
                                currentSize -= fileSize;
                                removedCount++;
                            }
                            catch (Exception ex)
                            {
                                DebugLogger.LogException($"Error deleting cache file: {file.Name}", ex);
                            }
                        }

                        DebugLogger.Log($"Cache cleanup complete: Removed {removedCount} files");
                    }

                    Interlocked.Exchange(ref _currentSizeBytes, currentSize);
                }
            }
            catch (Exception ex)
            {
                DebugLogger.LogException("Error during cache cleanup", ex);
            }
            finally
            {
                Interlocked.Exchange(ref _cleanupScheduled, 0);
            }
        }

        /// <summary>
        /// Clear all cached thumbnails.
        /// </summary>
        public void ClearCache()
        {
            try
            {
                lock (_cacheLock)
                {
                    int count = 0;
                    long size = 0;

                    foreach (var file in EnumerateCacheFiles().ToList())
                    {
                        try
                        {
                            long length = file.Length;
                            file.Delete();
                            size += length;
                            count++;
                        }
                        catch (Exception ex)
                        {
                            DebugLogger.LogException($"Error deleting cache file: {file.Name}", ex);
                        }
                    }

                    Interlocked.Exchange(ref _currentSizeBytes, EnumerateCacheFiles().Sum(f => f.Length));
                    DebugLogger.Log($"Cache cleared: Removed {count} files ({size / (1024 * 1024)} MB)");
                }
            }
            catch (Exception ex)
            {
                DebugLogger.LogException("Error clearing cache", ex);
            }
        }

        /// <summary>
        /// Get cache statistics for debugging/monitoring (single directory scan).
        /// </summary>
        public CacheStatistics GetStatistics()
        {
            int count = 0;
            long size = 0;
            try
            {
                foreach (var file in EnumerateCacheFiles())
                {
                    count++;
                    size += file.Length;
                }
            }
            catch (Exception ex)
            {
                DebugLogger.LogException("Error reading cache statistics", ex);
            }

            return new CacheStatistics
            {
                TotalFiles = count,
                TotalSizeBytes = size,
                CacheDirectory = _cacheDirectory,
                MaxSizeBytes = _maxCacheSizeBytes
            };
        }

        public class CacheStatistics
        {
            public int TotalFiles { get; set; }
            public long TotalSizeBytes { get; set; }
            public string CacheDirectory { get; set; } = string.Empty;
            public long MaxSizeBytes { get; set; }

            public string TotalSizeMB => $"{TotalSizeBytes / (1024.0 * 1024.0):F2} MB";
            public string MaxSizeMB => $"{MaxSizeBytes / (1024.0 * 1024.0):F2} MB";
            public double UsagePercent => MaxSizeBytes > 0 ? (double)TotalSizeBytes / MaxSizeBytes * 100 : 0;
        }
    }
}
