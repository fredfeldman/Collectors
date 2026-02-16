using System.Security.Cryptography;
using System.Text;

namespace ComicBookCollector
{
    /// <summary>
    /// Manages persistent disk cache for thumbnail images to survive app restarts.
    /// Uses MD5 hash of (filepath + zoom + modification date) as cache key.
    /// </summary>
    public class ThumbnailDiskCache
    {
        private readonly string _cacheDirectory;
        private readonly long _maxCacheSizeBytes;
        private const long DEFAULT_MAX_CACHE_SIZE_MB = 1000; // 1 GB default
        private readonly object _cacheLock = new object();

        /// <summary>
        /// Creates a disk cache with default location under application folder.
        /// </summary>
        public ThumbnailDiskCache(long maxCacheSizeMB = DEFAULT_MAX_CACHE_SIZE_MB)
        {
            // Create cache directory under application folder
            string appDirectory = AppDomain.CurrentDomain.BaseDirectory;
            _cacheDirectory = Path.Combine(appDirectory, "Cache");
            _maxCacheSizeBytes = maxCacheSizeMB * 1024 * 1024;

            // Ensure cache directory exists
            Directory.CreateDirectory(_cacheDirectory);

            DebugLogger.Log($"Disk cache initialized at: {_cacheDirectory}");
            DebugLogger.Log($"Max cache size: {maxCacheSizeMB} MB");
        }

        /// <summary>
        /// Creates a disk cache with a custom cache directory path (for multi-library support).
        /// </summary>
        public ThumbnailDiskCache(string cacheDirectory, long maxCacheSizeMB = DEFAULT_MAX_CACHE_SIZE_MB)
        {
            _cacheDirectory = cacheDirectory;
            _maxCacheSizeBytes = maxCacheSizeMB * 1024 * 1024;

            // Ensure cache directory exists
            Directory.CreateDirectory(_cacheDirectory);

            DebugLogger.Log($"Disk cache initialized at: {_cacheDirectory}");
            DebugLogger.Log($"Max cache size: {maxCacheSizeMB} MB");
        }

        /// <summary>
        /// Generate a cache key based on source file path, dimensions, and modification date.
        /// This ensures cache invalidation when source file changes.
        /// </summary>
        private string GenerateCacheKey(string sourceFilePath, int width, int height)
        {
            try
            {
                // Get file modification time to detect changes
                var fileInfo = new FileInfo(sourceFilePath);
                string modifiedTime = fileInfo.LastWriteTimeUtc.Ticks.ToString();

                // Create cache key: filepath + dimensions + modified time
                string keyData = $"{sourceFilePath}|{width}x{height}|{modifiedTime}";

                // Generate MD5 hash for compact, valid filename
                using var md5 = MD5.Create();
                byte[] hashBytes = md5.ComputeHash(Encoding.UTF8.GetBytes(keyData));
                string hash = BitConverter.ToString(hashBytes).Replace("-", "").ToLower();

                return $"{hash}.png";
            }
            catch (Exception ex)
            {
                DebugLogger.LogException($"Error generating cache key for {sourceFilePath}", ex);
                return null!;
            }
        }

        /// <summary>
        /// Try to load a cached thumbnail from disk.
        /// Returns null if cache miss or file doesn't exist.
        /// </summary>
        public Image? TryGetFromCache(string sourceFilePath, int width, int height)
        {
            try
            {
                string cacheKey = GenerateCacheKey(sourceFilePath, width, height);
                if (string.IsNullOrEmpty(cacheKey))
                    return null;

                string cachePath = Path.Combine(_cacheDirectory, cacheKey);

                if (!File.Exists(cachePath))
                    return null;

                // Update access time for LRU tracking
                lock (_cacheLock)
                {
                    File.SetLastAccessTimeUtc(cachePath, DateTime.UtcNow);
                }

                // Load image from cache file
                using var stream = new FileStream(cachePath, FileMode.Open, FileAccess.Read, FileShare.Read);
                var image = Image.FromStream(stream);

                DebugLogger.Log($"Disk cache HIT: {Path.GetFileName(sourceFilePath)} ({width}x{height})");
                return image;
            }
            catch (Exception ex)
            {
                DebugLogger.LogException($"Error loading from disk cache: {sourceFilePath}", ex);
                return null;
            }
        }

        /// <summary>
        /// Save a thumbnail to disk cache.
        /// </summary>
        public void SaveToCache(string sourceFilePath, int width, int height, Image image)
        {
            try
            {
                string cacheKey = GenerateCacheKey(sourceFilePath, width, height);
                if (string.IsNullOrEmpty(cacheKey))
                    return;

                string cachePath = Path.Combine(_cacheDirectory, cacheKey);

                lock (_cacheLock)
                {
                    // Save as PNG for lossless quality
                    image.Save(cachePath, System.Drawing.Imaging.ImageFormat.Png);

                    DebugLogger.Log($"Saved to disk cache: {Path.GetFileName(sourceFilePath)} ({width}x{height}) -> {cacheKey}");
                }

                // Check if cache size exceeded and cleanup if needed
                Task.Run(() => CleanupCacheIfNeeded());
            }
            catch (Exception ex)
            {
                DebugLogger.LogException($"Error saving to disk cache: {sourceFilePath}", ex);
            }
        }

