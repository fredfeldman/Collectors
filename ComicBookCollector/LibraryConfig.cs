using System.Text.Json.Serialization;

namespace ComicBookCollector
{
    /// <summary>
    /// Represents a single library configuration with its own database and default folder.
    /// </summary>
    public class LibraryConfig
    {
        /// <summary>
        /// Unique identifier for the library.
        /// </summary>
        public string Id { get; set; } = Guid.NewGuid().ToString();

        /// <summary>
        /// Display name for the library.
        /// </summary>
        public string Name { get; set; } = "Default Library";

        /// <summary>
        /// Path to the SQLite database file for this library.
        /// </summary>
        public string DatabasePath { get; set; } = string.Empty;

        /// <summary>
        /// Default folder path for this library's comic books.
        /// </summary>
        public string DefaultFolder { get; set; } = string.Empty;

        /// <summary>
        /// Thumbnail cache path for this library.
        /// </summary>
        public string ThumbnailCachePath { get; set; } = string.Empty;

        /// <summary>
        /// Date when the library was created.
        /// </summary>
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        /// <summary>
        /// Date when the library was last accessed.
        /// </summary>
        public DateTime LastAccessedDate { get; set; } = DateTime.Now;

        /// <summary>
        /// Gets the display name with additional info.
        /// </summary>
        [JsonIgnore]
        public string DisplayName => $"{Name} ({Path.GetFileName(DatabasePath)})";

        /// <summary>
        /// Creates a new library configuration with default paths.
        /// </summary>
        public static LibraryConfig CreateNew(string name)
        {
            var id = Guid.NewGuid().ToString();
            var baseFolder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "ComicBookCollector",
                "Libraries",
                id);

            return new LibraryConfig
            {
                Id = id,
                Name = name,
                DatabasePath = Path.Combine(baseFolder, "comicbooks.db"),
                ThumbnailCachePath = Path.Combine(baseFolder, "Thumbnails"),
                DefaultFolder = string.Empty
            };
        }

        /// <summary>
        /// Ensures the library directories exist.
        /// </summary>
        public void EnsureDirectoriesExist()
        {
            if (!string.IsNullOrEmpty(DatabasePath))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(DatabasePath)!);
            }

            if (!string.IsNullOrEmpty(ThumbnailCachePath))
            {
                Directory.CreateDirectory(ThumbnailCachePath);
            }
        }
    }
}
