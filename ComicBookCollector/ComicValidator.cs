using SharpCompress.Archives;
using SharpCompress.Common;

namespace ComicBookCollector
{
    public class ComicValidator
    {
        public static ComicValidationResult ValidateComic(ComicBook comic)
        {
            var result = new ComicValidationResult
            {
                Comic = comic,
                IsValid = true
            };

            // Check if file path is set
            if (string.IsNullOrEmpty(comic.FilePath))
            {
                result.IsValid = false;
                result.Issues.Add("No file path specified");
                return result;
            }

            // Check if file exists
            if (!File.Exists(comic.FilePath))
            {
                result.IsValid = false;
                result.Issues.Add($"File not found: {comic.FilePath}");
                return result;
            }

            // Get file info
            try
            {
                var fileInfo = new FileInfo(comic.FilePath);
                result.FileSizeBytes = fileInfo.Length;
                result.ArchiveType = Path.GetExtension(comic.FilePath).ToUpper();

                if (result.FileSizeBytes == 0)
                {
                    result.IsValid = false;
                    result.Issues.Add("File is empty (0 bytes)");
                    return result;
                }
            }
            catch (Exception ex)
            {
                result.IsValid = false;
                result.Issues.Add($"Cannot access file: {ex.Message}");
                return result;
            }

            // Try to open as archive
            IArchive? archive = null;
            try
            {
                using var stream = File.OpenRead(comic.FilePath);
                archive = ArchiveFactory.OpenArchive(stream, new SharpCompress.Readers.ReaderOptions());
            }
            catch (Exception ex)
            {
                result.IsValid = false;
                result.Issues.Add($"Cannot open archive: {ex.Message}");
                result.Issues.Add("The file may be corrupted or in an unsupported format");
                return result;
            }

            // Validate images in archive
            try
            {
                using var stream = File.OpenRead(comic.FilePath);
                using var validArchive = ArchiveFactory.OpenArchive(stream, new SharpCompress.Readers.ReaderOptions());

                var imageEntries = validArchive.Entries
                    .Where(e => !e.IsDirectory && IsImageFile(e.Key ?? string.Empty))
                    .OrderBy(e => e.Key)
                    .ToList();

                result.TotalImages = imageEntries.Count;

                if (imageEntries.Count == 0)
                {
                    result.IsValid = false;
                    result.Issues.Add("No image files found in archive");
                    
                    // List what files ARE in the archive
                    var allFiles = validArchive.Entries
                        .Where(e => !e.IsDirectory)
                        .Select(e => e.Key)
                        .Take(10)
                        .ToList();
                    
                    if (allFiles.Any())
                    {
                        result.Issues.Add($"Archive contains: {string.Join(", ", allFiles)}");
                    }
                    
                    return result;
                }

                // Validate each image
                foreach (var entry in imageEntries)
                {
                    try
                    {
                        using var entryStream = entry.OpenEntryStream();
                        using var ms = new MemoryStream();
                        
                        entryStream.CopyTo(ms);
                        ms.Position = 0;

                        if (ms.Length == 0)
                        {
                            result.CorruptedImages++;
                            result.Warnings.Add($"Empty image: {entry.Key}");
                            continue;
                        }

                        // Try to decode the image (fully, so truncated/corrupt data is caught)
                        try
                        {
                            using var tempImage = SkiaSharp.SKBitmap.Decode(ms);

                            if (tempImage == null)
                            {
                                result.CorruptedImages++;
                                result.Warnings.Add($"Invalid image format: {entry.Key}");
                            }
                            else if (tempImage.Width <= 0 || tempImage.Height <= 0)
                            {
                                result.CorruptedImages++;
                                result.Warnings.Add($"Invalid dimensions: {entry.Key} ({tempImage.Width}x{tempImage.Height})");
                            }
                            else
                            {
                                result.ValidImages++;
                                
                                // Check for unusually large images that might cause memory issues
                                if (tempImage.Width > 10000 || tempImage.Height > 10000)
                                {
                                    result.Warnings.Add($"Very large image: {entry.Key} ({tempImage.Width}x{tempImage.Height}) may cause memory issues");
                                }
                            }
                        }
                        catch (OutOfMemoryException)
                        {
                            result.CorruptedImages++;
                            result.Warnings.Add($"Image too large: {entry.Key} - Insufficient memory");
                        }
                    }
                    catch (Exception ex)
                    {
                        result.CorruptedImages++;
                        result.Warnings.Add($"Cannot read: {entry.Key} - {ex.Message}");
                    }
                }

                // Final validation
                if (result.ValidImages == 0)
                {
                    result.IsValid = false;
                    result.Issues.Add("No valid images could be loaded from the archive");
                }
                else if (result.CorruptedImages > 0)
                {
                    result.Warnings.Add($"{result.CorruptedImages} of {result.TotalImages} images are corrupted or unreadable");
                }

                // Check cover image
                if (!string.IsNullOrEmpty(comic.CoverImagePath))
                {
                    if (!File.Exists(comic.CoverImagePath))
                    {
                        result.Warnings.Add("Cover image file not found");
                    }
                    else
                    {
                        try
                        {
                            using var coverStream = File.OpenRead(comic.CoverImagePath);
                            if (!ImageHelpers.TryGetDimensions(coverStream, out int coverWidth, out int coverHeight) ||
                                coverWidth <= 0 || coverHeight <= 0)
                            {
                                result.Warnings.Add("Cover image has invalid dimensions");
                            }
                        }
                        catch
                        {
                            result.Warnings.Add("Cover image is corrupted or invalid");
                        }
                    }
                }
                else
                {
                    result.Warnings.Add("No cover image set");
                }
            }
            catch (Exception ex)
            {
                result.IsValid = false;
                result.Issues.Add($"Error validating images: {ex.Message}");
            }

            return result;
        }

        private static bool IsImageFile(string fileName)
        {
            string ext = Path.GetExtension(fileName).ToLower();
            return ext == ".jpg" || ext == ".jpeg" || ext == ".png" ||
                   ext == ".bmp" || ext == ".gif" || ext == ".webp";
        }

        public static string FormatFileSize(long bytes)
        {
            string[] sizes = { "B", "KB", "MB", "GB" };
            double len = bytes;
            int order = 0;
            while (len >= 1024 && order < sizes.Length - 1)
            {
                order++;
                len = len / 1024;
            }
            return $"{len:0.##} {sizes[order]}";
        }
    }
}
