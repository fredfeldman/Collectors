namespace ComicBookCollector
{
    /// <summary>
    /// File-system helpers for the Re-link and Organize tools (no UI; safe on worker threads).
    /// </summary>
    public static class FileOrganizer
    {
        public sealed record OrganizeResult(int MovedFiles, int MovedCovers, int Errors);

        /// <summary>Finds a CBR/CBZ whose name contains the comic's title and issue number.</summary>
        public static string? FindMatchingFile(ComicBook comic, List<string> filePaths)
        {
            string normalizedTitle = NormalizeForMatching(comic.Title);
            string issueStr = comic.IssueNumber.ToString().PadLeft(3, '0'); // e.g. "001"

            foreach (var filePath in filePaths)
            {
                string normalizedFileName = NormalizeForMatching(Path.GetFileNameWithoutExtension(filePath));
                if (!normalizedFileName.Contains(normalizedTitle))
                    continue;

                if (normalizedFileName.Contains($"#{comic.IssueNumber}") ||
                    normalizedFileName.Contains($"#{issueStr}") ||
                    normalizedFileName.Contains($" {comic.IssueNumber} ") ||
                    normalizedFileName.Contains($" {issueStr} ") ||
                    normalizedFileName.Contains($"_{issueStr}_") ||
                    normalizedFileName.Contains($"-{issueStr}-") ||
                    normalizedFileName.Contains($"issue{comic.IssueNumber}") ||
                    normalizedFileName.Contains($"issue{issueStr}"))
                {
                    return filePath;
                }
            }

            return null;
        }

        private static string NormalizeForMatching(string text) =>
            text.ToLower()
                .Replace("-", " ")
                .Replace("_", " ")
                .Replace(".", " ")
                .Replace(":", "")
                .Replace("'", "")
                .Replace("\"", "")
                .Trim();

        public static string SanitizeFolderName(string name)
        {
            string sanitized = name;
            foreach (char c in Path.GetInvalidFileNameChars())
            {
                sanitized = sanitized.Replace(c, '_');
            }

            sanitized = sanitized
                .Replace(":", " -")
                .Replace("?", "")
                .Replace("*", "")
                .Replace("\"", "'")
                .Replace("<", "(")
                .Replace(">", ")")
                .Replace("|", "-")
                .Trim();

            if (sanitized.Length > 100)
                sanitized = sanitized.Substring(0, 100).Trim();

            return sanitized;
        }

        /// <summary>Returns a free path in the folder, adding _1, _2... if the name is taken by another file.</summary>
        private static string UniqueDestination(string folder, string fileName, string currentPath)
        {
            string destination = Path.Combine(folder, fileName);
            if (!File.Exists(destination) || destination.Equals(currentPath, StringComparison.OrdinalIgnoreCase))
                return destination;

            string nameWithoutExt = Path.GetFileNameWithoutExtension(fileName);
            string extension = Path.GetExtension(fileName);
            int counter = 1;
            while (File.Exists(destination))
            {
                destination = Path.Combine(folder, $"{nameWithoutExt}_{counter}{extension}");
                counter++;
            }
            return destination;
        }

        /// <summary>
        /// Moves each comic's file (and optionally its cover) into a folder per series and updates
        /// the comics' paths in memory; the caller saves them.
        /// </summary>
        public static OrganizeResult Organize(IEnumerable<IGrouping<string, ComicBook>> seriesGroups, string targetFolder,
            bool moveCoverImages, IProgress<string> progress)
        {
            int movedFiles = 0, movedCovers = 0, errors = 0;

            foreach (var seriesGroup in seriesGroups)
            {
                var comicsInSeries = seriesGroup.ToList();
                progress.Report($"\n[{seriesGroup.Key}] - {comicsInSeries.Count} issue(s)");

                string seriesFolderPath = Path.Combine(targetFolder, seriesGroup.Key);
                Directory.CreateDirectory(seriesFolderPath);

                foreach (var comic in comicsInSeries)
                {
                    try
                    {
                        if (!string.IsNullOrEmpty(comic.FilePath) && File.Exists(comic.FilePath))
                        {
                            string fileName = Path.GetFileName(comic.FilePath);
                            string newFilePath = UniqueDestination(seriesFolderPath, fileName, comic.FilePath);

                            if (!newFilePath.Equals(comic.FilePath, StringComparison.OrdinalIgnoreCase))
                            {
                                File.Move(comic.FilePath, newFilePath);
                                comic.FilePath = newFilePath;
                                movedFiles++;
                                progress.Report($"  ✓ Moved: {fileName}");
                            }
                            else
                            {
                                progress.Report($"  → Already in place: {fileName}");
                            }
                        }

                        if (moveCoverImages && !string.IsNullOrEmpty(comic.CoverImagePath) && File.Exists(comic.CoverImagePath))
                        {
                            string newCoverPath = UniqueDestination(seriesFolderPath, Path.GetFileName(comic.CoverImagePath), comic.CoverImagePath);
                            if (!newCoverPath.Equals(comic.CoverImagePath, StringComparison.OrdinalIgnoreCase))
                            {
                                File.Move(comic.CoverImagePath, newCoverPath);
                                comic.CoverImagePath = newCoverPath;
                                movedCovers++;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        errors++;
                        progress.Report($"  ✗ Error: {comic.Title} #{comic.IssueNumber} - {ex.Message}");
                    }
                }
            }

            return new OrganizeResult(movedFiles, movedCovers, errors);
        }
    }
}
