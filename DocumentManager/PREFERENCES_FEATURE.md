# Preferences Dialog Feature

## Overview

DocumentManager now includes a comprehensive Preferences dialog that allows you to configure the application's settings, including the default library folder, thumbnail cache location, and debug logging options.

## Accessing Preferences

**Menu Bar**: File → Preferences...

Or press the keyboard shortcut when available.

## Preference Settings

### 1. Document Library Folder

**Purpose**: Sets the default location for storing and scanning documents.

**Features**:
- **Browse Button**: Select a folder using the folder browser dialog
- **Lock Option**: Prevent changes to the library folder during import operations
- **Auto-Create**: If the folder doesn't exist, you'll be prompted to create it when saving

**Use Cases**:
- Set a dedicated folder for organized document storage
- Point to a network drive or cloud-synced folder
- Organize documents in a specific directory structure

**Lock Library Folder**:
- When checked, prevents accidental changes to the library location
- Useful when you have an established document organization system
- Can be unchecked if you need to change the library location

### 2. Thumbnail Cache Folder

**Purpose**: Location for storing thumbnail preview images.

**Features**:
- **Browse Button**: Select where thumbnail images should be cached
- **Clear Cache Button**: Delete all cached thumbnail images
- **Auto-Managed**: Folder is automatically created if it doesn't exist

**Default Location**: `%LocalAppData%\DocumentManager\Thumbnails`

**Why Clear Cache**:
- Free up disk space
- Force regeneration of thumbnails (if some appear corrupted)
- Clean up after major document reorganization

**Clear Cache Process**:
1. Click "Clear Thumbnail Cache"
2. Confirm the action
3. All cached thumbnail files are deleted
4. Thumbnails will be regenerated when documents are viewed

### 3. Debug Settings

**Purpose**: Control diagnostic logging for troubleshooting.

**Features**:
- **Verbose Logging Checkbox**: Enable detailed logging
- **Clear Debug Log Button**: Delete the current log file

**Debug Log Location**: `%LocalAppData%\DocumentManager\debug.log`

**When to Enable Verbose Logging**:
- Troubleshooting import issues
- Investigating file type detection problems
- Debugging thumbnail extraction failures
- Reporting bugs to developers

**What Gets Logged**:
- File operations (import, scan, delete)
- Thumbnail extraction attempts and results
- Database operations
- Error messages with stack traces
- File type detection details

## Using the Preferences Dialog

### Opening Preferences

1. Launch DocumentManager
2. Click **File** menu
3. Select **Preferences...**
4. The Preferences dialog will open

### Changing Library Folder

1. In the Preferences dialog
2. Under "Document Library Folder" section
3. Click **Browse...**
4. Select your desired folder
5. Optionally check "Lock library folder"
6. Click **Save**

### Changing Thumbnail Cache

1. In the Preferences dialog
2. Under "Thumbnail Cache Folder" section
3. Click **Browse...**
4. Select your desired cache location
5. Click **Save**

### Clearing Thumbnail Cache

1. In the Preferences dialog
2. Under "Thumbnail Cache Folder" section
3. Click **Clear Thumbnail Cache**
4. Confirm the action
5. A message will show how many files were deleted

### Enabling Debug Logging

1. In the Preferences dialog
2. Under "Debug Settings" section
3. Check "Enable verbose debug logging"
4. Click **Save**
5. Logging will begin immediately

### Viewing Debug Log

The debug log file is located at:
```
%LocalAppData%\DocumentManager\debug.log
```

You can open it with any text editor (Notepad, VS Code, etc.)

### Clearing Debug Log

1. In the Preferences dialog
2. Under "Debug Settings" section
3. Click **Clear Debug Log**
4. Confirm the action
5. The log file will be deleted

## Saving Changes

After making changes:
1. Click the **Save** button
2. A confirmation message will appear
3. The dialog will close
4. Settings take effect immediately

To discard changes:
- Click **Cancel** button
- Or press ESC key
- Or close the dialog with the X button

## Validation

### Library Folder Validation

When you save:
- If the folder doesn't exist, you'll be asked to create it
- If creation fails, you'll see an error message
- You can choose to cancel and select a different folder

