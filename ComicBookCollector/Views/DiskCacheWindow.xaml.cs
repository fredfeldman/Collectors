using System.Windows;

namespace ComicBookCollector
{
    public partial class DiskCacheWindow : Window
    {
        private readonly ThumbnailDiskCache _diskCache;

        public DiskCacheWindow(ThumbnailDiskCache diskCache)
        {
            InitializeComponent();
            _diskCache = diskCache;
            RefreshStats();
        }

        private ThumbnailDiskCache.CacheStatistics RefreshStats()
        {
            var stats = _diskCache.GetStatistics();
            FileCountText.Text = $"Cached Files: {stats.TotalFiles:N0}";
            SizeText.Text = $"Cache Size: {stats.TotalSizeMB} / {stats.MaxSizeMB}";
            UsageText.Text = $"Usage: {stats.UsagePercent:F1}%";
            UsageBar.Value = Math.Min(100, stats.UsagePercent);
            LocationText.Text = $"Location: {stats.CacheDirectory}";
            return stats;
        }

        private void OpenFolder_Click(object sender, RoutedEventArgs e) => Dialogs.OpenWithShell(this, _diskCache.CacheDirectory);

        private void Refresh_Click(object sender, RoutedEventArgs e) => RefreshStats();

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            var stats = _diskCache.GetStatistics();
            if (!Dialogs.Confirm(this,
                    $"This will delete all {stats.TotalFiles} cached thumbnails ({stats.TotalSizeMB}).\n\n" +
                    "Thumbnails will be regenerated on next view.\n\nContinue?",
                    "Clear Thumbnail Cache", MessageBoxImage.Warning))
                return;

            _diskCache.ClearCache();
            RefreshStats();
            Dialogs.Info(this, "Cache cleared successfully!", "Cache Cleared");
        }

        private void Close_Click(object sender, RoutedEventArgs e) => Close();
    }
}
