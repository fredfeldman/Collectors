# Comic Book Collector

A WPF application (Fluent theme) for managing your comic book collection with thumbnail display, CBR/CBZ import, and metadata storage.

## Features

- **Visual Thumbnail Display**: Browse your comic collection with front cover thumbnails in a scrollable grid
- **CBR/CBZ Import**: Automatically scan folders and import comic book archive files (CBR and CBZ formats)
- **Comic Vine Integration**: Search and import detailed metadata from Comic Vine API
- **SQLite Database**: Stores all comic book metadata locally using Entity Framework Core
- **Add/Edit/Delete**: Full CRUD operations for managing your collection
- **Search Functionality**: Find comics by title or publisher
- **Preferences Dialog**: Set and lock a default library folder for your comic files
- **Detailed Metadata**: Track the following for each comic:
  - Title
  - Issue Number
  - Publisher
  - Year
  - Condition (Mint, Near Mint, Very Fine, Fine, Very Good, Good, Fair, Poor)
  - Purchase Price
  - Cover Image
  - Notes
  - Comic Vine metadata (Description, Writer, Artist, Cover Date)

## How to Use

### Setting Up Preferences
1. Go to **File > Preferences**
2. Set your default library folder where your CBR/CBZ files are stored
3. Optionally, check "Lock library folder" to prevent accidental changes
4. **Optional**: Enter your Comic Vine API key to enable metadata search
   - Get a free API key at [Comic Vine API](https://comicvine.gamespot.com/api/)
5. Click "Save"

### Using Comic Vine Integration
1. When adding or editing a comic, click the **"Search Comic Vine..."** button
2. Enter a search term (e.g., "Amazing Spider-Man 1" or "Batman 1")
3. Browse the search results and select a comic
4. The application will automatically:
   - Populate title, issue number, publisher, and year
   - Download the cover image from Comic Vine
   - Add description, writer, and artist information to the notes
   - Store the Comic Vine ID for future reference
5. Review the imported data and make any adjustments
6. Click "Save" to add the comic to your collection

**Benefits of Comic Vine Integration:**
- Accurate and detailed metadata
- High-quality cover images
- Writer and artist credits
- Issue descriptions and summaries
- Standardized publisher and series information

### Importing CBR/CBZ Files
1. Click the "Import CBR/CBZ" button in the toolbar
2. If you haven't set a library folder in preferences, select the folder containing your comic files
3. The app will scan for all .cbr and .cbz files (including subfolders)
4. Cover images are automatically extracted from the first page
5. Comic information is parsed from filenames when possible
6. A progress dialog shows the import status
7. Duplicate comics (same title, issue, and publisher) are automatically skipped

### Adding a Comic Book Manually
1. Click the "Add Comic" button in the top toolbar
2. Fill in the comic book details
3. Click "Browse..." to select a cover image from your computer
4. Click "Save" to add the comic to your collection

### Creating Archives from Image Folders
You can import loose comic images and create a compressed archive (CBZ format):

1. Click the **"Create Archive..."** button in the toolbar
2. **Select Source Folder**: Browse to a folder containing comic page images (JPG, PNG, WebP, etc.)
3. **Enter Metadata**: 
   - Title (automatically suggested from folder name)
   - Issue number
   - Publisher
   - Year
4. **Choose Output Settings**:
   - Output folder (where the archive will be saved)
   - File name (automatically generated from metadata)
   - Format: CBZ (ZIP) - recommended and supported
5. **Options**:
   - Check "Add created archive to my collection" to automatically import it
6. Click **"Create Archive"**

The application will:
- Package all images into a compressed CBZ file
- Use natural sorting to ensure pages are in correct order
- Extract the first page as the cover image
- Add the comic to your collection (if selected)

**Supported Image Formats**: JPG, JPEG, PNG, BMP, GIF, WebP

**Use Cases**:
- Convert downloaded comic page scans into proper archives
- Organize loose image files
- Create archives from web comic downloads
- Package sequential art into readable comic format

### Viewing Comics
- All comics are displayed as thumbnails in the main window
- Thumbnails show the cover image and title with issue number
- Scroll through your collection using the scrollbar
- Use the zoom slider at the top to resize thumbnails (50%-300%)
- Double-click any comic to open it in the comic reader

### View Modes: All Comics vs. Unique Series
The application supports two viewing modes, toggled with the **"View Mode"** button:

**All Comics Mode** (default):
- Displays every comic in your collection as individual thumbnails
- Shows title and issue number for each comic
- Double-click to open the comic reader

**Unique Series Mode**:
- Groups comics by series title and shows one thumbnail per series
- Displays the series name and total issue count (e.g., "Batman (24 issues)")
- Series panels have a subtle blue tint to distinguish them from individual comics
- Double-click a series to drill down and view all issues in that series
- Use the **"← Back to Series"** button to return to the series overview

**Benefits of Series View**:
- Quickly see which series you collect
- Easily identify series with multiple issues
- Organize large collections by series
- Navigate to specific series without scrolling through all comics

**Workflow Example**:
1. Click **"View: All Comics"** button to switch to **"View: Series"**
2. Browse your collection by series
3. Double-click "Amazing Spider-Man (15 issues)" to view all Spider-Man comics
4. Click **"← Back to Series"** to return to the series overview
5. Click **"View: Series"** to switch back to **"View: All Comics"** mode

### Bulk Editing Comics
You can select and edit multiple comics at once to update common properties:

**Entering Selection Mode:**
1. Click the **"Select Comics"** button in the toolbar
2. Checkboxes appear on all comic thumbnails
3. Click comics to select/deselect them
4. The selection count is displayed below the buttons

**Bulk Editing Process:**
1. Select the comics you want to edit (click on thumbnails)
2. Click **"Bulk Edit..."** button
3. Check the fields you want to update:
   - Series/Title
   - Publisher
   - Year
   - Condition
   - Writer
   - Artist
4. Enter the new values for checked fields
5. **Optional**: Check "Rename comic files based on updated metadata"
   - Files will be renamed to: `Title #IssueNumber (Year) - Publisher.ext`
   - Example: `Batman_#001_(2016)_-_DC_Comics.cbz`
6. Click **"Preview"** to see what changes will be made
7. Click **"Apply Changes"** to execute the bulk update

**Use Cases:**
- Fix publisher names across multiple issues (e.g., "DC" → "DC Comics")
- Update series names when they've been entered inconsistently
- Add writer/artist credits to entire story arcs
- Standardize file naming conventions
- Update year for misidentified comics
- Change condition ratings after re-grading

**Important Notes:**
- Only selected/checked fields will be updated
- Unchecked fields remain unchanged for each comic
- File renaming is optional and can be disabled
- Preview shows exactly what will change before applying
- Changes cannot be undone (database backup recommended)
- File renames avoid overwriting existing files

**Exiting Selection Mode:**
- Click **"Cancel"** to exit without making changes
- Selections are cleared when exiting
- Apply Changes automatically exits selection mode

### Reading Comics
- Double-click any comic to open the built-in reader
- Navigate pages using:
  - Mouse wheel (scroll down = next page, scroll up = previous page)
  - Arrow keys (Left/Right)
  - Page Up/Page Down
  - Space bar (next page)
  - Navigation buttons at bottom
- When you reach the last page, automatically advances to the next comic in your collection
- Press Escape to close the reader

### Validating Comic Files
1. Go to **Tools > Validate Comic Files...**
2. The validation process will:
   - Check if files exist and are accessible
   - Verify archive integrity (CBR/CBZ format)
   - Test each image in the archive
   - Identify corrupted or invalid images
   - Check for memory-intensive large images
   - Validate cover image files
3. View a detailed report showing:
   - Color-coded status (Green = OK, Yellow = Warnings, Red = Errors)
   - File size and image counts
   - Specific issues preventing display
   - Detailed diagnostics for each comic
4. Filter results to show only problematic comics
5. Export the validation report to a text file

**Common Issues Diagnosed:**
- Missing or moved files
- Corrupted archive files
- Empty or invalid image files
- Unsupported image formats
- Oversized images causing memory errors
- Missing cover images

### Editing a Comic
- Double-click on any comic thumbnail to edit its details
- Or right-click and select "Edit"
- Make your changes and click "Save"

### Deleting a Comic
- Right-click on a comic thumbnail
- Select "Delete"
- Confirm the deletion

### Searching
1. Enter a search term in the search box (searches title and publisher)
2. Click "Search"
3. Click "Show All" to return to viewing your entire collection

## CBR/CBZ File Naming

For best results when importing, use filenames that follow these patterns:
- `Amazing Spider-Man #001 (2018)`
- `Batman 01 - DC Comics (2016)`
- `X-Men Vol 1 #100 (1990)`

The importer will attempt to extract:
- Title
- Issue Number
- Publisher
- Year

## Database and Cache Locations

**Database**: `%LocalAppData%\ComicBookCollector\comicbooks.db`

**Thumbnail Cache**: `%LocalAppData%\ComicBookCollector\Thumbnails`

**Settings**: `%LocalAppData%\ComicBookCollector\settings.json`

## Technical Details

- **Framework**: .NET 10 (WPF with the built-in Fluent theme; follows the Windows light/dark setting)
- **Imaging**: SkiaSharp decoding into frozen WPF bitmaps; thumbnails use a memory LRU plus a disk cache
- **Database**: SQLite with Entity Framework Core 8.0
- **Archive Support**: SharpCompress library for CBR (RAR) and CBZ (ZIP) files
- **Supported Image Formats**: JPG, JPEG, PNG, BMP, GIF, WEBP

## Tips

- For best display, use cover images with a portrait orientation (taller than wide)
- The application automatically creates the database on first run
- Cover images extracted from CBR/CBZ files are cached locally for faster loading
- Consider organizing your CBR/CBZ files in a dedicated folder structure for easy management
- Use the preferences to set a default library folder for quick imports
