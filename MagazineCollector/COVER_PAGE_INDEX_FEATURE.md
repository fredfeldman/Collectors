# Cover Page Index Feature

## Overview
Added a "Cover Page Index" field to magazine metadata that allows users to specify which page number should be used as the cover image. This is useful for PDFs where the cover is not on page 1.

## Changes Made

### 1. Magazine Model (`Magazine.cs`)
- Added `CoverPageIndex` property (int, default value = 1)
- Stores which page number (1-based) should be used as the cover

### 2. Database Schema (`Form1.cs`)
- Added `CoverPageIndex` column to the Magazines table
- Column type: INTEGER NOT NULL DEFAULT 1
- Automatically migrated for existing databases

### 3. Magazine Form UI (`MagazineForm.Designer.cs`)
- Added "Cover Page #:" field with NumericUpDown control
- Located between "PDF File" and "Keywords" fields
- Minimum value: 1, Maximum: 9999
- Default value: 1 (first page)
- Form height increased from 560 to 595 pixels to accommodate new field

### 4. Magazine Form Logic (`MagazineForm.cs`)
- `LoadMagazineData()`: Loads the CoverPageIndex value into the UI
- `btnSave_Click()`: Saves the CoverPageIndex value from the UI to the model

### 5. PDF Thumbnail Extractor (`PdfThumbnailExtractor.cs`)
- Updated `ExtractCoverImage()` method signature:
  - Added `coverPageIndex` parameter (default = 1)
  - Validates the cover page index against the PDF's page count
  - Falls back to page 1 if the specified page is out of range
  - Converts 1-based user index to 0-based PDF page index
- Improved logging to show which page was used for extraction

### 6. Cover Extraction Calls (`Form1.cs`)
- Updated import function to pass `magazine.CoverPageIndex` when extracting covers
- Updated bulk "Extract Covers" tool to pass `magazine.CoverPageIndex` for each magazine

## Usage

### For New Magazines:
1. Add or edit a magazine
2. Set the "Cover Page #:" field to the page number you want to use as the cover (default is 1)
3. Save the magazine
4. Extract the cover image (it will use the specified page)

### For Existing Magazines:
1. Edit an existing magazine
2. Change the "Cover Page #:" field to a different page number
3. Save the changes
4. Re-extract the cover image using Tools > Extract Covers or manually

### Example Use Cases:
- Magazine has a title/contents page as page 1, actual cover is on page 2
- PDF has multiple issues combined, each starting on a different page
- Custom PDFs with non-standard page ordering

## Technical Details

### Page Index Conversion:
- **User Input**: 1-based (page 1, 2, 3, etc.)
- **PDF Processing**: 0-based (page 0, 1, 2, etc.)
- Conversion happens in `PdfThumbnailExtractor.ExtractCoverImage()`

### Validation:
```csharp
int pageIndex = coverPageIndex - 1;
if (pageIndex < 0 || pageIndex >= pageCount)
{
    DebugLogger.Log($"Invalid cover page index {coverPageIndex} for PDF with {pageCount} pages. Using page 1.");
    pageIndex = 0;
}
```

### Default Behavior:
- If CoverPageIndex is 0 or not set, defaults to 1
- If specified page doesn't exist, falls back to page 1 with a warning in the debug log

## Database Migration
The new column is automatically added when the application starts:
- Existing magazines will have `CoverPageIndex = 1` (default)
- No manual database updates required
- Backward compatible with existing data

## Benefits
1. **Flexibility**: Handle PDFs with non-standard cover page locations
2. **Accuracy**: Get the correct cover image for multi-issue PDFs
3. **User Control**: Users can specify exactly which page to use
4. **Safe**: Validates page numbers and falls back to page 1 if invalid
5. **Automatic**: Works with both manual cover extraction and bulk operations
