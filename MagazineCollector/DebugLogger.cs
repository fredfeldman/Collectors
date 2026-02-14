namespace MagazineCollector
{
    public static class DebugLogger
    {
        private static readonly string LogPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "MagazineCollector",
            "debug.log");

        private static bool _verboseLogging = false;

        public static void SetVerboseLogging(bool enabled)
        {
            _verboseLogging = enabled;
        }

        public static void Log(string message)
        {
            if (!_verboseLogging) return;

            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(LogPath)!);
                File.AppendAllText(LogPath, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}\n");
            }
            catch
            {
                // Silently fail to avoid disrupting the application
            }
        }

        public static void LogException(string context, Exception ex)
        {
            Log($"{context}: {ex.GetType().Name} - {ex.Message}\n{ex.StackTrace}");
        }

        public static void ClearLog()
        {
            try
            {
                if (File.Exists(LogPath))
                {
                    File.Delete(LogPath);
                }
            }
            catch
            {
                // Silently fail
            }
        }
    }
}