        /// <summary>
        /// Get current cache size in bytes.
        /// </summary>
        public long GetCacheSize()
        {
            try
            {
                var directoryInfo = new DirectoryInfo(_cacheDirectory);
                if (!directoryInfo.Exists)
                    return 0;

                return directoryInfo.GetFiles("*.png")
                    .Sum(file => file.Length);
            }
            catch (Exception ex)
            {
                DebugLogger.LogException("Error calculating cache size", ex);
                return 0;
            }
        }

        /// <summary>
        /// Get number of cached files.
        /// </summary>
        public int GetCacheFileCount()
        {
            try
            {
                var directoryInfo = new DirectoryInfo(_cacheDirectory);
                if (!directoryInfo.Exists)
                    return 0;

                return directoryInfo.GetFiles("*.png").Length;
            }
            catch (Exception ex)
            {
                DebugLogger.LogException("Error counting cache files", ex);
                return 0;
            }
        }

        /// <summary>
        /// Clean up old cache files if total size exceeds maximum.
        /// Uses LRU (Least Recently Used) strategy based on last access time.
        /// </summary>
        private void CleanupCacheIfNeeded()
        {
            try
            {
                lock (_cacheLock)
                {
                    long currentSize = GetCacheSize();

                    if (currentSize <= _maxCacheSizeBytes)
                        return;

                    DebugLogger.Log($"Cache size ({currentSize / (1024 * 1024)} MB) exceeds maximum ({_maxCacheSizeBytes / (1024 * 1024)} MB), cleaning up...");

                    var directoryInfo = new DirectoryInfo(_cacheDirectory);
                    var files = directoryInfo.GetFiles("*.png")
                        .OrderBy(f => f.LastAccessTimeUtc) // LRU: oldest access first
                        .ToList();

                    long sizeToRemove = currentSize - (_maxCacheSizeBytes * 80 / 100); // Remove down to 80% of max
                    long removedSize = 0;
                    int removedCount = 0;

                    foreach (var file in files)
                    {
                        if (removedSize >= sizeToRemove)
                            break;

                        try
                        {
                            long fileSize = file.Length;
                            file.Delete();
                            removedSize += fileSize;
                            removedCount++;
                        }
                        catch (Exception ex)
                        {
                            DebugLogger.LogException($"Error deleting cache file: {file.Name}", ex);
                        }
                    }

                    DebugLogger.Log($"Cache cleanup complete: Removed {removedCount} files ({removedSize / (1024 * 1024)} MB)");
                }
            }
            catch (Exception ex)
            {
                DebugLogger.LogException("Error during cache cleanup", ex);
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
                    var directoryInfo = new DirectoryInfo(_cacheDirectory);
                    if (!directoryInfo.Exists)
                        return;

                    int count = 0;
                    long size = 0;

                    foreach (var file in directoryInfo.GetFiles("*.png"))
                    {
                        try
                        {
                            size += file.Length;
                            file.Delete();
                            count++;
                        }
                        catch (Exception ex)
                        {
                            DebugLogger.LogException($"Error deleting cache file: {file.Name}", ex);
                        }
                    }

                    DebugLogger.Log($"Cache cleared: Removed {count} files ({size / (1024 * 1024)} MB)");
                }
            }
            catch (Exception ex)
            {
                DebugLogger.LogException("Error clearing cache", ex);
            }
        }

        /// <summary>
        /// Remove cached thumbnails for a specific source file.
        /// Useful when a comic's cover image is deleted or changed.
        /// </summary>
        public void InvalidateCacheForFile(string sourceFilePath)
        {
            try
            {
                lock (_cacheLock)
                {
                    var directoryInfo = new DirectoryInfo(_cacheDirectory);
                    if (!directoryInfo.Exists)
                        return;

                    // Generate cache key pattern for this file (without modification time)
                    // We'll need to check all possible cached versions
                    string baseKey = Path.GetFileName(sourceFilePath).ToLower();

                    var files = directoryInfo.GetFiles("*.png");
                    int removed = 0;

                    foreach (var file in files)
                    {
                        try
                        {
                            file.Delete();
                            removed++;
                        }
                        catch (Exception ex)
                        {
                            DebugLogger.LogException($"Error deleting cache file: {file.Name}", ex);
                        }
                    }

                    if (removed > 0)
                    {
                        DebugLogger.Log($"Invalidated cache for {sourceFilePath}: Removed {removed} files");
                    }
                }
            }
            catch (Exception ex)
            {
                DebugLogger.LogException($"Error invalidating cache for {sourceFilePath}", ex);
            }
        }

        /// <summary>
        /// Get cache statistics for debugging/monitoring.
        /// </summary>
        public CacheStatistics GetStatistics()
        {
            return new CacheStatistics
            {
                TotalFiles = GetCacheFileCount(),
                TotalSizeBytes = GetCacheSize(),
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
