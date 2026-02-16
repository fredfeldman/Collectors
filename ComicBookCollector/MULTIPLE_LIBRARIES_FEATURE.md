# Multiple Libraries Feature

## Overview

The ComicBookCollector application now fully supports **multiple libraries**, allowing you to organize different comic collections with separate databases and settings. Each library is completely independent with its own:

- **Database**: Separate SQLite database file for comics
- **Default Folder**: Configurable default folder path for imports
- **Thumbnail Cache**: Separate thumbnail cache folder
- **Settings**: Library-specific application settings
- **Name**: Custom name to identify each library

## How It Works

### 1. Library Selection at Startup

When you launch the application, you'll see a **Library Selection** dialog that displays all your configured libraries:

- **List of Libraries**: Shows all available libraries with their names
- **Library Statistics**: Displays database size, number of comics, cache size, and last accessed date
- **Actions Available**:
  - **Open**: Opens the selected library
  - **New**: Creates a new library
  - **Rename**: Changes the name of a library
  - **Delete**: Removes a library (with option to delete or keep files)
  - **Cancel**: Exits the application

### 2. Switching Libraries at Runtime

You can switch between libraries without closing the application:

1. Go to **File → Switch Library...** in the menu
2. The Library Selection dialog appears
3. Select a different library and click **Open**
4. The application automatically:
   - Closes the current form
   - Opens a new form with the selected library
   - Loads the library's database and settings

### 3. Library Storage Structure

Each library is stored in a structured folder:

```
%LocalAppData%\ComicBookCollector\
├── libraries.json          # Master list of all libraries
├── last-library.txt        # ID of last opened library
└── Libraries\
    ├── {library-id-1}\
    │   ├── comicbooks.db       # SQLite database
    │   ├── settings.json       # Library-specific settings
    │   └── Thumbnails\         # Thumbnail cache
    └── {library-id-2}\
        ├── comicbooks.db
        ├── settings.json
        └── Thumbnails\
```

## Key Components

### LibraryConfig Class

Located in `LibraryConfig.cs`, this class represents a single library configuration:

```csharp
public class LibraryConfig
{
    public string Id { get; set; }                    // Unique identifier (GUID)
    public string Name { get; set; }                  // Display name
    public string DatabasePath { get; set; }          // Path to SQLite database
    public string DefaultFolder { get; set; }         // Default comic folder path
    public string ThumbnailCachePath { get; set; }    // Thumbnail cache location
    public DateTime CreatedDate { get; set; }         // When library was created
    public DateTime LastAccessedDate { get; set; }    // Last time library was opened
}
```

### LibraryManager Class

Located in `LibraryManager.cs`, this class manages all library configurations:

**Key Methods**:
- `Load()`: Loads library manager from disk
- `Save()`: Saves library manager to disk
- `AddLibrary(name)`: Creates a new library
- `RemoveLibrary(library, deleteFiles)`: Removes a library
- `RenameLibrary(library, newName)`: Renames a library
- `SetCurrentLibrary(library)`: Sets the active library
- `GetLibraryStats(library)`: Gets statistics about a library

### LibrarySelectionForm

Located in `LibrarySelectionForm.cs`, this is the UI for selecting/managing libraries:

**Features**:
- Lists all available libraries
- Shows library statistics (comic count, database size, cache size)
- Allows creating, renaming, and deleting libraries
- Double-click to open a library

### Form1 Integration

The main form (`Form1.cs`) is initialized with a specific library:

```csharp
public Form1(LibraryConfig library)
{
    // Store the current library
    _currentLibrary = library;

    // Update form title with library name
    this.Text = $"Comic Book Collector - {library.Name}";

    // Initialize context with library-specific database
    _context = new ComicBookContext(library.DatabasePath);

    // Load library-specific settings
    _settings = AppSettings.Load(library);

    // Initialize disk cache with library-specific path
    _diskCache = new ThumbnailDiskCache(library.ThumbnailCachePath);
}
```

### ComicBookContext Integration

The `ComicBookContext` class supports multiple databases:

