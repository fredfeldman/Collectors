using System.Text.Json;

namespace ComicBookCollector
{
    public class AppSettings
    {
        private static readonly string SettingsPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "ComicBookCollector",
            "settings.json");

        public string LibraryFolder { get; set; } = string.Empty;
        public bool IsLibraryFolderLocked { get; set; } = false;
        public string ThumbnailCachePath { get; set; } = string.Empty;
        public int ThumbnailZoomLevel { get; set; } = 100;
        public bool VerboseDebugLogging { get; set; } = false;
        public string ComicVineApiKey { get; set; } = string.Empty;

        public static AppSettings Load()
        {
            try
            {
                if (File.Exists(SettingsPath))
                {
                    string json = File.ReadAllText(SettingsPath);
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

        public void Save()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(SettingsPath)!);
                string json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(SettingsPath, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to save settings: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
