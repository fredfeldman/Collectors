# 📁 Smart Import - DocumentManager

## What It Does
Smart Import helps you **organize files into your document library** by:
- 🚚 Moving or copying files from any location
- 📂 Preserving your folder structure
- ⚠️ Handling duplicate files automatically
- 👀 Showing you a preview before making changes
- 🖼️ Optionally creating thumbnails

## Quick Example

**Before Smart Import:**
```
Downloads/
  ├── Work/
  │   ├── report.pdf
  │   └── data.xlsx
  └── Personal/
      └── photo.jpg

My Documents/  [Your Library]
  └── (empty)
```

**After Smart Import:**
```
Downloads/
  ├── Work/
  │   ├── report.pdf          [Original kept if Copy mode]
  │   └── data.xlsx           [Deleted if Move mode]
  └── Personal/
      └── photo.jpg

My Documents/  [Your Library]
  ├── Work/
  │   ├── report.pdf          ← Imported!
  │   └── data.xlsx           ← Imported!
  └── Personal/
      └── photo.jpg           ← Imported!
```

## How to Use It

### 1️⃣ Open Smart Import
Click: **File → Smart Import...**

### 2️⃣ Choose Source Folder
Click **Browse**, select folder with files you want to import.

### 3️⃣ Pick Your Options

| Option | What It Does | Recommended |
|--------|--------------|-------------|
| ✓ Preserve folder structure | Keeps your folder organization | ✓ Yes |
| ✓ Auto-rename conflicts | Adds (1), (2) to duplicate names | ✓ Yes |
| ☐ Overwrite existing files | Replaces files that already exist | ✗ No |
| ☐ Delete source files (MOVE) | **Deletes originals** after import | ⚠️ Caution |
| ✓ Extract thumbnails | Creates preview images | ✓ Yes |

### 4️⃣ Preview
Click **Preview Import** to see:
- How many files will be imported
- Where each file will go
- Any warnings or conflicts
- Files that will be renamed

### 5️⃣ Import
Click **Import** button to start!

## Supported Files
✓ **PDF** (.pdf)  
✓ **Microsoft Office** (.doc, .docx, .xls, .xlsx, .ppt, .pptx)  
✓ **Text** (.txt, .rtf, .log, .md, .csv)  
✓ **Images** (.jpg, .png, .gif, .bmp, .tiff, .webp)  

## Two Modes

### 🟢 Copy Mode (Default & Safe)
- Files are **copied** to library
- **Originals stay** in source folder
- Safe to use anytime

### 🔴 Move Mode (Advanced)
- Files are **moved** to library
- **Originals deleted** from source
- Shows **warning** before enabling
- Good for cleaning up downloads folder

## Handling Duplicates

### If file already exists in library:

**With Auto-Rename ON** (Default):
```
report.pdf          ← Already exists
report (1).pdf      ← New file saved as this
```

**With Overwrite ON**:
```
report.pdf          ← Gets replaced by new file
```

**With Both OFF**:
```
report.pdf          ← Kept as is
                    ← New file skipped
```

## Safety Features

### ✅ You're Protected
- Always preview before changes
- Confirmation for move mode
- Per-file error handling
- Can't import to same folder
- Can't import library to itself

### ⚠️ Be Careful With
- "Delete source files" option
- "Overwrite" without backup
- Very large imports (test small batch first)

## After Import

### Important!
Imported files are in your library folder but **not yet in the database**.

### Next Steps:
1. Close Smart Import
2. Click **Scan Documents** button in main window
3. Or use **Add Document** to add files manually
4. Now files appear in DocumentManager!

## Common Questions

**Q: Can I cancel during import?**  
A: No, once started it must complete. Files already imported can't be auto-reversed.

**Q: What if I lose power during import?**  
A: Partially imported files remain. You can safely re-run import (duplicates will be handled).

**Q: Can I import from network drives?**  
A: Yes, but may be slower depending on network speed.

**Q: How do I organize files into categories?**  
A: Two options:
1. Organize source folders before importing
2. Import, then use DocumentManager's category feature

**Q: What if a file fails to import?**  
A: Import continues with other files. Failed files are listed in summary.

## Tips & Tricks

### 💡 Pro Tips
1. **Test First**: Import 5-10 files as a test
2. **Structure Matters**: Organize source folders before importing
3. **Use Copy First**: Can always delete originals manually later
4. **Batch by Type**: Import similar documents together
5. **Check Preview**: Always review before clicking Import

### 🎯 Best For
- Organizing downloads folder
- Migrating from old storage
- Consolidating scattered files
- Setting up new library
- Regular file maintenance

### 🚫 Not For
- Individual file adds (use Add Document)
- Quick database scans (use Scan Documents)
- Renaming files (do before import)
- Sorting by content (do after import)

## Troubleshooting

| Problem | Solution |
|---------|----------|
| "No files found" | Check supported file types |
| "Access denied" | Close files, check permissions |
| Import very slow | Disable thumbnail extraction |
| Files not showing | Run Scan Documents after import |
| Library folder not set | Go to Preferences and set it |

## Keyboard Shortcuts
- `Alt+S` - Browse source folder
- `Alt+P` - Preview import
- `Alt+I` - Start import
- `Esc` - Close dialog

## Need More Help?

📖 **Detailed Docs**: See `SMART_IMPORT_FEATURE.md`  
⚡ **Quick Guide**: See `SMART_IMPORT_QUICKSTART.md`  
📊 **Technical**: See `SMART_IMPORT_SUMMARY.md`

## Example Workflows

### Workflow 1: Clean Up Downloads
1. Open Smart Import
2. Source: `C:\Users\YourName\Downloads`
3. Enable: "Delete source files after import"
4. Confirm warning
5. Preview and Import
6. Downloads folder now clean!

### Workflow 2: Organize Project Files
1. Create folders in source: `Project1`, `Project2`, etc.
2. Open Smart Import
3. Enable: "Preserve folder structure"
4. Preview shows: `Library\Project1\...`, `Library\Project2\...`
5. Import
6. Projects organized in library!

### Workflow 3: Import Without Structure
1. Have files scattered in many subfolders
2. Open Smart Import
3. Disable: "Preserve folder structure"
4. Preview shows all files going to library root
5. Import
6. All files in one place!

---

**Ready to get organized?** Open DocumentManager and try **File → Smart Import** now! 🚀
