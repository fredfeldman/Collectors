# Smart Import Feature - DocumentManager

## Overview
The Smart Import feature provides an intelligent way to move or copy files from any location into your configured library folder. It preserves folder structures, handles file conflicts automatically, and can optionally extract thumbnails for imported documents.

## Key Features

### 1. **Flexible File Operations**
- **Copy Mode** (default): Copies files to library, leaving originals intact
- **Move Mode**: Moves files to library and deletes originals (with confirmation)

### 2. **Structure Preservation**
- Maintains the folder structure from source to destination
- Option to flatten structure and place all files in root library folder

### 3. **Conflict Resolution**
- **Auto-Rename**: Automatically renames files if they already exist (adds (1), (2), etc.)
- **Overwrite**: Replaces existing files with new ones
- **Skip**: Leaves existing files unchanged and skips import

### 4. **Preview Before Import**
- See exactly which files will be imported
- Review destination paths
- Check for warnings and conflicts
- View statistics before committing

### 5. **Multi-File Type Support**
Supports all document types handled by DocumentManager:
- PDF documents (.pdf)
- Text files (.txt, .log, .md, .csv)
- Rich Text Format (.rtf)
- Microsoft Word (.doc, .docx)
- Microsoft Excel (.xls, .xlsx)
- Microsoft PowerPoint (.ppt, .pptx)
- Images (.jpg, .jpeg, .png, .gif, .bmp)

## How to Use

### Step 1: Access Smart Import
From the main window:
- Click **File → Smart Import...**
- If no library folder is configured, you'll be prompted to set one in Preferences

### Step 2: Select Source Folder
- Click **Browse...** next to "Source Folder"
- Navigate to the folder containing files you want to import
- Select the folder and click OK

### Step 3: Configure Options

#### Import Options:
- ☑ **Preserve folder structure** (recommended)
  - Maintains subfolder organization from source
  - Unchecked: Copies all files to library root
  
- ☑ **Auto-rename conflicts** (recommended)
  - Automatically renames if file already exists
  - Unchecked: Use "Overwrite" option instead
  
- ☐ **Overwrite existing files**
  - Replaces existing files (disabled when auto-rename is on)
  
- ☐ **Delete source files after import (MOVE)**
  - **WARNING**: Permanently deletes original files
  - Requires confirmation before enabling
  
- ☑ **Extract thumbnails after importing**
  - Creates preview thumbnails for supported file types
  - Recommended for better browsing experience

### Step 4: Preview the Import
- Click **Preview Import** button
- Review the preview list showing:
  - Total files found
  - Files to be imported
  - Files to be skipped (duplicates)
  - Files to be renamed (conflicts)
  - Sample file mappings (shows destination paths)

### Step 5: Execute Import
- Review all warnings and errors in preview
- Click **Import** button (enabled only after successful preview)
- Confirm the operation when prompted
- Wait for progress bar to complete
- View import summary

### Step 6: Verify Results
- Main window automatically refreshes
- All imported documents appear in the library
- Use filters or search to find newly imported files

## Example Scenarios

### Scenario 1: Organized Project Folder
You have a folder structure like:
```
Downloads/
  ├── ProjectA/
  │   ├── Specifications/
  │   │   └── spec.pdf
  │   └── Reports/
  │       └── final_report.docx
  └── ProjectB/
      └── presentation.pptx
```

**With "Preserve folder structure" ON:**
Library becomes:
```
MyLibrary/
  ├── ProjectA/
  │   ├── Specifications/
  │   │   └── spec.pdf
  │   └── Reports/
  │       └── final_report.docx
  └── ProjectB/
      └── presentation.pptx
```

**With "Preserve folder structure" OFF:**
Library becomes:
```
MyLibrary/
  ├── spec.pdf
  ├── final_report.docx
  └── presentation.pptx
```

### Scenario 2: Duplicate File Handling
You're importing a file `report.pdf` but it already exists in the library.

**With "Auto-rename" ON:**
- New file saved as: `report (1).pdf`
- Original remains: `report.pdf`

**With "Overwrite" ON:**
- Original file replaced with new version
- No backup created

**With both OFF:**
- File skipped, existing version kept
- Warning shown in preview

### Scenario 3: Moving Files
You want to clean up a temporary folder after importing.

**Steps:**
1. Check "Delete source files after import"
2. Confirm the warning dialog
3. Preview shows "Operation: MOVE files" in red
4. After import, original files are deleted
5. Empty folders automatically removed

