# Global Settings Migration - ComicVine API Key

## Overview
The ComicVine API Key has been moved from library-specific settings to global app-wide settings. This makes more sense because the API key is tied to your ComicVine account, not to individual comic libraries.

## Changes Made

### 1. New `GlobalAppSettings` Class
Created `GlobalAppSettings.cs` to manage app-wide settings that apply across all libraries:
- **ComicVineApiKey**: Shared API key for all libraries
- **VerboseDebugLogging**: Global debug logging flag

### 2. Settings Storage
- **Library-specific settings**: `%LOCALAPPDATA%\ComicBookCollector\Libraries\{libraryId}\settings.json`
  - LibraryFolder
  - IsLibraryFolderLocked
  - ThumbnailZoomLevel
  
- **Global settings**: `%LOCALAPPDATA%\ComicBookCollector\global_settings.json`
  - ComicVineApiKey
  - VerboseDebugLogging

### 3. Automatic Migration
The app automatically migrates the ComicVine API key from the first library that has one configured to the new global settings file on first launch after upgrade.

## Benefits

### 1. Better User Experience
- Set API key once, use across all libraries
- No need to configure the same key for each library

### 2. Logical Organization
- API key is tied to your ComicVine account, not to a specific library
- Clearer separation between global and library-specific settings

### 3. Backward Compatibility
- Automatic migration ensures no data loss
- Legacy properties retained temporarily for smooth transition

## Usage

### Setting the API Key
1. Open any library
2. Go to **File > Preferences**
3. Enter your ComicVine API key
4. The key is automatically saved to global settings
5. All libraries now have access to the same key

### For Developers
```csharp
// Load global settings
var globalSettings = GlobalAppSettings.Load();

// Use the API key
var service = new ComicVineService(globalSettings.ComicVineApiKey);

// Save global settings
globalSettings.ComicVineApiKey = "your-api-key";
globalSettings.Save();
```

## Migration Process

### On First Launch After Upgrade
1. App calls `GlobalAppSettings.MigrateFromLegacySettings()` in `Program.Main()`
2. Checks each library for an existing ComicVine API key
3. Copies the first found API key to `global_settings.json`
4. User continues using the app with no interruption

### Legacy Compatibility
The `AppSettings` class retains nullable `ComicVineApiKey` and `VerboseDebugLogging` properties with `JsonIgnore` attributes for backward compatibility during the transition period.

## Files Modified

### New Files
- `GlobalAppSettings.cs` - Global settings management

### Modified Files
- `AppSettings.cs` - Removed ComicVineApiKey (kept as nullable for migration)
- `Form1.cs` - Uses GlobalAppSettings for API key
- `MetadataForm.cs` - Uses GlobalAppSettings for API key
- `ComicBookForm.cs` - Uses GlobalAppSettings for API key
- `PreferencesForm.cs` - Saves API key to global settings
- `Program.cs` - Calls migration on startup

## Testing Checklist

- [x] New users can set API key in preferences
- [x] API key is saved to global_settings.json
- [x] All libraries have access to the same API key
- [x] ComicVine search works in all forms (MetadataForm, ComicBookForm)
- [x] "Find Missing Issues" feature works
- [x] Existing users see their API key migrated automatically
- [x] Build succeeds with no errors

## Future Cleanup
In a future version (after all users have migrated), the legacy `ComicVineApiKey` property can be removed from `AppSettings.cs`.
