using System.Windows;

namespace ComicBookCollector
{
    public partial class PerformanceProfileWindow : Window
    {
        public PerformanceProfileWindow()
        {
            InitializeComponent();
            EnableProfiling.IsChecked = PerformanceProfiler.Instance.Enabled;
            OutputToDebug.IsChecked = PerformanceProfiler.Instance.OutputToDebug;
            RefreshReport();
        }

        private void RefreshReport() => ReportBox.Text = PerformanceProfiler.Instance.GetReport();

        private void Reset_Click(object sender, RoutedEventArgs e)
        {
            if (!Dialogs.Confirm(this, "This will clear all profiling data. Continue?", "Reset Profile"))
                return;
            PerformanceProfiler.Instance.Reset();
            RefreshReport();
            Dialogs.Info(this, "Profile data reset.", "Reset Complete");
        }

        private void Export_Click(object sender, RoutedEventArgs e)
        {
            string? fileName = Dialogs.PickSaveFile(this, "Export Performance Profile", "Text Files|*.txt|All Files|*.*",
                $"PerformanceProfile_{DateTime.Now:yyyyMMdd_HHmmss}.txt");
            if (fileName == null)
                return;

            try
            {
                File.WriteAllText(fileName, ReportBox.Text);
                Dialogs.Info(this, $"Profile exported to:\n{fileName}", "Export Complete");
            }
            catch (Exception ex)
            {
                Dialogs.Error(this, $"Failed to export profile:\n{ex.Message}", "Export Error");
            }
        }

        private void Refresh_Click(object sender, RoutedEventArgs e) => RefreshReport();

        private void WriteToDebug_Click(object sender, RoutedEventArgs e)
        {
            PerformanceProfiler.Instance.WriteReportToDebug();
            Dialogs.Info(this, "Performance report written to Debug output.\n\nView it in Visual Studio's Output window (Debug).", "Written to Debug");
        }

        private void EnableProfiling_Changed(object sender, RoutedEventArgs e) =>
            PerformanceProfiler.Instance.Enabled = EnableProfiling.IsChecked == true;

        private void OutputToDebug_Changed(object sender, RoutedEventArgs e) =>
            PerformanceProfiler.Instance.OutputToDebug = OutputToDebug.IsChecked == true;
    }
}
