# Smart Import - Quick Start Guide

## What is Smart Import?

Smart Import is a powerful feature that helps you organize your magazine collection by safely moving or copying files from any location into your library while:
- Preserving your folder organization
- Avoiding file conflicts
- Protecting existing files
- Providing a preview before making changes

## Quick Setup (First Time)

### 1. Configure Library Folder
Before using Smart Import, you need a library folder set up:
1. Go to **File → Preferences**
2. Click **Browse** next to "Library Folder"
3. Select or create a folder for your magazine collection
4. Click **Save**

### 2. Access Smart Import
- Go to **File → Smart Import...**

## Basic Usage

### Simple Copy Import (Recommended for Beginners)

This is the safest way to get started:

1. **Open Smart Import**
   - Menu: File → Smart Import...

2. **Select Source Folder**
   - Click **Browse...** next to "Source Folder"
   - Navigate to the folder containing your PDF files
   - Click OK

3. **Use Default Settings** (Already configured safely)
   - ✅ Preserve folder structure
   - ✅ Auto-rename conflicts  
   - ❌ Overwrite existing files
   - ❌ Delete source files (COPY mode)
   - ✅ Extract cover images

4. **Preview**
   - Click **Preview Import**
   - Review the summary and file list
   - Make sure the numbers look correct

5. **Import**
   - Click **Import** button
   - Confirm the operation
   - Wait for completion

6. **Scan Library**
   - Click "Yes" when prompted to scan library
   - This adds the files to your collection database

**Done!** Your files are now safely copied to your library.

## Common Scenarios

### Scenario 1: "I want to copy files without deleting originals"
**Use these settings:**
- ✅ Preserve folder structure
- ✅ Auto-rename conflicts
- ❌ Delete source files

**Result**: Files are copied. Originals remain untouched.

---

### Scenario 2: "I want to move files and free up space"
**Use these settings:**
- ✅ Preserve folder structure
- ✅ Auto-rename conflicts
- ✅ Delete source files ⚠️

**Result**: Files are moved. Originals are deleted. Source folders cleaned up.

⚠️ **Warning**: This permanently deletes the original files! Use with caution.

---

### Scenario 3: "I don't care about folder structure"
**Use these settings:**
- ❌ Preserve folder structure
- ✅ Auto-rename conflicts
- ❌ Delete source files

**Result**: All files copied directly to library root folder, ignoring subfolders.

---

### Scenario 4: "I want to overwrite old versions"
**Use these settings:**
- ✅ Preserve folder structure
- ❌ Auto-rename conflicts
- ✅ Overwrite existing files ⚠️

**Result**: Existing files with same names are replaced.

⚠️ **Warning**: This can't be undone! Backup important files first.

## Tips for Success

### ✅ DO
- Preview before importing
- Start with a small test batch
- Keep "Auto-rename" enabled for safety
- Verify results before deleting source files
- Use "Copy" mode until you're confident

### ❌ DON'T
- Enable "Delete source files" without testing first
- Skip the preview step
- Import from and to the same folder
- Interrupt an import in progress

## Troubleshooting

**Q: Nothing happens when I click Import**  
A: Click "Preview Import" first. The Import button only enables after a successful preview.

**Q: Files aren't showing in my collection**  
A: Smart Import moves files but doesn't add them to the database. Click "Yes" when prompted to scan the library after import.

**Q: I get "Source and destination cannot be the same"**  
A: You selected your library folder as the source. Choose a different folder that contains the files you want to import.

**Q: Some files were renamed with (1), (2), etc.**  
A: This means files with those names already existed. Auto-rename prevented overwriting them.

**Q: I want to undo an import**  
A: If you used COPY mode, just delete the copied files from the library. If you used MOVE mode (delete source), the files can't be recovered unless you have a backup.

## Safety Checklist

Before importing important files:
- [ ] I have a backup of irreplaceable files
- [ ] I've tested with a few files first
- [ ] I've reviewed the preview
- [ ] I understand whether I'm copying or moving
- [ ] My library folder path is correct
- [ ] I have enough disk space

## Next Steps

After successfully importing:
1. **Browse Your Collection**: Return to main window to see imported magazines
2. **Extract Covers**: Go to Tools → Extract Missing Covers to generate thumbnails
3. **Edit Metadata**: Right-click magazines to edit title, publisher, year, etc.
4. **Organize**: Use bulk edit to apply categories or keywords

## Need Help?

- Read the full documentation: `SMART_IMPORT_FEATURE.md`
- Enable verbose logging in Preferences for detailed logs
- Check that your library folder has proper permissions

---

**Remember**: When in doubt, use COPY mode (Delete source files = OFF)!
