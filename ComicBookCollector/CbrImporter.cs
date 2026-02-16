using SharpCompress.Archives;
using SharpCompress.Archives.Rar;
using SharpCompress.Archives.Zip;
using SharpCompress.Common;
using SharpCompress.Readers;
using SharpCompress.IO;
using System.Text.RegularExpressions;

namespace ComicBookCollector
{
    public class CbrImporter
    {
        private readonly AppSettings _settings;

        public CbrImporter(AppSettings settings)
        {
            _settings = settings;
            EnsureThumbnailCache();
        }

        private void EnsureThumbnailCache()
        {
            if (!string.IsNullOrEmpty(_settings.ThumbnailCachePath))
            {
                Directory.CreateDirectory(_settings.ThumbnailCachePath);
            }
        }

        public async Task<List<ComicBook>> ScanFolderAsync(string folderPath, IProgress<string>? progress = null)
        {
            var comicBooks = new List<ComicBook>();

            if (!Directory.Exists(folderPath))
            {
                throw new DirectoryNotFoundException($"Folder not found: {folderPath}");
            }

            // Scan for archive files (CBR/CBZ)
            var cbrFiles = Directory.GetFiles(folderPath, "*.cbr", SearchOption.AllDirectories)
                .Concat(Directory.GetFiles(folderPath, "*.cbz", SearchOption.AllDirectories))
                .ToList();

            // Scan for folders containing images (comic books as folders)
            var comicFolders = GetComicFolders(folderPath);

            int total = cbrFiles.Count + comicFolders.Count;
            int current = 0;

            // Process archive files
            foreach (var cbrFile in cbrFiles)
            {
                current++;
                progress?.Report($"Processing {current}/{total}: {Path.GetFileName(cbrFile)}");

                try
                {
                    var comic = await ExtractComicInfoAsync(cbrFile);
                    if (comic != null)
                    {
                        comicBooks.Add(comic);
                    }
                }
                catch (Exception ex)
                {
                    progress?.Report($"Error processing {Path.GetFileName(cbrFile)}: {ex.Message}");
                }
            }

            // Process folders
            foreach (var comicFolder in comicFolders)
            {
                current++;
                progress?.Report($"Processing {current}/{total}: {Path.GetFileName(comicFolder)}");

                try
                {
                    var comic = await ExtractComicInfoFromFolderAsync(comicFolder);
                    if (comic != null)
                    {
                        comicBooks.Add(comic);
                    }
                }
                catch (Exception ex)
                {
                    progress?.Report($"Error processing {Path.GetFileName(comicFolder)}: {ex.Message}");
                }
            }

            return comicBooks;
        }

        private List<string> GetComicFolders(string rootPath)
        {
            var comicFolders = new List<string>();

            try
            {
                // Get all subdirectories
                var directories = Directory.GetDirectories(rootPath, "*", SearchOption.AllDirectories);

                foreach (var dir in directories)
                {
                    // Check if folder contains image files directly
                    var imageFiles = Directory.GetFiles(dir, "*.*", SearchOption.TopDirectoryOnly)
                        .Where(f => IsImageFile(Path.GetFileName(f)))
                        .ToList();

                    // Consider it a comic folder if it has at least 3 image files
                    // (to avoid accidentally picking up folders with just a cover image)
                    if (imageFiles.Count >= 3)
                    {
                        comicFolders.Add(dir);
                    }
                }
            }
            catch (Exception ex)
            {
                DebugLogger.LogException("Scanning for comic folders", ex);
            }

            return comicFolders;
        }

