using System.Text.Json;

namespace ComicBookCollector
{
    /// <summary>
    /// Manages multiple library configurations and the currently active library.
    /// </summary>
    public class LibraryManager
    {
        private static readonly string ConfigPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "ComicBookCollector",
            "libraries.json");

        private static readonly string LastLibraryPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "ComicBookCollector",
            "last-library.txt");

        /// <summary>
        /// List of all configured libraries.
        /// </summary>
        public List<LibraryConfig> Libraries { get; set; } = new List<LibraryConfig>();

        /// <summary>
        /// Currently active library (not persisted).
        /// </summary>
        [System.Text.Json.Serialization.JsonIgnore]
        public LibraryConfig? CurrentLibrary { get; set; }

        /// <summary>
        /// Loads the library manager configuration from disk.
        /// </summary>
        public static LibraryManager Load()
        {
            try
            {
                if (File.Exists(ConfigPath))
                {
                    string json = File.ReadAllText(ConfigPath);
                    var manager = JsonSerializer.Deserialize<LibraryManager>(json) ?? new LibraryManager();
                    
                    // If no libraries exist, create a default one
                    if (manager.Libraries.Count == 0)
                    {
                        manager.CreateDefaultLibrary();
                    }

                    // Try to restore the last selected library
                    if (File.Exists(LastLibraryPath))
                    {
                        string lastLibraryId = File.ReadAllText(LastLibraryPath).Trim();
                        manager.CurrentLibrary = manager.Libraries.FirstOrDefault(l => l.Id == lastLibraryId);
                    }

                    // If no current library, select the first one
                    if (manager.CurrentLibrary == null && manager.Libraries.Count > 0)
                    {
                        manager.CurrentLibrary = manager.Libraries[0];
                    }

                    return manager;
                }
            }
            catch
            {
                // If loading fails, create new manager
            }

            var newManager = new LibraryManager();
            newManager.CreateDefaultLibrary();
            return newManager;
        }

        /// <summary>
        /// Saves the library manager configuration to disk.
        /// </summary>
        public void Save()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(ConfigPath)!);
                string json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(ConfigPath, json);

                // Save the last selected library ID
                if (CurrentLibrary != null)
                {
                    File.WriteAllText(LastLibraryPath, CurrentLibrary.Id);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to save library configuration: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Creates a default library if none exists.
        /// </summary>
        private void CreateDefaultLibrary()
        {
            var defaultLibrary = new LibraryConfig
            {
                Name = "My Comic Collection",
                DatabasePath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "ComicBookCollector",
                    "comicbooks.db"),
                ThumbnailCachePath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "ComicBookCollector",
                    "Thumbnails"),
                DefaultFolder = string.Empty
            };

            Libraries.Add(defaultLibrary);
            CurrentLibrary = defaultLibrary;
        }

        /// <summary>
        /// Adds a new library to the configuration.
        /// </summary>
        public LibraryConfig AddLibrary(string name)
        {
            var library = LibraryConfig.CreateNew(name);
            library.EnsureDirectoriesExist();
            Libraries.Add(library);
            Save();
            return library;
        }

        /// <summary>
        /// Removes a library from the configuration.
        /// </summary>
        public bool RemoveLibrary(LibraryConfig library, bool deleteFiles = false)
        {
            if (Libraries.Count <= 1)
            {
                MessageBox.Show("Cannot delete the last library. At least one library must exist.", "Cannot Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            var result = MessageBox.Show(
                $"Are you sure you want to remove the library '{library.Name}'?{(deleteFiles ? "\n\nWARNING: This will permanently delete the database and cache files!" : "")}",
                "Confirm Remove Library",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                Libraries.Remove(library);

                if (deleteFiles)
                {
                    try
                    {
                        // Delete database file
                        if (File.Exists(library.DatabasePath))
                        {
                            File.Delete(library.DatabasePath);
                        }

                        // Delete thumbnail cache directory
                        if (Directory.Exists(library.ThumbnailCachePath))
                        {
                            Directory.Delete(library.ThumbnailCachePath, true);
                        }

                        // Delete parent directory if empty
                        var parentDir = Path.GetDirectoryName(library.DatabasePath);
                        if (Directory.Exists(parentDir) && !Directory.EnumerateFileSystemEntries(parentDir).Any())
                        {
                            Directory.Delete(parentDir);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Library removed but failed to delete some files: {ex.Message}", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }

                // If the current library was deleted, switch to the first available one
                if (CurrentLibrary?.Id == library.Id)
                {
                    CurrentLibrary = Libraries.FirstOrDefault();
                }

                Save();
                return true;
            }

            return false;
        }

        /// <summary>
        /// Renames a library.
        /// </summary>
        public void RenameLibrary(LibraryConfig library, string newName)
        {
            library.Name = newName;
            Save();
        }

        /// <summary>
        /// Sets the current active library and updates the last accessed date.
        /// </summary>
        public void SetCurrentLibrary(LibraryConfig library)
        {
            CurrentLibrary = library;
            library.LastAccessedDate = DateTime.Now;
            library.EnsureDirectoriesExist();
            Save();
        }

        /// <summary>
        /// Gets statistics about a library (comic count, database size, etc.).
        /// </summary>
        public string GetLibraryStats(LibraryConfig library)
        {
            var stats = new List<string>();

            // Database size
            if (File.Exists(library.DatabasePath))
            {
                var fileInfo = new FileInfo(library.DatabasePath);
                stats.Add($"Database: {FormatBytes(fileInfo.Length)}");

                // Try to get comic count
                try
                {
                    using var context = new ComicBookContext(library.DatabasePath);
                    int count = context.ComicBooks.Count();
                    stats.Add($"Comics: {count:N0}");
                }
                catch
                {
                    stats.Add("Comics: Unknown");
                }
            }
            else
            {
                stats.Add("Database: Not created");
            }

            // Cache size
            if (Directory.Exists(library.ThumbnailCachePath))
            {
                try
                {
                    var dirInfo = new DirectoryInfo(library.ThumbnailCachePath);
                    long totalSize = dirInfo.GetFiles("*", SearchOption.AllDirectories).Sum(f => f.Length);
                    stats.Add($"Cache: {FormatBytes(totalSize)}");
                }
                catch
                {
                    stats.Add("Cache: Unknown");
                }
            }
            else
            {
                stats.Add("Cache: Empty");
            }

            return string.Join(" | ", stats);
        }

        private static string FormatBytes(long bytes)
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
