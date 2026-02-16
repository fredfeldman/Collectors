# Find Missing Issues - Quick Reference

## Quick Start
1. Switch to **"View: Series"** mode
2. Right-click any series
3. Select **"Find Missing Issues"**
4. View color-coded results (Green = owned, Red = missing)

## Key Features

### Instant Actions
- **Double-click missing issue** → Opens ComicVine page
- **Show Missing Only** → Filter to gaps only
- **Export to CSV** → Create shopping list

### Statistics
```
Total: 50 | Owned: 35 (70%) | Missing: 15 (30%)
```

### Color Coding
- 🟢 **Green rows** = Issues you own
- 🔴 **Red rows** = Missing from collection

## First Use
When using for the first time on a series:
1. Feature searches ComicVine automatically
2. Shows you the volume it found
3. Ask you to confirm it's correct
4. Saves Volume ID for instant future use

## API Method
```csharp
// Get all issues in a volume (handles pagination automatically)
var allIssues = await comicVineService.GetAllIssuesInVolumeAsync(volumeId);
```

## Files Changed
- ✅ `ComicVineService.cs` - Added GetAllIssuesInVolumeAsync()
- ✅ `MissingIssuesForm.cs` - New comparison form
- ✅ `MissingIssuesForm.Designer.cs` - Form UI
- ✅ `Form1.cs` - Context menu + FindMissingIssuesAsync()

## Performance
- Volume linking: ~1 API call (cached after first use)
- Get all issues: ~1-3 API calls (pagination)
- Non-blocking async operations
- Results display instantly

## Export Format (CSV)
```csv
Issue #,Title,Cover Date,Status
"1","Origin Story","2023-01-01","OWNED"
"2","First Battle","2023-02-01","MISSING"
"3","Cliffhanger","2023-03-01","OWNED"
```

## Troubleshooting

### API Key Required
→ Go to **Tools > Preferences** and set ComicVine API key

### Volume Not Found
→ Search for individual issues first to establish link

### Numbers Don't Match
→ Update issue numbers in your database to match ComicVine format

## Integration
- Located in series context menu (Series View only)
- Requires ComicVine API key configured
- Uses existing Volume ID from database
- Saves Volume ID automatically when linking

## Benefits
✅ See completion percentage for each series  
✅ Identify gaps in your collection instantly  
✅ Export shopping lists for missing issues  
✅ Open ComicVine pages directly from results  
✅ Track which series are complete vs incomplete  
✅ Handle large volumes (100+ issues) automatically  
