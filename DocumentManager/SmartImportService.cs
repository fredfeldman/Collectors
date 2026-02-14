using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace DocumentManager
{
    public class SmartImportService
    {
        public class ImportResult
        {
            public int FilesProcessed { get; set; }
            public int FilesImported { get; set; }
            public int FilesSkipped { get; set; }
            public int FilesRenamed { get; set; }
            public List<string> Errors { get; set; } = new List<string>();
            public List<string> WarningMessages { get; set; } = new List<string>();
            public Dictionary<string, string> FileMapping { get; set; } = new Dictionary<string, string>();
        }

        public class ImportOptions
        {
            public string SourceFolder { get; set; } = string.Empty;
            public string DestinationFolder { get; set; } = string.Empty;
            public bool PreserveSourceStructure { get; set; } = true;
            public bool OverwriteExisting { get; set; } = false;
            public bool AutoRenameConflicts { get; set; } = true;
            public bool DeleteSourceFiles { get; set; } = false;
            public bool ExtractThumbnails { get; set; } = true;
            public string[] FileExtensions { get; set; } = new[] 
            { 
                "*.pdf", "*.txt", "*.rtf", "*.doc", "*.docx", 
                "*.xls", "*.xlsx", "*.ppt", "*.pptx", 
                "*.jpg", "*.jpeg", "*.png", "*.gif", "*.bmp" 
            };
        }

        /// <summary>
        /// Preview what files would be imported without actually moving them
        /// </summary>
        public ImportResult PreviewImport(ImportOptions options)
        {
            var result = new ImportResult();

            if (string.IsNullOrEmpty(options.SourceFolder) || !Directory.Exists(options.SourceFolder))
            {
                result.Errors.Add("Source folder does not exist or is invalid.");
                return result;
            }

            if (string.IsNullOrEmpty(options.DestinationFolder))
            {
                result.Errors.Add("Destination folder is not specified.");
                return result;
            }

            try
            {
                var sourceFiles = GetFilesToImport(options.SourceFolder, options.FileExtensions);
                result.FilesProcessed = sourceFiles.Count;

                foreach (var sourceFile in sourceFiles)
                {
                    var destinationPath = BuildDestinationPath(
                        sourceFile,
                        options.SourceFolder,
                        options.DestinationFolder,
                        options.PreserveSourceStructure);

                    if (File.Exists(destinationPath))
                    {
                        if (options.AutoRenameConflicts)
                        {
                            destinationPath = GetUniqueFilePath(destinationPath);
                            result.FilesRenamed++;
                            result.WarningMessages.Add($"Will rename: {Path.GetFileName(sourceFile)} (file exists)");
                        }
                        else if (!options.OverwriteExisting)
                        {
                            result.FilesSkipped++;
                            result.WarningMessages.Add($"Will skip: {Path.GetFileName(sourceFile)} (file exists)");
                            continue;
                        }
                        else
                        {
                            result.WarningMessages.Add($"Will overwrite: {destinationPath}");
                        }
                    }

                    result.FilesImported++;
                    result.FileMapping[sourceFile] = destinationPath;
                }
            }
            catch (Exception ex)
            {
                result.Errors.Add($"Preview failed: {ex.Message}");
            }

            return result;
        }

        /// <summary>
        /// Execute the import operation, moving files to the library location
        /// </summary>
        public ImportResult ExecuteImport(ImportOptions options, IProgress<(int current, int total, string message)>? progress = null)
        {
            var result = new ImportResult();

            if (string.IsNullOrEmpty(options.SourceFolder) || !Directory.Exists(options.SourceFolder))
            {
                result.Errors.Add("Source folder does not exist or is invalid.");
                return result;
            }

            if (string.IsNullOrEmpty(options.DestinationFolder))
            {
                result.Errors.Add("Destination folder is not specified.");
                return result;
            }

            // Ensure destination folder exists
            try
            {
                Directory.CreateDirectory(options.DestinationFolder);
            }
            catch (Exception ex)
            {
                result.Errors.Add($"Failed to create destination folder: {ex.Message}");
                return result;
            }

            try
            {
                var sourceFiles = GetFilesToImport(options.SourceFolder, options.FileExtensions);
                result.FilesProcessed = sourceFiles.Count;

                for (int i = 0; i < sourceFiles.Count; i++)
                {
                    var sourceFile = sourceFiles[i];
                    var fileName = Path.GetFileName(sourceFile);

                    try
                    {
                        progress?.Report((i + 1, sourceFiles.Count, $"Processing: {fileName}"));

                        var destinationPath = BuildDestinationPath(
                            sourceFile,
                            options.SourceFolder,
                            options.DestinationFolder,
                            options.PreserveSourceStructure);

                        // Create destination directory if it doesn't exist
                        var destinationDir = Path.GetDirectoryName(destinationPath);
                        if (!string.IsNullOrEmpty(destinationDir))
                        {
                            Directory.CreateDirectory(destinationDir);
                        }

                        // Check if file exists at destination
                        if (File.Exists(destinationPath))
                        {
                            if (options.AutoRenameConflicts)
                            {
                                destinationPath = GetUniqueFilePath(destinationPath);
                                result.FilesRenamed++;
                                result.WarningMessages.Add($"Renamed: {fileName} to {Path.GetFileName(destinationPath)}");
                            }
                            else if (!options.OverwriteExisting)
                            {
                                result.FilesSkipped++;
                                result.WarningMessages.Add($"Skipped: {fileName} (file already exists)");
                                continue;
                            }
                        }

                        // Move or copy the file
                        if (options.DeleteSourceFiles)
                        {
                            // Move the file
                            File.Move(sourceFile, destinationPath, options.OverwriteExisting);
                            DebugLogger.Log($"Moved: {sourceFile} -> {destinationPath}");
                        }
                        else
                        {
                            // Copy the file
                            File.Copy(sourceFile, destinationPath, options.OverwriteExisting);
                            DebugLogger.Log($"Copied: {sourceFile} -> {destinationPath}");
                        }

                        result.FilesImported++;
                        result.FileMapping[sourceFile] = destinationPath;
                    }
                    catch (Exception ex)
                    {
                        result.Errors.Add($"Failed to import {fileName}: {ex.Message}");
                        DebugLogger.LogException($"Import error for {fileName}", ex);
                    }
                }

                // Clean up empty source directories if files were moved
                if (options.DeleteSourceFiles && result.FilesImported > 0)
                {
                    try
                    {
                        CleanupEmptyDirectories(options.SourceFolder);
                    }
                    catch (Exception ex)
                    {
                        result.WarningMessages.Add($"Could not clean up empty folders: {ex.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                result.Errors.Add($"Import failed: {ex.Message}");
            }

            return result;
        }

        /// <summary>
        /// Get all files to import from source folder
        /// </summary>
        private List<string> GetFilesToImport(string sourceFolder, string[] extensions)
        {
            var files = new List<string>();

            foreach (var extension in extensions)
            {
                try
                {
                    var foundFiles = Directory.GetFiles(sourceFolder, extension, SearchOption.AllDirectories);
                    files.AddRange(foundFiles);
                }
                catch (Exception ex)
                {
                    DebugLogger.LogException($"Error searching for {extension} files", ex);
                }
            }

            return files.Distinct().OrderBy(f => f).ToList();
        }

        /// <summary>
        /// Build the destination path, preserving folder structure if requested
        /// </summary>
        private string BuildDestinationPath(string sourceFilePath, string sourceFolder, string destinationFolder, bool preserveStructure)
        {
            if (!preserveStructure)
            {
                // Just copy to root of destination folder
                return Path.Combine(destinationFolder, Path.GetFileName(sourceFilePath));
            }

            // Preserve the relative folder structure
            var relativePath = Path.GetRelativePath(sourceFolder, sourceFilePath);
            return Path.Combine(destinationFolder, relativePath);
        }

        /// <summary>
        /// Generate a unique file path by appending a number if file exists
        /// </summary>
        private string GetUniqueFilePath(string filePath)
        {
            if (!File.Exists(filePath))
                return filePath;

            var directory = Path.GetDirectoryName(filePath) ?? string.Empty;
            var fileNameWithoutExtension = Path.GetFileNameWithoutExtension(filePath);
            var extension = Path.GetExtension(filePath);

            int counter = 1;
            string newPath;

            do
            {
                var newFileName = $"{fileNameWithoutExtension} ({counter}){extension}";
                newPath = Path.Combine(directory, newFileName);
                counter++;
            }
            while (File.Exists(newPath));

            return newPath;
        }

        /// <summary>
        /// Remove empty directories from the source folder after moving files
        /// </summary>
        private void CleanupEmptyDirectories(string rootFolder)
        {
            foreach (var directory in Directory.GetDirectories(rootFolder, "*", SearchOption.AllDirectories).OrderByDescending(d => d.Length))
            {
                try
                {
                    if (!Directory.EnumerateFileSystemEntries(directory).Any())
                    {
                        Directory.Delete(directory, false);
                        DebugLogger.Log($"Removed empty directory: {directory}");
                    }
                }
                catch (Exception ex)
                {
                    DebugLogger.LogException($"Could not delete directory: {directory}", ex);
                }
            }
        }

        /// <summary>
        /// Validate that the import operation is safe to perform
        /// </summary>
        public List<string> ValidateImportOptions(ImportOptions options)
        {
            var errors = new List<string>();

            if (string.IsNullOrEmpty(options.SourceFolder))
            {
                errors.Add("Source folder is not specified.");
            }
            else if (!Directory.Exists(options.SourceFolder))
            {
                errors.Add("Source folder does not exist.");
            }

            if (string.IsNullOrEmpty(options.DestinationFolder))
            {
                errors.Add("Destination folder is not specified.");
            }

            // Check if source and destination are the same
            if (!string.IsNullOrEmpty(options.SourceFolder) && !string.IsNullOrEmpty(options.DestinationFolder))
            {
                try
                {
                    var sourcePath = Path.GetFullPath(options.SourceFolder);
                    var destPath = Path.GetFullPath(options.DestinationFolder);

                    if (sourcePath.Equals(destPath, StringComparison.OrdinalIgnoreCase))
                    {
                        errors.Add("Source and destination folders cannot be the same.");
                    }

                    // Check if destination is inside source or vice versa
                    if (destPath.StartsWith(sourcePath + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                    {
                        errors.Add("Destination folder cannot be inside the source folder.");
                    }
                }
                catch (Exception ex)
                {
                    errors.Add($"Error validating paths: {ex.Message}");
                }
            }

            return errors;
        }
    }
}