## Best Practices

### 1. Always Preview First
- Review the file mapping before importing
- Check for unexpected conflicts or errors
- Verify destination paths are correct

### 2. Use Auto-Rename for Safety
- Prevents accidental data loss
- Keeps both old and new versions
- Easy to clean up duplicates later

### 3. Backup Before Moving
- Use Copy mode first to verify
- Delete originals manually after verification
- Or use Move mode with caution

### 4. Organize Source Folders
- Structure your source folders logically
- Use subfolders for categories
- Enable "Preserve folder structure" to maintain organization

### 5. Extract Thumbnails
- Enable for better browsing experience
- Especially useful for PDFs and images
- Slight performance impact during import

## Progress and Status

### During Import
- Progress bar shows current file being processed
- Status text displays: "Processing: filename.pdf (5/100)"
- Cannot cancel operation once started (files already processed won't be reverted)

### After Import
Summary shows:
- Files imported: Successfully copied/moved
- Files skipped: Already existed (when not overwriting)
- Files renamed: Conflicts resolved by renaming
- Errors: Failed operations with reasons

## Troubleshooting

### "Source folder does not exist"
- Verify the path is correct
- Check folder wasn't moved or deleted
- Network drives may be disconnected

### "Destination folder cannot be inside source folder"
- Change library location in Preferences
- Or select a different source folder
- Prevents infinite recursion

### "Failed to import [file]: Access denied"
- File may be open in another program
- Insufficient permissions
- File may be locked or read-only

### "No files found in selected folder"
- Folder may not contain supported file types
- Check subfolder for files
- Verify file extensions are supported

### Import is very slow
- Large number of files
- Thumbnail extraction enabled (disable if not needed)
- Network drive latency
- Antivirus scanning files

## Technical Details

### Supported Operations
- **File Copy**: Creates duplicate in library
- **File Move**: Relocates file to library
- **Directory Creation**: Auto-creates destination folders
- **Conflict Resolution**: Rename, overwrite, or skip
- **Cleanup**: Removes empty directories after move

### File Validation
- Checks source folder existence
- Validates destination accessibility
- Prevents circular imports
- Detects path conflicts

### Performance
- Batch processing for multiple files
- Progress reporting every file
- Memory-efficient streaming
- Automatic error recovery

## Safety Features

### Confirmations
- Warning before enabling Move mode
- Confirmation before executing import
- Clear indication of destructive operations

### Validation
- Preview before any file operations
- Path conflict detection
- Access permission checks
- Duplicate detection

### Error Handling
- Individual file errors don't stop import
- Detailed error messages
- Transaction-like behavior per file
- Automatic rollback on failure

## Integration with DocumentManager

### After Import
- Files are NOT automatically added to database
- Use **Scan Documents** button to add to database
- Or use **Add Document** to add individually
- Thumbnails extracted if option enabled

### Library Management
- Configure library folder in Preferences
- Smart Import uses configured library
- Can import to any folder in library
- Preserves existing library organization

## Tips and Tricks

### 1. Batch Import Multiple Folders
- Import one folder at a time
- Or merge folders before importing
- Use consistent folder structure

### 2. Test with Small Batch
- Import a few files first
- Verify structure and paths
- Then import larger batches

### 3. Use Descriptive Folder Names
- Helps with preserved structure
- Makes files easier to find
- Improves organization

### 4. Regular Library Maintenance
- Periodically clean up renamed files
- Consolidate duplicate content
- Reorganize as needed

### 5. Combine with Scan
- Smart Import moves files
- Then use Scan Documents to add to database
- Enables automatic metadata extraction

## Keyboard Shortcuts
(When Smart Import dialog is focused)
- **Alt+S**: Select source folder
- **Alt+P**: Preview import
- **Alt+I**: Execute import (when enabled)
- **Esc**: Cancel/Close dialog

## Related Features
- **Scan Documents**: Adds files to database
- **Preferences**: Configure library folder
- **File Management**: Organize imported files
- **Search**: Find imported documents

## Summary

Smart Import is a powerful tool for:
- ✓ Bulk file operations
- ✓ Library organization
- ✓ Safe file migration
- ✓ Conflict resolution
- ✓ Structure preservation
- ✓ Progress tracking

Use it to efficiently manage your document library and keep files organized!
