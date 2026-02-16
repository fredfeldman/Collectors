# Global Settings Quick Reference

## Setting the ComicVine API Key

### Where to Set It
**File > Preferences** (in any library)

The API key is now **global** - set it once and all libraries can use it.

## Storage Locations

### Global Settings (Shared)
```
%LOCALAPPDATA%\ComicBookCollector\global_settings.json
```
- ComicVineApiKey
- VerboseDebugLogging

### Library-Specific Settings
```
%LOCALAPPDATA%\ComicBookCollector\Libraries\{libraryId}\settings.json
```
- LibraryFolder
- IsLibraryFolderLocked
- ThumbnailZoomLevel

## Code Usage

### Loading Global Settings
```csharp
var globalSettings = GlobalAppSettings.Load();
string apiKey = globalSettings.ComicVineApiKey;
```

### Saving Global Settings
```csharp
globalSettings.ComicVineApiKey = "your-key-here";
globalSettings.Save();
```

### Loading Library Settings
```csharp
var settings = AppSettings.Load(library);
int zoomLevel = settings.ThumbnailZoomLevel;
```

## Migration
Automatic on first launch after upgrade. No user action required.

## Benefits
✓ Set API key once for all libraries  
✓ Logical organization of settings  
✓ Automatic backward compatibility