        public async Task<ComicBook?> ExtractComicInfoFromFolderAsync(string folderPath)
        {
            return await Task.Run(async () =>
            {
                try
                {
                    DebugLogger.Log($"Importing folder: {Path.GetFileName(folderPath)}");

                    // Get all image files in the folder
                    var imageFiles = Directory.GetFiles(folderPath, "*.*", SearchOption.TopDirectoryOnly)
                        .Where(f => IsImageFile(Path.GetFileName(f)))
                        .OrderBy(f => f, new NaturalStringComparer())
                        .ToList();

                    DebugLogger.Log($"  Found {imageFiles.Count} image(s) in folder");

                    if (!imageFiles.Any())
                    {
                        DebugLogger.Log($"  ✗ No images found in folder - skipping");
                        return null;
                    }

                    // Use first image as cover
                    var coverImagePath = imageFiles.First();
                    DebugLogger.Log($"  Using first image as cover: {Path.GetFileName(coverImagePath)}");

                    // Copy cover to thumbnail cache
                    string thumbnailPath = CopyCoverImageToCache(coverImagePath, folderPath);
                    DebugLogger.Log($"  Cover cached to: {thumbnailPath}");

                    // Try to parse comic info from folder name
                    var comicInfo = ParseComicFileName(Path.GetFileName(folderPath));

                    // Compute hash for the folder (hash of first image file as representative)
                    var fileHash = await FileHashService.ComputeFileHashAsync(coverImagePath);

                    // Calculate total folder size
                    long totalSize = imageFiles.Sum(f => new FileInfo(f).Length);

                    return new ComicBook
                    {
                        Title = comicInfo.Title,
                        IssueNumber = comicInfo.IssueNumber,
                        Publisher = comicInfo.Publisher,
                        Year = comicInfo.Year,
                        CoverImagePath = thumbnailPath,
                        FilePath = folderPath, // Store folder path instead of file path
                        FileHash = fileHash,
                        FileSize = totalSize,
                        Notes = $"Imported from folder: {folderPath}"
                    };
                }
                catch (Exception ex)
                {
                    DebugLogger.LogException($"Importing folder {Path.GetFileName(folderPath)}", ex);
                    return null;
                }
            });
        }

        private string CopyCoverImageToCache(string imagePath, string folderPath)
        {
            string folderName = Path.GetFileName(folderPath);
            string extension = Path.GetExtension(imagePath);
            string fileName = $"{folderName}_cover{extension}";
            string thumbnailPath = Path.Combine(_settings.ThumbnailCachePath, fileName);

            // Only copy if doesn't exist
            if (!File.Exists(thumbnailPath))
            {
                DebugLogger.Log($"  Copying cover image to cache: {thumbnailPath}");
                try
                {
                    File.Copy(imagePath, thumbnailPath, true);
                    DebugLogger.Log($"  ✓ Cover copy successful");
                }
                catch (Exception ex)
                {
                    DebugLogger.LogException($"Copying cover from {Path.GetFileName(folderPath)}", ex);
                    throw;
                }
            }
            else
            {
                DebugLogger.Log($"  Cover already exists in cache, using cached version");
            }

            return thumbnailPath;
        }

        public async Task<ComicBook?> ExtractComicInfoAsync(string cbrPath)
        {
            return await Task.Run(async () =>
            {
                try
                {
                    DebugLogger.Log($"Importing: {Path.GetFileName(cbrPath)}");

                    using var stream = File.OpenRead(cbrPath);
                    using var archive = ArchiveFactory.Open(stream, new ReaderOptions());

                    // Get all image entries sorted by name
                    var imageEntries = archive.Entries
                        .Where(e => !e.IsDirectory && IsImageFile(e.Key ?? string.Empty))
                        .OrderBy(e => e.Key)
                        .ToList();

                    DebugLogger.Log($"  Found {imageEntries.Count} image(s) in archive");

                    if (!imageEntries.Any())
                    {
                        DebugLogger.Log($"  ✗ No images found in archive - skipping");
                        return null;
                    }

                    // Extract first image as cover
                    var coverEntry = imageEntries.First();
                    DebugLogger.Log($"  Using first image as cover: {coverEntry.Key}");

                    string thumbnailPath = ExtractCoverImage(coverEntry, cbrPath);
                    DebugLogger.Log($"  Cover extracted to: {thumbnailPath}");

                    // Try to parse comic info from filename
                    var comicInfo = ParseComicFileName(Path.GetFileNameWithoutExtension(cbrPath));

                    // Compute file hash for duplicate detection
                    var fileInfo = new FileInfo(cbrPath);
                    var fileHash = await FileHashService.ComputeFileHashAsync(cbrPath);

                    return new ComicBook
                    {
                        Title = comicInfo.Title,
                        IssueNumber = comicInfo.IssueNumber,
                        Publisher = comicInfo.Publisher,
                        Year = comicInfo.Year,
                        CoverImagePath = thumbnailPath,
                        FilePath = cbrPath,
                        FileHash = fileHash,
                        FileSize = fileInfo.Length,
                        Notes = $"Imported from: {cbrPath}"
                    };
                }
                catch (Exception ex)
                {
                    DebugLogger.LogException($"Importing {Path.GetFileName(cbrPath)}", ex);
                    return null;
                }
            });
        }

