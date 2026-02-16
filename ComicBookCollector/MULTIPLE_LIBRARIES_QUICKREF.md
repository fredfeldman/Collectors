# Multiple Libraries Quick Reference

## Quick Start

### First Launch
1. Application starts with **Library Selection** dialog
2. Default library "My Comic Collection" is auto-created
3. Click **Open** to use the default library
4. Or click **New...** to create additional libraries

### Creating a New Library
**File → Switch Library... → New...**
- Enter library name (e.g., "Marvel", "DC", "Manga")
- Library is automatically created with:
  - Unique database
  - Separate thumbnail cache
  - Independent settings

### Switching Libraries
**File → Switch Library...**
- Select desired library from list
- Click **Open**
- Application switches to selected library

### Managing Libraries
**From Library Selection Dialog:**

| Action | Button | Description |
|--------|--------|-------------|
| Open | **Open** | Opens the selected library |
| Create | **New...** | Creates a new library |
| Rename | **Rename...** | Changes library name |
| Delete | **Delete...** | Removes library (with option to keep/delete files) |
| Cancel | **Cancel** | Exits without opening a library |

## Library Information Display

Each library shows:
- **Name**: Custom library name
- **Last Accessed**: Date/time of last use
- **Database Size**: Size of the SQLite database
- **Comic Count**: Number of comics in the library
- **Cache Size**: Thumbnail cache disk usage

## Use Cases

### Organize by Genre
```
- Marvel Comics (1,250 issues)
- DC Comics (980 issues)
- Independent (340 issues)
- Manga (2,100 volumes)
```

### Organize by Owner
```
- My Collection (personal)
- Kids Collection (age-appropriate)
- Work Archives (research)
```

### Organize by Location
```
- Home Collection
- Office Collection
- Storage Collection
```

### Organize by Status
```
- Active Collection (reading)
- Archive (complete series)
- Trading Stock (for sale/trade)
```

## Storage Locations

### Configuration
```
%LocalAppData%\ComicBookCollector\
├── libraries.json       # Master library list
└── last-library.txt     # Last opened library ID
```

### Library Data (per library)
```
%LocalAppData%\ComicBookCollector\Libraries\{library-id}\
├── comicbooks.db        # SQLite database
├── settings.json        # Library settings
└── Thumbnails\          # Thumbnail cache
    └── *.jpg            # Cached thumbnails
```

## Best Practices

### Naming Libraries
✅ **Good Names**:
- "Marvel Collection"
- "DC Universe"
- "Manga Library"
- "Kids Comics"
- "Trading Stock"

❌ **Avoid**:
- "Comics 1", "Comics 2" (not descriptive)
- Very long names (hard to read in list)
- Special characters (may cause issues)

### When to Create Multiple Libraries

**Create separate libraries when:**
- Collections are logically distinct (different genres, publishers)
- Different people use the application
- You want to keep backups separate
- Performance becomes an issue (very large collections)

**Use a single library when:**
- Comics are part of the same collection
- You want unified search across all comics
- Collection size is manageable

### Database Performance

**Library Size Recommendations**:
- Small: < 1,000 comics - Excellent performance
- Medium: 1,000-5,000 comics - Good performance
- Large: 5,000-10,000 comics - Consider splitting
- Very Large: > 10,000 comics - Strongly recommend multiple libraries

### Backup Strategy

**Backup individual libraries**:
```
Copy the library folder:
%LocalAppData%\ComicBookCollector\Libraries\{library-id}\

Or just backup libraries.json:
%LocalAppData%\ComicBookCollector\libraries.json
```

**Restore a library**:
1. Copy library folder back to Libraries directory
2. Edit libraries.json to add library entry
3. Restart application

## Keyboard Shortcuts

| Action | Shortcut | Location |
|--------|----------|----------|
| Switch Library | Alt+F, S | File → Switch Library |
| New Library | N | Library Selection Dialog |
| Open Library | O or Enter | Library Selection Dialog |
| Rename Library | R | Library Selection Dialog |

## Common Tasks

### Merge Two Libraries
1. Open the first library
2. Export comics to CBR/CBZ files (if not already)
3. Open the second library
4. Use **Import CBR/CBZ** to import from the first library's folder
5. Optionally delete the first library

### Copy Comics Between Libraries
1. Open source library
2. Use **Organize Files** to copy files to a specific folder
3. Switch to destination library
4. Use **Import CBR/CBZ** to import from that folder

### Find Which Library Contains a Comic
1. Open Library Selection Dialog
2. Check library statistics (comic count)
3. Open each library and search
4. *(Future feature: Cross-library search)*

## Troubleshooting

### "Cannot delete the last library"
- You must have at least one library
- Create a new library before deleting the last one

### "Library not found" error
- The libraries.json file may be corrupted
- Delete libraries.json to reset (creates default library)
- Restore from backup if available

### Library not showing in list
- Check libraries.json for correct path
- Verify the library folder exists
- Restart the application

### Database is locked
- Close all instances of the application
- Only one instance can open a library at a time
- Check Task Manager for background processes

## Menu Location

**Access library features from:**
- **File → Switch Library...** (from main form)
- **Library Selection Dialog** (at startup)

## Form Title

The main form displays the current library name:
```
Comic Book Collector - [Library Name]
```

## Status Information

When switching libraries:
1. Current form closes (with resource cleanup)
2. New form opens with selected library
3. Database and cache are loaded
4. Ready to use immediately

## Performance Tips

### Separate Large Collections
- Split by publisher (Marvel, DC, etc.)
- Split by format (single issues vs. trade paperbacks)
- Split by era (Golden Age, Modern, etc.)

### Regular Maintenance
- Use **Maintenance → Optimize Database** on each library
- Occasionally clear thumbnail cache if disk space is low
- Delete unused libraries to free disk space

## Notes

- Each library is completely independent
- Settings are per-library (zoom, cache location, etc.)
- Switching libraries closes and reopens the form
- Last used library is remembered for next startup
- Default folder can be different for each library

## Quick Command Reference

```
Create Library:     File → Switch Library → New
Switch Library:     File → Switch Library → Open
Rename Library:     File → Switch Library → Rename
Delete Library:     File → Switch Library → Delete
View Statistics:    Select library in list
```

## Support

For more details, see:
- `MULTIPLE_LIBRARIES_FEATURE.md` - Complete documentation
- `LibraryConfig.cs` - Library configuration model
- `LibraryManager.cs` - Library management implementation
- `LibrarySelectionForm.cs` - UI implementation
