# Find Missing Issues Feature

## Overview
The "Find Missing Issues" feature helps you identify gaps in your comic collection by comparing your owned issues against the complete series data from ComicVine. This allows you to quickly see which issues you're missing from each series.

## Features

### 1. **ComicVine Volume Integration**
- Queries ComicVine API for ALL issues in a volume/series
- Handles pagination automatically (volumes with 100+ issues)
- Caches Volume ID in database for future use

### 2. **Smart Comparison**
- Compares your owned issues with ComicVine's complete issue list
- Handles special issue numbers (decimals like "1.5", annuals, etc.)
- Shows both owned and missing issues with color coding

### 3. **Visual Analysis**
- DataGridView with color-coded rows:
  - **Green**: Issues you own
  - **Red**: Missing issues
- Shows comprehensive statistics (total, owned count, missing count, percentages)
- Sortable columns for easy browsing

### 4. **Filtering & Export**
- "Show Missing Only" button to focus on gaps
- Export to CSV for tracking or shopping lists
- Double-click issue to open ComicVine page in browser

## How to Use

### From Series View
1. Go to "View: Series" mode (button on toolbar)
2. Right-click on any series panel
3. Select **"Find Missing Issues"** from context menu

### First Time Setup
If a series doesn't have ComicVine volume information:
1. Feature will search ComicVine automatically
2. Confirms volume match with you (shows name, publisher, year)
3. Saves Volume ID to all comics in series for future use
4. Proceeds with missing issues analysis

### Understanding the Results

#### Summary Bar
```
Total Issues: 50 | Owned: 35 (70.0%) | Missing: 15 (30.0%)
```

#### Grid Columns
- **Issue #**: Issue number from ComicVine
- **Title**: Issue title (if available)
- **Cover Date**: Publication date
- **Status**: OWNED or MISSING
- **ComicVine ID**: (hidden) Used for linking to website

#### Interactive Features
- **Double-click** any row to:
  - Owned issues: Shows confirmation you own it
  - Missing issues: Opens ComicVine page in browser (helps with purchasing)

### Export Missing Issues
1. Click **"Export to CSV"**
2. Choose save location
3. File contains all issues with status markers
4. Use for shopping lists or tracking

## Technical Details

### API Integration
**ComicVineService.GetAllIssuesInVolumeAsync(volumeId)**
```csharp
// Endpoint: /issues/
// Filter: volume:{volumeId}
// Pagination: Automatic (100 issues per request)
// Sort: issue_number:asc
// Returns: List<ComicVineIssue>
```

### Issue Number Matching
The feature uses smart matching to handle various issue formats:
- Standard numbers: "1", "2", "3"
- Decimals: "1.5", "2.1"
- Annuals: "Annual 1"
- Special editions: properly parsed and sorted

### Data Persistence
**VolumeId Storage**
- Saved to `ComicBook.VolumeId` field (nullable int)
- Applied to all issues in series when first linked
- Survives app restarts
- Used for instant future queries

### Database Schema
```sql
-- VolumeId column (added in database expansion)
ALTER TABLE ComicBooks ADD COLUMN VolumeId INTEGER NULL;
```

## UI Components

### MissingIssuesForm.cs
Main form for displaying comparison results:
- **DataGridView**: Shows all issues with status
- **Summary Labels**: Statistics and series info
- **Buttons**: Filter, Export, Close
- **Color Coding**: Green = owned, Red = missing

### MissingIssuesForm.Designer.cs
UI layout:
- Form size: 900×565px
- Top panel: Series title + summary (100px height)
- DataGrid: Fills center (auto-sized columns)
- Bottom panel: Action buttons (65px height)

## Performance

### Optimization Features
- **Pagination**: Handles large volumes (100+ issues) efficiently
- **Caching**: Volume ID stored in database, no repeat searches
- **Async/Await**: Non-blocking UI during API calls
- **Debug Logging**: All API calls logged for troubleshooting

### API Usage
- Initial search: 1 API call (if Volume not linked)
- Get all issues: 1+ API calls (1 per 100 issues)
- Example: 250-issue volume = 3 API calls total

## Error Handling

### API Key Not Configured
```
"ComicVine API key is not configured.

Please set your API key in Tools > Preferences to use this feature."
```

### Volume Not Found
- Automatic search attempt
- Manual confirmation of volume match
- Option to cancel if wrong volume

### Network Errors
- Caught and displayed to user
- Logged to debug log
- Status bar returns to "Ready"

## Use Cases

### 1. **Collection Completion**
Identify which issues you need to complete a series.

### 2. **Shopping Lists**
Export missing issues to CSV for reference while shopping.

### 3. **Collection Statistics**
See completion percentage for each series.

### 4. **Gap Analysis**
Quickly identify runs you're missing (e.g., issues #10-15).

### 5. **Discovery**
Find issues you didn't know existed (variants, special editions).

## Future Enhancements

### Potential Additions
- [ ] Bulk add missing issues to wishlist
- [ ] Filter by date range (show only recent issues)
- [ ] Estimated value of missing issues (price guide integration)
- [ ] "Find on eBay" button for missing issues
- [ ] Track which missing issues you're actively seeking
- [ ] Compare multiple series at once
- [ ] Generate missing issues report (PDF)

## Troubleshooting

### "No issues found on ComicVine"
- Check internet connection
- Verify API key is valid
- Try searching individual issues to confirm volume exists
- Some series may have unusual volume structure on ComicVine

### Issue numbers don't match
- ComicVine may use different numbering (e.g., "1" vs "001")
- Comparison uses trimmed, case-insensitive matching
- Special issues (annuals) may be numbered differently

### Owned issue shows as missing
- Check if issue number exactly matches ComicVine format
- Update issue number in your database to match ComicVine
- Some variants may be listed separately on ComicVine

## Integration Points

### Context Menu
**CreateSeriesPanel()** in Form1.cs:
```csharp
var findMissingItem = new ToolStripMenuItem("Find Missing Issues");
findMissingItem.Click += async (s, e) => await FindMissingIssuesAsync(seriesTitle);
contextMenu.Items.Add(findMissingItem);
```

### API Service
**GetAllIssuesInVolumeAsync()** in ComicVineService.cs:
- Queries `/issues/` endpoint with volume filter
- Handles pagination automatically
- Returns sorted list by issue number

### Form Integration
**FindMissingIssuesAsync()** in Form1.cs:
- Retrieves owned comics from database
- Checks/links Volume ID if needed
- Queries ComicVine for all issues
- Opens MissingIssuesForm with comparison results

## Code Example

### Finding Missing Issues Programmatically
```csharp
// Get owned comics for series
var ownedComics = _context.ComicBooks
    .Where(c => c.Title == "Amazing Spider-Man")
    .ToList();

// Get Volume ID (cached in database)
int volumeId = ownedComics.First(c => c.VolumeId.HasValue).VolumeId.Value;

// Query ComicVine for all issues
var comicVineService = new ComicVineService(apiKey);
var allIssues = await comicVineService.GetAllIssuesInVolumeAsync(volumeId);

// Show comparison
var form = new MissingIssuesForm("Amazing Spider-Man", ownedComics, allIssues);
form.ShowDialog();
```

## Related Documentation
- [ComicVine Database Expansion](COMICVINE_DATABASE_EXPANSION.md)
- [Metadata Form](MetadataForm.cs)
- [ComicVine Service](ComicVineService.cs)
- [App Settings](AppSettings.cs)
