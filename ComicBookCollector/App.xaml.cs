using System.Windows;
using System.Windows.Threading;

namespace ComicBookCollector
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            // Built-in Fluent theme (follows the Windows light/dark setting and accent color)
            ThemeMode = ThemeMode.System;
            base.OnStartup(e);

            DispatcherUnhandledException += OnDispatcherUnhandledException;

            // Migrate ComicVine API key from legacy library-specific settings to global settings
            GlobalAppSettings.MigrateFromLegacySettings();

            var libraryManager = LibraryManager.Load();

            // Reopen the library from the last session; otherwise let the user pick one
            LibraryConfig? selectedLibrary = libraryManager.CurrentLibrary;
            if (selectedLibrary == null)
            {
                var selection = new LibrarySelectionWindow(libraryManager);
                if (selection.ShowDialog() == true)
                    selectedLibrary = selection.SelectedLibrary;
            }

            if (selectedLibrary == null)
            {
                Shutdown();
                return;
            }

            var mainWindow = new MainWindow(selectedLibrary);
            MainWindow = mainWindow;
            // Switching libraries opens a new main window before closing the old one
            ShutdownMode = ShutdownMode.OnLastWindowClose;
            mainWindow.Show();
        }

        private static void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            DebugLogger.LogException("Unhandled UI exception", e.Exception);
            Dialogs.Error(null, $"An unexpected error occurred:\n\n{e.Exception.Message}", "Error");
            e.Handled = true;
        }
    }
}