### Path Requirements

- Library folder must be a valid Windows path
- You must have write permissions to the folder
- Network paths are supported but may be slower

## Best Practices

### Library Folder

1. **Use Dedicated Folder**: Create a specific folder for DocumentManager
2. **Consider Backup**: Choose a location that's included in your backup strategy
3. **Network Drives**: If using network storage, ensure reliable connectivity
4. **Cloud Sync**: Can use OneDrive, Dropbox, etc. but be aware of sync delays

### Thumbnail Cache

1. **Local Storage**: Keep on local drive for best performance
2. **Regular Clearing**: Clear cache periodically if disk space is limited
3. **SSD vs HDD**: SSD storage will improve thumbnail loading speed

### Debug Logging

1. **Enable When Needed**: Only enable when troubleshooting
2. **Disable After**: Turn off verbose logging once issues are resolved
3. **Clear Periodically**: Clear log files to prevent excessive disk usage
4. **Privacy**: Log files may contain file paths and names

## Troubleshooting

### "Folder Not Found" Error

**Cause**: Selected folder doesn't exist  
**Solution**: 
- Click "Yes" to create the folder
- Or select an existing folder

### "Access Denied" Error

**Cause**: Insufficient permissions  
**Solution**:
- Choose a folder you have write access to
- Run application as administrator (not recommended)
- Change folder permissions

### Thumbnail Cache Not Clearing

**Cause**: Files in use or permission issues  
**Solution**:
- Close all document viewers
- Try again after restarting the application
- Check file permissions

### Changes Not Saving

**Cause**: Write permission issues  
**Solution**:
- Check settings file location: `%LocalAppData%\DocumentManager\settings.json`
- Ensure you have write permissions
- Try running as administrator

## Settings File Location

All settings are stored in:
```
%LocalAppData%\DocumentManager\settings.json
```

This file contains:
- LibraryFolder path
- IsLibraryFolderLocked flag
- ThumbnailCachePath
- ThumbnailZoomLevel
- VerboseDebugLogging flag

## Default Values

When running for the first time:
- **Library Folder**: (empty - not set)
- **Lock Library Folder**: Unchecked
- **Thumbnail Cache**: `%LocalAppData%\DocumentManager\Thumbnails`
- **Thumbnail Zoom**: 100%
- **Verbose Logging**: Disabled

## Advanced Usage

### Custom Cache Location

For advanced users:
- Set cache to RAM disk for faster performance
- Use separate drive to reduce I/O contention
- Share cache across multiple users (not recommended)

### Network Library

To use network storage:
1. Map network drive to a letter (Z:, Y:, etc.)
2. Set library folder to mapped drive path
3. Consider performance implications
4. Ensure reliable network connection

### Portable Installation

For portable use:
- Set library folder to relative path (if supported)
- Keep thumbnail cache in application directory
- Be aware of absolute paths in database

## Related Features

- **Import/Scan Documents**: Uses library folder as default scan location
- **Thumbnail Display**: Uses cache folder for preview images
- **Debug Logging**: Controlled by preferences setting

## Tips

1. **Document Organization**: Use subdirectories within your library folder
2. **Cache Size**: Monitor cache folder size if disk space is limited
3. **Backup Settings**: Back up `settings.json` file with your documents
4. **Testing**: Use verbose logging when testing new features
5. **Performance**: Local SSD storage provides best performance

## User Interface

The Preferences dialog features:
- **Clean Layout**: Organized into logical sections
- **Descriptive Labels**: Clear explanation of each setting
- **Visual Separation**: Dividers between sections
- **Tooltips**: Hover descriptions (if implemented)
- **Validation**: Automatic checking of folder paths

## Keyboard Shortcuts

- **Enter**: Save changes
- **Escape**: Cancel/Close dialog
- **Tab**: Navigate between fields
- **Alt+B**: Browse (when focused)

## Future Enhancements

Potential additions:
- Auto-detect best cache location
- Cache size limit setting
- Automatic cache cleanup schedule
- Import history tracking
- Backup/restore settings
- Theme preferences
- Default file type associations
- Auto-categorization rules

---

**Feature Status**: ✅ Complete and Ready for Use
