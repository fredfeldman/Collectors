using System.Diagnostics;

namespace ComicBookCollector
{
    public static class DebugLogger
    {
        private static readonly string LogFilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "ComicBookCollector",
            "debug.log");

        private static readonly object _lock = new object();

        static DebugLogger()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(LogFilePath)!);
            }
            catch { }
        }

        public static void Log(string message)
        {
            string logMessage = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] {message}";
            
            // Write to Debug output (visible in VS Output window)
            Debug.WriteLine(logMessage);

            // Write to log file
            try
            {
                lock (_lock)
                {
                    File.AppendAllText(LogFilePath, logMessage + Environment.NewLine);
                }
            }
            catch
            {
                // Silently fail if we can't write to log file
            }
        }

        public static void LogException(string context, Exception ex)
        {
            Log($"ERROR in {context}: {ex.GetType().Name} - {ex.Message}");
            if (ex.InnerException != null)
            {
                Log($"  Inner Exception: {ex.InnerException.GetType().Name} - {ex.InnerException.Message}");
            }
            Log($"  Stack Trace: {ex.StackTrace}");
        }

        public static string GetLogFilePath()
        {
            return LogFilePath;
        }
    }
}
