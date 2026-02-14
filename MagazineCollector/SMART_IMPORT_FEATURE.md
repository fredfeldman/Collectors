# Smart Import Feature

## Overview

The Smart Import feature allows you to safely move or copy magazine files from an external location to your library while preserving folder structure and preventing file conflicts.

## Features

### Key Capabilities
- **Folder Structure Preservation**: Maintains the original folder organization from source to destination
- **Conflict Resolution**: Automatically renames files that would conflict with existing files
- **Safe Operation**: Preview changes before executing the import
- **Flexible Options**: Choose to copy or move files
- **Batch Processing**: Import multiple files in a single operation
- **Cover Extraction**: Optionally extract cover images during import

### Protection Features
1. **No Overwrite by Default**: Files are never overwritten unless explicitly allowed
2. **Auto-Rename Conflicts**: Files with duplicate names are automatically renamed with a number suffix
3. **Validation**: Pre-import validation ensures source and destination are valid
4. **Preview Mode**: See exactly what will happen before committing
5. **Error Handling**: Graceful error handling with detailed error messages
6. **Empty Folder Cleanup**: Optionally removes empty source folders after moving files

## How to Use

### Accessing Smart Import
1. Open Magazine Collector
2. Go to **File → Smart Import...**
3. If no library folder is configured, you'll be prompted to set one up first

### Import Process

#### Step 1: Select Source Folder
- Click the **Browse...** button next to "Source Folder"
- Navigate to the folder containing your magazine files
- Select the folder and click OK

#### Step 2: Configure Options

**Preserve Folder Structure** (Recommended: ON)
- Maintains the original subfolder organization
- Example: `Source/Comics/Marvel/` → `Library/Comics/Marvel/`
- When OFF: All files go directly into the library root folder

**Auto-Rename Conflicts** (Recommended: ON)
- Prevents accidental file overwrites
- Adds a number suffix to duplicate filenames
- Example: `Magazine.pdf` → `Magazine (1).pdf`
- When OFF and "Overwrite" is OFF: Duplicate files are skipped

**Overwrite Existing Files** (Recommended: OFF)
- When ON: Replaces existing files with the same name
- Disabled when "Auto-Rename" is enabled
- ⚠️ Use with caution - cannot be undone!

**Delete Source Files After Import** (Default: OFF)
- When ON: MOVES files instead of copying them
- Original files are deleted from the source
- ⚠️ WARNING: This is permanent! Use with caution
- Cleans up empty source folders automatically

**Extract Cover Images After Importing** (Recommended: ON)
- Automatically extracts cover thumbnails from PDFs
- Makes browsing your collection easier
- Takes additional time but improves the viewing experience

#### Step 3: Preview Import
- Click **Preview Import** button
- Review the summary:
  - Files found
  - Files to import
  - Files to skip
  - Files to rename
  - Warnings and potential issues
- Check the file mapping to see where files will be placed

#### Step 4: Execute Import
- If preview looks good, click **Import** button
- Confirm the operation
- Monitor progress bar
- Wait for completion message

#### Step 5: Scan Library
- After import completes, you'll be prompted to scan the library
- Click "Yes" to add the newly imported files to your database
- The import wizard will process all new PDFs

## Use Cases

### Scenario 1: Organizing Existing Files
**Situation**: You have magazines scattered across multiple folders and want to consolidate them.

