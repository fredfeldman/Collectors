using System.IO.Compression;
using System.Text.RegularExpressions;

namespace ComicBookCollector
{
    public class ArchiveCreator
    {
        public enum ArchiveFormat
        {
            CBZ,  // ZIP format (built-in support)
            CBR   // RAR format (requires external tool)
        }

        public async Task<string> CreateArchiveFromFolderAsync(
            string sourceFolder,
            string outputPath,
            ArchiveFormat format,
            IProgress<string>? progress = null)
        {
            progress?.Report("Starting archive creation...");

            // Get all image files from the folder
            var imageFiles = GetImageFiles(sourceFolder);

            if (imageFiles.Count == 0)
            {
                throw new InvalidOperationException("No image files found in the selected folder.");
            }

            progress?.Report($"Found {imageFiles.Count} image file(s)");

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

            switch (format)
            {
                case ArchiveFormat.CBZ:
                    await CreateCBZAsync(imageFiles, outputPath, progress);
                    break;
                case ArchiveFormat.CBR:
                    throw new NotImplementedException("CBR format requires RAR compression tools. Please use CBZ format.");
                default:
                    throw new ArgumentException($"Unsupported archive format: {format}");
            }

            progress?.Report($"Archive created successfully: {Path.GetFileName(outputPath)}");
            return outputPath;
        }

        private async Task CreateCBZAsync(List<string> imageFiles, string outputPath, IProgress<string>? progress)
        {
            // Delete existing file if it exists
            if (File.Exists(outputPath))
            {
                File.Delete(outputPath);
            }

            progress?.Report("Creating CBZ archive...");

            await Task.Run(() =>
            {
                using var archive = ZipFile.Open(outputPath, ZipArchiveMode.Create);

                int current = 0;
                foreach (var imageFile in imageFiles)
                {
                    current++;
                    var fileName = Path.GetFileName(imageFile);
                    progress?.Report($"Adding {current}/{imageFiles.Count}: {fileName}");

                    // Add file to archive with just the filename (no folder structure)
                    archive.CreateEntryFromFile(imageFile, fileName, CompressionLevel.Optimal);
                }
            });

            progress?.Report($"CBZ archive created: {outputPath}");
        }

        private List<string> GetImageFiles(string folderPath)
        {
            var supportedExtensions = new[] { ".jpg", ".jpeg", ".png", ".bmp", ".gif", ".webp" };

            var imageFiles = Directory.GetFiles(folderPath, "*.*", SearchOption.TopDirectoryOnly)
                .Where(file => supportedExtensions.Contains(Path.GetExtension(file).ToLower()))
                .OrderBy(file => file, new NaturalStringComparer())
                .ToList();

            return imageFiles;
        }

        public static string SanitizeFileName(string fileName)
        {
            // Remove invalid characters
            var invalidChars = Path.GetInvalidFileNameChars();
            var sanitized = string.Join("_", fileName.Split(invalidChars, StringSplitOptions.RemoveEmptyEntries));

            // Remove multiple consecutive underscores
            sanitized = Regex.Replace(sanitized, @"_+", "_");

            // Trim and limit length
            sanitized = sanitized.Trim('_', ' ');
            if (sanitized.Length > 200)
            {
                sanitized = sanitized.Substring(0, 200);
            }

            return sanitized;
        }

        public static string GenerateArchiveFileName(string title, int issueNumber, int year, string publisher = "")
        {
            var fileName = $"{title}";

            if (issueNumber > 0)
            {
                fileName += $" #{issueNumber:D3}";
            }

            if (year > 0)
            {
                fileName += $" ({year})";
            }

            if (!string.IsNullOrWhiteSpace(publisher))
            {
                fileName += $" - {publisher}";
            }

            return SanitizeFileName(fileName);
        }
    }
}