        private string ExtractCoverImage(IArchiveEntry entry, string cbrPath)
        {
            string fileName = $"{Path.GetFileNameWithoutExtension(cbrPath)}_cover{Path.GetExtension(entry.Key ?? ".jpg")}";
            string thumbnailPath = Path.Combine(_settings.ThumbnailCachePath, fileName);

            // Only extract if doesn't exist
            if (!File.Exists(thumbnailPath))
            {
                DebugLogger.Log($"  Extracting cover image to: {thumbnailPath}");
                try
                {
                    using var entryStream = entry.OpenEntryStream();
                    using var fileStream = File.Create(thumbnailPath);
                    entryStream.CopyTo(fileStream);
                    DebugLogger.Log($"  ✓ Cover extraction successful");
                }
                catch (Exception ex)
                {
                    DebugLogger.LogException($"Extracting cover from {Path.GetFileName(cbrPath)}", ex);
                    throw;
                }
            }
            else
            {
                DebugLogger.Log($"  Cover already exists, using cached version");
            }

            return thumbnailPath;
        }

        private bool IsImageFile(string fileName)
        {
            string ext = Path.GetExtension(fileName).ToLower();
            return ext == ".jpg" || ext == ".jpeg" || ext == ".png" || ext == ".bmp" || ext == ".gif" || ext == ".webp";
        }

        private (string Title, int IssueNumber, string Publisher, int Year) ParseComicFileName(string fileName)
        {
            // Common patterns:
            // "Amazing Spider-Man #001 (2018)"
            // "Batman 01 - DC Comics (2016)"
            // "X-Men Vol 1 #100"
            
            string title = fileName;
            int issueNumber = 0;
            string publisher = string.Empty;
            int year = DateTime.Now.Year;

            // Try to extract year
            var yearMatch = Regex.Match(fileName, @"\((\d{4})\)");
            if (yearMatch.Success)
            {
                int.TryParse(yearMatch.Groups[1].Value, out year);
                fileName = fileName.Replace(yearMatch.Value, "").Trim();
            }

            // Try to extract issue number
            var issueMatch = Regex.Match(fileName, @"#(\d+)", RegexOptions.IgnoreCase);
            if (!issueMatch.Success)
            {
                issueMatch = Regex.Match(fileName, @"\s(\d{1,4})(?:\s|$|-)", RegexOptions.IgnoreCase);
            }

            if (issueMatch.Success)
            {
                int.TryParse(issueMatch.Groups[1].Value, out issueNumber);
                title = fileName.Substring(0, issueMatch.Index).Trim();
            }

            // Try to extract publisher
            var publisherMatch = Regex.Match(fileName, @"-\s*(.+?)(?:\(|$)", RegexOptions.IgnoreCase);
            if (publisherMatch.Success && publisherMatch.Groups.Count > 1)
            {
                publisher = publisherMatch.Groups[1].Value.Trim();
            }

            // Clean up title
            title = Regex.Replace(title, @"Vol\s*\d+", "", RegexOptions.IgnoreCase).Trim();
            title = Regex.Replace(title, @"\s+", " ").Trim();

            if (string.IsNullOrWhiteSpace(title))
            {
                title = Path.GetFileNameWithoutExtension(fileName);
            }

            return (title, issueNumber, publisher, year);
        }
    }
}
