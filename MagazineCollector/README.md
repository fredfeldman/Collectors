# Magazine Collector

A Windows Forms application for organizing and managing PDF magazine collections, built with .NET 8.

## Features

### Core Functionality
- **Add Magazines**: Manually add magazines with detailed metadata
- **Import PDFs**: Bulk import PDF magazines from folders with automatic cover extraction
- **Auto Cover Extraction**: Automatically extract first page of PDFs as cover thumbnails
- **Bulk Cover Extraction**: Extract covers for all magazines missing cover images
- **View Modes**: 
  - View all magazines individually
  - Group by magazine title to see collections
- **Search & Filter**: Search by title, publisher, or keywords; filter by publisher, year, or category
- **Edit & Delete**: Edit magazine details or remove magazines from your collection

### Magazine Information
- Title and Issue Number
- Publisher
- Publication Date (Year and Month)
- Category (e.g., Technology, Fashion, Sports, etc.)
- Editor
- Page Count
- Condition (Mint, Near Mint, Very Fine, etc.)
- Purchase Price
- Keywords for better searchability
- Cover image
- PDF file path
- Notes

### Advanced Features
- **Integrated PDF Viewer**: Built-in PDF viewer for reading magazines within the app
  - Page navigation with keyboard shortcuts
  - Multiple zoom modes (Fit Width, Fit Page, Custom Zoom)
  - Fast, high-quality rendering
  - No external PDF reader required
- **Thumbnail View**: Scalable thumbnail view with zoom slider (50%-200%)
- **Image Caching**: Optimized image loading with intelligent caching
- **Bulk Edit**: Select multiple magazines and update common fields
- **External PDF Viewer Option**: Open magazines in your system's default PDF reader
- **Database Storage**: SQLite database for reliable storage
- **Preferences**: Configure library folder, cache settings, and debug logging

## Getting Started

### Requirements
- Windows 10/11
- .NET 8 Runtime

### Installation
1. Clone or download this repository
2. Open `MagazineCollector.sln` in Visual Studio 2022
3. Build and run the application

### First Time Setup
1. Go to File → Preferences
2. Set your magazine library folder (optional)
3. Configure thumbnail cache location
4. Start adding magazines!

## Usage

### Adding Magazines
- Click "Add Magazine" to manually add a magazine
- Fill in the magazine details
- Browse for cover image and PDF file
- Click Save

### Importing PDFs
- Click "Import PDFs"
- Select a folder containing PDF files
- The app will import all PDFs as magazine entries
- Edit each entry to add detailed metadata

### Organizing Your Collection
- Use the filter dropdowns to narrow down by Publisher, Year, or Category
- Use the search box to find magazines by title, publisher, or keywords
- Click "View: All Magazines" to toggle between individual and grouped views
- Use the zoom slider to adjust thumbnail size

### Bulk Editing
- Click "Select" to enter selection mode
- Click magazines to select them
- Click "Bulk Edit" to update common fields for all selected magazines
- Apply changes and exit selection mode

## Data Storage

The application stores:
- **Database**: `%LocalAppData%\MagazineCollector\magazines.db`
- **Thumbnails**: `%LocalAppData%\MagazineCollector\Thumbnails\`
- **Settings**: `%LocalAppData%\MagazineCollector\settings.json`
- **Debug Log**: `%LocalAppData%\MagazineCollector\debug.log` (if enabled)

## Tips

1. **Cover Images**: 
   - Use automatic PDF extraction for quick setup (click "Extract from PDF" button)
   - Or manually select high-quality cover images in JPG or PNG format
   - The first page of the PDF is automatically extracted at high quality
2. **Organization**: Use consistent naming for publishers and categories
3. **Keywords**: Add relevant keywords to make searching easier
4. **Backup**: Regularly backup your database file
5. **Performance**: If the app slows down with many magazines, try clearing the thumbnail cache
6. **Bulk Operations**: Use Tools → Extract Missing Covers to quickly generate thumbnails for existing magazines

## Troubleshooting

### PDFs Not Opening
- Ensure you have a PDF reader installed (e.g., Adobe Reader, Edge)
- Check that the file path is correct
- Use "Edit" to relocate the PDF file if it has moved

### Missing Thumbnails
- Verify the cover image path is correct
- Try clearing the thumbnail cache in Preferences
- Ensure the image file format is supported (JPG, PNG, BMP, GIF)

### Performance Issues
- Clear thumbnail cache regularly
- Reduce zoom level for faster rendering
- Use filters to view smaller subsets of your collection

## Credits

Built using:
- .NET 8
- Windows Forms
- Entity Framework Core with SQLite
- PdfiumViewer for PDF support

## License

This is a template application based on ComicBookCollector. Modify and use as needed for your personal magazine collection management.
