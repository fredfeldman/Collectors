using System.IO.Hashing;
using System.Security.Cryptography;

namespace ComicBookCollector
{
    /// <summary>
    /// Fast file hash service using xxHash for duplicate detection
    /// Uses multi-stage approach: size check first, then hash computation
    /// </summary>
    public class FileHashService
    {
        /// <summary>
        /// Compute xxHash64 for a file (very fast, non-cryptographic)
        /// </summary>
        public static async Task<string> ComputeFileHashAsync(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException("File not found", filePath);

            try
            {
                return await Task.Run(() =>
                {
                    var fileBytes = File.ReadAllBytes(filePath);
                    var hashBytes = XxHash64.Hash(fileBytes);
                    return Convert.ToHexString(hashBytes);
                });
            }
            catch (Exception ex)
            {
                DebugLogger.LogException($"Error computing hash for {filePath}", ex);
                throw;
            }
        }

        /// <summary>
        /// Compute xxHash64 synchronously for a file
        /// </summary>
        public static string ComputeFileHash(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException("File not found", filePath);

            try
            {
                var fileBytes = File.ReadAllBytes(filePath);
                var hashBytes = XxHash64.Hash(fileBytes);
                return Convert.ToHexString(hashBytes);
            }
            catch (Exception ex)
            {
                DebugLogger.LogException($"Error computing hash for {filePath}", ex);
                throw;
            }
        }

        /// <summary>
        /// Find duplicate files by comparing size first, then hash
        /// Returns dictionary of hash -> list of file paths with that hash
        /// </summary>
        public static async Task<Dictionary<string, List<(string Path, long Size)>>> FindDuplicatesAsync(
            IEnumerable<string> filePaths,
            IProgress<(int current, int total, string message)>? progress = null)
        {
            var fileList = filePaths.ToList();
            var duplicates = new Dictionary<string, List<(string Path, long Size)>>();

            // Stage 1: Group by size (instant, eliminates most comparisons)
            var sizeGroups = fileList
                .Select(f => new { Path = f, Size = new FileInfo(f).Length })
                .GroupBy(f => f.Size)
                .Where(g => g.Count() > 1)  // Only check files with matching sizes
                .ToList();

            DebugLogger.Log($"Found {sizeGroups.Count} size groups with potential duplicates");

            int current = 0;
            int total = sizeGroups.Sum(g => g.Count());

            // Stage 2: Hash only files with matching sizes
            foreach (var group in sizeGroups)
            {
                var hashResults = new List<(string Path, long Size, string Hash)>();

                foreach (var file in group)
                {
                    current++;
                    progress?.Report((current, total, $"Hashing: {Path.GetFileName(file.Path)}"));

                    try
                    {
                        var hash = await ComputeFileHashAsync(file.Path);
                        hashResults.Add((file.Path, file.Size, hash));
                    }
                    catch (Exception ex)
                    {
                        DebugLogger.LogException($"Error hashing {file.Path}", ex);
                    }
                }

                // Stage 3: Group by hash to find true duplicates
                var hashGroups = hashResults
                    .GroupBy(h => h.Hash)
                    .Where(g => g.Count() > 1);

                foreach (var hashGroup in hashGroups)
                {
                    duplicates[hashGroup.Key] = hashGroup
                        .Select(h => (h.Path, h.Size))
                        .ToList();
                }
            }

            DebugLogger.Log($"Found {duplicates.Count} groups of duplicate files");
            return duplicates;
        }

        /// <summary>
        /// Check if a file is a duplicate of any existing file in the database
        /// Returns the duplicate comic if found, null otherwise
        /// </summary>
        public static async Task<ComicBook?> CheckForDuplicateAsync(
            string filePath,
            ComicBookContext context)
        {
            if (!File.Exists(filePath))
                return null;

            try
            {
                var fileInfo = new FileInfo(filePath);
                var fileSize = fileInfo.Length;

                // Stage 1: Check for files with same size (fast database query)
                var potentialDuplicates = context.ComicBooks
                    .Where(c => c.FileSize == fileSize && !string.IsNullOrEmpty(c.FileHash))
                    .ToList();

                if (!potentialDuplicates.Any())
                    return null;

                // Stage 2: Compute hash for new file
                var fileHash = await ComputeFileHashAsync(filePath);

                // Stage 3: Find exact match by hash
                var duplicate = potentialDuplicates
                    .FirstOrDefault(c => c.FileHash == fileHash);

                if (duplicate != null)
                {
                    DebugLogger.Log($"Duplicate detected: {filePath} matches existing comic #{duplicate.Id} ({duplicate.Title} #{duplicate.IssueNumber})");
                }

                return duplicate;
            }
            catch (Exception ex)
            {
                DebugLogger.LogException($"Error checking for duplicate: {filePath}", ex);
                return null;
            }
        }

        /// <summary>
        /// Update hash for existing comics that don't have one
        /// </summary>
        public static async Task<int> UpdateMissingHashesAsync(
            ComicBookContext context,
            IProgress<(int current, int total, string message)>? progress = null)
        {
            var comicsWithoutHash = context.ComicBooks
                .Where(c => string.IsNullOrEmpty(c.FileHash) && !string.IsNullOrEmpty(c.FilePath))
                .ToList();

            int updated = 0;
            int current = 0;
            int total = comicsWithoutHash.Count;

            DebugLogger.Log($"Updating hashes for {total} comics...");

            foreach (var comic in comicsWithoutHash)
            {
                current++;
                progress?.Report((current, total, $"Hashing: {comic.Title} #{comic.IssueNumber}"));

                try
                {
                    if (!File.Exists(comic.FilePath))
                    {
                        DebugLogger.Log($"File not found for comic #{comic.Id}: {comic.FilePath}");
                        continue;
                    }

                    var fileInfo = new FileInfo(comic.FilePath);
                    comic.FileSize = fileInfo.Length;
                    comic.FileHash = await ComputeFileHashAsync(comic.FilePath);
                    updated++;
                }
                catch (Exception ex)
                {
                    DebugLogger.LogException($"Error updating hash for comic #{comic.Id}", ex);
                }
            }

            if (updated > 0)
            {
                await context.SaveChangesAsync();
                DebugLogger.Log($"Updated hashes for {updated} comics");
            }

            return updated;
        }
    }

    /// <summary>
    /// Extension methods for Stream to read all bytes
    /// </summary>
    internal static class StreamExtensions
    {
        public static byte[] ReadAllBytes(this Stream stream)
        {
            if (stream is MemoryStream ms)
                return ms.ToArray();

            using var memoryStream = new MemoryStream();
            stream.CopyTo(memoryStream);
            return memoryStream.ToArray();
        }
    }
}
