namespace ComicBookCollector
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            // Migrate ComicVine API key from legacy library-specific settings to global settings
            // This ensures backward compatibility when upgrading from older versions
            GlobalAppSettings.MigrateFromLegacySettings();

            // Load library manager
            var libraryManager = LibraryManager.Load();

            LibraryConfig? selectedLibrary = null;

            // If there's a current library (from last session), use it automatically
            if (libraryManager.CurrentLibrary != null)
            {
                selectedLibrary = libraryManager.CurrentLibrary;
            }
            else
            {
                // No last library found, show library selection dialog
                using (var librarySelectionForm = new LibrarySelectionForm(libraryManager))
                {
                    if (librarySelectionForm.ShowDialog() == DialogResult.OK && librarySelectionForm.SelectedLibrary != null)
                    {
                        selectedLibrary = librarySelectionForm.SelectedLibrary;
                    }
                    // If user cancels, the application exits
                }
            }

            // Run the main form with the selected library
            if (selectedLibrary != null)
            {
                Application.Run(new Form1(selectedLibrary));
            }
        }
    }
}