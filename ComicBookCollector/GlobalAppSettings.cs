using System.Text.Json;

namespace ComicBookCollector
{
    /// <summary>
    /// Global application settings that apply across all libraries.
    /// These settings are shared by all libraries and stored in a single location.
    /// </summary>
    public class GlobalAppSettings
    {
        private static readonly string _globalSettingsPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "ComicBookCollector",
            "global_settings.json");

        /// <summary>
        /// ComicVine API key for metadata lookup. This is shared across all libraries
        /// since it's tied to the user's ComicVine account, not to individual libraries.
        /// </summary>
        public string ComicVineApiKey { get; set; } = string.Empty;

        /// <summary>
        /// Enable verbose debug logging globally.
        /// </summary>
        public bool VerboseDebugLogging { get; set; } = false;

        /// <summary>
        /// Loads global settings from disk.
        /// </summary>
        public static GlobalAppSettings Load()
        {
            try
            {
                if (File.Exists(_globalSettingsPath))
                {
                    string json = File.ReadAllText(_globalSettingsPath);
                    var settings = JsonSerializer.Deserialize<GlobalAppSettings>(json);
                    if (settings != null)
                    {
                        return settings;
                    }
                }
            }
            catch (Exception ex)
            {
                DebugLogger.LogException("Loading global settings", ex);
            }

            // Return default settings if file doesn't exist or loading fails
            return new GlobalAppSettings();
        }

        /// <summary>
        /// Saves global settings to disk.
        /// </summary>
        public void Save()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_globalSettingsPath)!);
                string json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(_globalSettingsPath, json);
            }
            catch (Exception ex)
            {
                DebugLogger.LogException("Saving global settings", ex);
                MessageBox.Show($"Failed to save global settings: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Migrates ComicVineApiKey from legacy library-specific settings to global settings.
        /// This is called during the first load to ensure backward compatibility.
        /// </summary>
        public static void MigrateFromLegacySettings()
        {
            try
            {
                // Load library manager to get all libraries
                var libraryManager = LibraryManager.Load();

                // Check each library for an API key
                foreach (var library in libraryManager.Libraries)
                {
                    try
                    {
                        var legacySettings = AppSettings.Load(library);
                        if (!string.IsNullOrEmpty(legacySettings.ComicVineApiKey))
                        {
                            // Found an API key in a library, migrate it to global settings
                            var globalSettings = Load();
                            if (string.IsNullOrEmpty(globalSettings.ComicVineApiKey))
                            {
                                globalSettings.ComicVineApiKey = legacySettings.ComicVineApiKey;
                                globalSettings.Save();
                                DebugLogger.Log($"Migrated ComicVine API key from library '{library.Name}' to global settings");
                            }
                            break; // Only migrate from the first library with an API key
                        }
                    }
                    catch
                    {
                        // Skip libraries that can't be loaded
                    }
                }
            }
            catch (Exception ex)
            {
                DebugLogger.LogException("Migrating ComicVine API key from legacy settings", ex);
            }
        }
    }
}
