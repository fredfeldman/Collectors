using System.Text.Json;

namespace ComicBookCollector
{
    public class AppSettings
    {
        private static string GetSettingsPath(string libraryId)
        {
            return Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "ComicBookCollector",
                "Libraries",
                libraryId,
                "settings.json");
        }

        public string LibraryFolder { get; set; } = string.Empty;
        public bool IsLibraryFolderLocked { get; set; } = false;
        public string ThumbnailCachePath { get; set; } = string.Empty;
        public int ThumbnailZoomLevel { get; set; } = 100;

        // NOTE: ComicVineApiKey and VerboseDebugLogging have been moved to GlobalAppSettings
        // These are now app-wide settings shared across all libraries

        // Legacy property for backward compatibility during migration
        // This will be removed in a future version once all users have migrated
        [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
        public string? ComicVineApiKey { get; set; }

        [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
        public bool? VerboseDebugLogging { get; set; }

        /// <summary>
        /// Loads settings for a specific library.
        /// </summary>
        public static AppSettings Load(LibraryConfig library)
        {
            string settingsPath = GetSettingsPath(library.Id);

            try
            {
                if (File.Exists(settingsPath))
                {
                    string json = File.ReadAllText(settingsPath);
                    var settings = JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();

                    // Ensure library-specific paths are set from the library config
                    settings.ThumbnailCachePath = library.ThumbnailCachePath;
                    if (string.IsNullOrEmpty(settings.LibraryFolder))
                    {
                        settings.LibraryFolder = library.DefaultFolder;
                    }

                    return settings;
                }
            }
            catch
            {
                // If loading fails, return default settings
            }

            var newSettings = new AppSettings
            {
                ThumbnailCachePath = library.ThumbnailCachePath,
                LibraryFolder = library.DefaultFolder
            };

            return newSettings;
        }

        /// <summary>
        /// Loads settings using the legacy path (for backward compatibility).
        /// </summary>
        public static AppSettings Load()
        {
            string legacyPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "ComicBookCollector",
                "settings.json");

            try
            {
                if (File.Exists(legacyPath))
                {
                    string json = File.ReadAllText(legacyPath);
                    return JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
                }
            }
            catch
            {
                // If loading fails, return default settings
            }

            var settings = new AppSettings();
            settings.ThumbnailCachePath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "ComicBookCollector",
                "Thumbnails");
            return settings;
        }

        /// <summary>
        /// Saves settings for a specific library.
        /// </summary>
        public void Save(string libraryId)
        {
            string settingsPath = GetSettingsPath(libraryId);

            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(settingsPath)!);
                string json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(settingsPath, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to save settings: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Saves settings to the legacy path (for backward compatibility).
        /// </summary>
        public void Save()
        {
            string legacyPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "ComicBookCollector",
                "settings.json");

            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(legacyPath)!);
                string json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(legacyPath, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to save settings: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