```csharp
public ComicBookContext(string databasePath)
{
    _databasePath = databasePath;
}
```

### AppSettings Integration

Settings are stored per-library in `AppSettings.cs`:

```csharp
public static AppSettings Load(LibraryConfig library)
{
    string settingsPath = GetSettingsPath(library.Id);
    // Load library-specific settings
}

public void Save(string libraryId)
{
    string settingsPath = GetSettingsPath(libraryId);
    // Save library-specific settings
}
```

## Usage Examples

### Creating a New Library

1. Start the application
2. In the Library Selection dialog, click **New...**
3. Enter a name (e.g., "Marvel Collection", "DC Comics", "Manga")
4. Click **OK**
5. The new library is created with its own database and cache folder
6. Select and open the new library

### Switching Between Libraries

1. While using the application, go to **File → Switch Library...**
2. Select the library you want to switch to
3. Click **Open**
4. The application closes the current form and opens with the selected library

### Deleting a Library

1. In the Library Selection dialog, select the library to delete
2. Click **Delete...**
3. Choose whether to:
   - **Yes**: Delete the library AND all its files (database, cache) permanently
   - **No**: Remove from the list but keep the files on disk
   - **Cancel**: Don't delete anything
4. Confirm the action

**Note**: You cannot delete the last remaining library.

### Renaming a Library

1. In the Library Selection dialog, select the library to rename
2. Click **Rename...**
3. Enter the new name
4. Click **OK**

## Default Library

On first launch, a default library called **"My Comic Collection"** is automatically created using the legacy database path for backward compatibility:

```
%LocalAppData%\ComicBookCollector\
├── comicbooks.db       # Default/legacy database
└── Thumbnails\         # Default/legacy cache
```

## Benefits

1. **Organization**: Keep different collections separate (e.g., personal, work, kids)
2. **Performance**: Smaller databases are faster to query
3. **Isolation**: Changes in one library don't affect others
4. **Flexibility**: Different default folders for different libraries
5. **Backup**: Easy to backup specific libraries

## Technical Notes

### Thread Safety

The library switching mechanism properly handles resource cleanup:
- Disposes of the current form
- Closes database connections
- Clears image caches
- Opens fresh resources for the new library

### Backward Compatibility

The system maintains backward compatibility with single-library installations by:
- Creating a default library on first run
- Supporting legacy settings paths
- Migrating existing databases to the new structure

### Performance

Each library has:
- Its own optimized thumbnail cache (disk-based with LRU eviction)
- Separate database indexes for fast queries
- Independent memory caches

## Future Enhancements

Possible future improvements:
- Import/export library configurations
- Library backup and restore tools
- Shared settings across libraries
- Library synchronization across devices
- Library templates for quick setup

## Files Modified/Created

### Core Implementation
- `LibraryConfig.cs` - Library configuration model
- `LibraryManager.cs` - Library management logic
- `LibrarySelectionForm.cs` - Library selection UI
- `LibrarySelectionForm.Designer.cs` - UI designer code

### Integration Points
- `Program.cs` - Shows library selection at startup
- `Form1.cs` - Accepts library parameter in constructor
- `ComicBookContext.cs` - Supports library-specific database paths
- `AppSettings.cs` - Per-library settings storage
- `Form1.Designer.cs` - Switch Library menu item

## Configuration Files

### libraries.json
Stores the master list of all libraries:
```json
{
  "Libraries": [
    {
      "Id": "guid-1",
      "Name": "My Comic Collection",
      "DatabasePath": "path/to/database.db",
      "DefaultFolder": "path/to/comics",
      "ThumbnailCachePath": "path/to/cache",
      "CreatedDate": "2024-01-01T00:00:00",
      "LastAccessedDate": "2024-01-15T10:30:00"
    }
  ]
}
```

### last-library.txt
Contains the ID of the last opened library (for quick restore on next launch)

### settings.json (per library)
Library-specific settings stored in each library's folder

## Conclusion

The multiple libraries feature is fully implemented and ready to use! It provides a professional, organized way to manage multiple comic collections with complete isolation between libraries.
