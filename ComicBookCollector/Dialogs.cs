using System.Windows;
using Microsoft.Win32;

namespace ComicBookCollector
{
    /// <summary>
    /// Message boxes and file/folder pickers for the WPF UI.
    /// Pass the owning window (or null to use the active window).
    /// </summary>
    public static class Dialogs
    {
        private static Window? ResolveOwner(Window? owner)
        {
            if (owner != null)
                return owner;
            var app = Application.Current;
            return app?.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive) ?? app?.MainWindow;
        }

        private static MessageBoxResult Show(Window? owner, string message, string title, MessageBoxButton buttons,
            MessageBoxImage image, MessageBoxResult defaultResult = MessageBoxResult.None)
        {
            var resolved = ResolveOwner(owner);
            return resolved != null && resolved.IsVisible
                ? MessageBox.Show(resolved, message, title, buttons, image, defaultResult)
                : MessageBox.Show(message, title, buttons, image, defaultResult);
        }

        public static void Info(Window? owner, string message, string title) =>
            Show(owner, message, title, MessageBoxButton.OK, MessageBoxImage.Information);

        public static void Warn(Window? owner, string message, string title) =>
            Show(owner, message, title, MessageBoxButton.OK, MessageBoxImage.Warning);

        public static void Error(Window? owner, string message, string title) =>
            Show(owner, message, title, MessageBoxButton.OK, MessageBoxImage.Error);

        /// <summary>Yes/No question; returns true for Yes.</summary>
        public static bool Confirm(Window? owner, string message, string title,
            MessageBoxImage image = MessageBoxImage.Question, bool defaultNo = false) =>
            Show(owner, message, title, MessageBoxButton.YesNo, image,
                defaultNo ? MessageBoxResult.No : MessageBoxResult.Yes) == MessageBoxResult.Yes;

        /// <summary>Yes/No/Cancel question.</summary>
        public static MessageBoxResult YesNoCancel(Window? owner, string message, string title,
            MessageBoxImage image = MessageBoxImage.Question) =>
            Show(owner, message, title, MessageBoxButton.YesNoCancel, image);

        /// <summary>Folder picker; returns the selected folder or null.</summary>
        public static string? PickFolder(Window? owner, string title, string? initialFolder = null)
        {
            var dialog = new OpenFolderDialog { Title = title, Multiselect = false };
            if (!string.IsNullOrEmpty(initialFolder) && Directory.Exists(initialFolder))
                dialog.InitialDirectory = initialFolder;
            return dialog.ShowDialog(ResolveOwner(owner)) == true ? dialog.FolderName : null;
        }

        /// <summary>Open-file picker; returns the selected file or null.</summary>
        public static string? PickFile(Window? owner, string title, string filter, string? initialFolder = null)
        {
            var dialog = new OpenFileDialog { Title = title, Filter = filter };
            if (!string.IsNullOrEmpty(initialFolder) && Directory.Exists(initialFolder))
                dialog.InitialDirectory = initialFolder;
            return dialog.ShowDialog(ResolveOwner(owner)) == true ? dialog.FileName : null;
        }

        /// <summary>Save-file picker; returns the chosen path or null.</summary>
        public static string? PickSaveFile(Window? owner, string title, string filter, string fileName = "")
        {
            var dialog = new SaveFileDialog { Title = title, Filter = filter, FileName = fileName };
            return dialog.ShowDialog(ResolveOwner(owner)) == true ? dialog.FileName : null;
        }

        /// <summary>Opens a file or folder with the shell (default app / Explorer).</summary>
        public static void OpenWithShell(Window? owner, string path)
        {
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo { FileName = path, UseShellExecute = true });
            }
            catch (Exception ex)
            {
                Error(owner, $"Failed to open:\n{path}\n\n{ex.Message}", "Error");
            }
        }
    }
}