**Steps**:
1. Set up a library folder (e.g., `D:\My Magazines`)
2. Use Smart Import with "Preserve folder structure" ON
3. Select your scattered files folder as source
4. Choose "Copy" (don't delete source yet)
5. Preview and import
6. Verify everything is correct
7. Manually delete source files if desired

### Scenario 2: Moving from External Drive
**Situation**: You want to move magazines from an external drive to your PC.

**Steps**:
1. Connect external drive
2. Use Smart Import
3. Enable "Delete source files" to free up space on external drive
4. Enable "Preserve folder structure"
5. Preview carefully!
6. Import and wait for completion

### Scenario 3: Merging Collections
**Situation**: Combining magazines from a friend's collection with yours.

**Steps**:
1. Use Smart Import with "Auto-rename conflicts" ON
2. Set source to friend's folder
3. Choose "Copy" to keep friend's files intact
4. Preview to see which files will be renamed
5. Import
6. Review imported files in the app

### Scenario 4: Flat Import
**Situation**: You want all magazines in one folder, ignoring subfolders.

**Steps**:
1. Use Smart Import
2. Disable "Preserve folder structure"
3. All files will go into library root
4. Auto-rename handles conflicts
5. Import

## File Handling

### Supported File Types
By default, Smart Import looks for:
- `.pdf` - PDF magazine files
- `.cbz` - Comic Book Zip archives
- `.cbr` - Comic Book RAR archives

### File Name Conflict Resolution
When auto-rename is enabled:
- Original: `Magazine.pdf`
- First conflict: `Magazine (1).pdf`
- Second conflict: `Magazine (2).pdf`
- And so on...

### Folder Structure Examples

**With "Preserve folder structure" ON:**
```
Source:
  Comics/
    Marvel/
      Spider-Man.pdf
      X-Men.pdf
    DC/
      Batman.pdf

Destination (Library):
  Comics/
    Marvel/
      Spider-Man.pdf
      X-Men.pdf
    DC/
      Batman.pdf
```

**With "Preserve folder structure" OFF:**
```
Source:
  Comics/
    Marvel/
      Spider-Man.pdf
      X-Men.pdf
    DC/
      Batman.pdf

Destination (Library):
  Spider-Man.pdf
  X-Men.pdf
  Batman.pdf
```

## Safety Features

### What Smart Import Does NOT Do
❌ Never overwrites files without explicit permission  
❌ Never deletes source files unless "Delete source files" is checked  
❌ Never modifies original files  
❌ Never loses data (all operations are logged)

### What Smart Import DOES
✅ Always validates paths before import  
✅ Always shows preview before making changes  
✅ Always reports errors clearly  
✅ Always creates destination folders as needed  
✅ Always logs operations for troubleshooting

### Error Handling
- **Invalid Source**: Error message, no action taken
- **Same Source/Destination**: Error message, operation blocked
- **Destination inside Source**: Error message, operation blocked
- **File Access Error**: Specific file skipped, import continues
- **Permission Denied**: Specific file skipped, error logged
- **Disk Full**: Import stops, error reported

## Tips and Best Practices

### Before Importing
1. **Backup Important Files**: Always have a backup of irreplaceable files
2. **Test with Small Batch**: Try importing a few files first
3. **Check Disk Space**: Ensure sufficient space in destination
4. **Review Library Folder**: Make sure library path is correct

### During Import
1. **Don't Interrupt**: Let the import complete fully
2. **Monitor Progress**: Watch for error messages
3. **Review Warnings**: Pay attention to rename notifications

### After Import
1. **Verify Files**: Check that files are in correct locations
2. **Scan Library**: Add new files to your database
3. **Extract Covers**: Generate thumbnails for viewing
4. **Check Statistics**: Review import summary for issues

### Recommended Settings for Safety
- ✅ Preserve folder structure: **ON**
- ✅ Auto-rename conflicts: **ON**
- ✅ Overwrite existing files: **OFF**
- ❌ Delete source files: **OFF** (until you verify everything worked)
- ✅ Extract covers: **ON**

### Recommended Settings for Speed
If you're confident and want faster imports:
- Enable "Delete source files" to skip the copy step (MOVE instead)
- Disable "Extract covers" and do it later in batch via Tools menu

## Troubleshooting

### "No PDF files found in the selected folder"
- Check that the folder contains .pdf, .cbz, or .cbr files
- Check that files aren't in nested subfolders you didn't expect
- Verify folder path is correct

### "Source and destination folders cannot be the same"
- Library folder cannot be the same as source folder
- Choose a different source or configure a different library path

### "Failed to import [filename]"
- Check file permissions
- Verify file isn't open in another program
- Check disk space
- Check if file is corrupted

### Files Not Showing in Collection
- After Smart Import, you must run "Scan Library" or use "Import PDFs"
- Smart Import moves files, but doesn't automatically add them to the database
- This is by design - you control what gets added

### Performance Issues
- Large imports (1000+ files) may take time
- Cover extraction is the slowest part
- Consider disabling cover extraction for large imports and run it later via Tools → Extract Missing Covers

## Technical Details

### File Operations
- **Copy**: Uses `File.Copy()` - original file remains
- **Move**: Uses `File.Move()` - original file is deleted
- All operations respect Windows file system permissions
- Folder structure is created using `Directory.CreateDirectory()`

### Conflict Detection
- Files are compared by full path (case-insensitive on Windows)
- Conflicts trigger auto-rename or skip based on settings
- Rename adds ` (n)` suffix before file extension

### Error Recovery
- Each file is processed independently
- Failure on one file doesn't stop the entire import
- All errors are logged for review
- Partial imports are valid - successfully imported files remain

### Cleanup
- Empty folders are removed from source when "Delete source files" is enabled
- Only truly empty folders (no files or subfolders) are removed
- Cleanup failures don't affect import success

## Future Enhancements

Potential features for future versions:
- Support for more file types
- Duplicate detection by content (not just name)
- Automatic metadata extraction during import
- Import profiles (save/load settings)
- Undo/rollback capability
- Network path support
- Integration with online databases for metadata

## Support

If you encounter issues:
1. Enable verbose logging in Preferences
2. Reproduce the issue
3. Check the debug logs
4. Report issues with log files attached

---

**Version**: 1.0  
**Last Updated**: 2024
