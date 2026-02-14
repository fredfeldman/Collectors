# Document Manager

A Windows Forms application for managing document collections with support for multiple file types and integrated viewing capabilities.

## Features

- **Multi-File Type Support**: Manage PDFs, text files, RTF documents, Microsoft Office files, and images
- **Document Library Management**: Add, edit, and delete documents with rich metadata
- **Default Categories**: 27+ pre-defined categories (Product Manual, Technical Data, Screen Captures, etc.)
- **Preferences Dialog**: Configure library folder, thumbnail cache, and debug settings
- **Universal Viewer**: View documents directly within the application
  - **PDF Viewer**: Page navigation, zoom controls, keyboard shortcuts
  - **Text Viewer**: Plain text display with syntax preservation
  - **RTF Viewer**: Rich text with formatting support
  - **Image Viewer**: Zoom and fit-to-window capabilities
  - **Office Files**: Opens in default application (Word, Excel, PowerPoint)
- **Smart Thumbnails**: Automatically generate previews for all file types
- **Search and Filter**: Find documents by title, author, tags, category, or year
- **File Type Indicators**: Color-coded badges and icons for easy identification
- **Bulk Import**: Import multiple files from folders at once (Scan Documents)
- **Thumbnail Zoom**: Adjust the size of document thumbnails (50-200%)
- **Debug Logging**: Optional verbose logging for troubleshooting

## Supported File Types

### Documents
- **PDF** (.pdf) - Full internal viewer
- **Text** (.txt, .log, .md, .csv) - Internal text viewer
- **Rich Text** (.rtf) - Internal RTF viewer

### Microsoft Office
- **Word** (.doc, .docx, .docm) - Opens in default app
- **Excel** (.xls, .xlsx, .xlsm) - Opens in default app
- **PowerPoint** (.ppt, .pptx, .pptm) - Opens in default app

### Images
- **Images** (.jpg, .png, .gif, .bmp, .tif) - Internal image viewer

## Getting Started

### Prerequisites

- .NET 8.0 SDK
- Windows operating system

### Building the Application

1. Open the solution in Visual Studio 2022 or later
2. Build the DocumentManager project
3. Run the application

## Usage

### Adding Documents

1. Click the **"Add Document"** button in the toolbar
2. Fill in the document information:
   - Title (required)
   - Author
   - Category (select from 27+ default categories or type your own)
   - Year
   - Tags
   - File path (any supported file type)
   - Notes
3. Optionally, click **"Extract Thumbnail"** to automatically generate a preview
4. Click **"Save"**

#### Default Categories Available
Select from pre-defined categories like:
- Product Manual, Technical Data, Screen Captures
- Presentations, Reports, Contracts, Invoices
- Research Papers, User Guides, and many more
- Or type your own custom category

See [DEFAULT_CATEGORIES_FEATURE.md](DEFAULT_CATEGORIES_FEATURE.md) for the complete list.

### Viewing Documents

- **Double-click** any document thumbnail to open it in the appropriate viewer
- **Right-click** a document for additional options:
  - Read Document (opens in integrated viewer)
  - Open in External Viewer
  - Edit
  - Delete

### PDF Viewer Controls

#### Navigation
- **Previous/Next buttons**: Navigate between pages
- **Page number field**: Jump to a specific page
- **Arrow keys** or **Page Up/Down**: Navigate pages
- **Home/End**: Jump to first/last page
- **Mouse wheel**: Scroll through pages

#### Zoom Controls
- **🔍+ / 🔍-**: Zoom in/out
- **Fit Width**: Adjust page to fit window width
- **Fit Page**: Adjust entire page to fit window
- **Ctrl + Mouse Wheel**: Zoom in/out
- **Ctrl + Plus/Minus**: Zoom in/out
- **Ctrl + 0**: Fit to width

### Importing Multiple Documents

1. Click **"Scan Documents"** in the toolbar
2. Select a folder containing your documents
3. Choose whether to automatically extract thumbnails
4. The application will import all supported file types and add them to your library

### Search and Filter

- Use the **search box** to find documents by title, author, or tags
- Filter by **Category** or **Year** using the dropdown menus
- Click **"Show All"** to clear all filters

### Thumbnail Zoom

- Use the **zoom slider** in the filter panel to adjust thumbnail size (50% - 200%)
- Your zoom preference is saved for future sessions

## Data Storage

- Database: `%LocalAppData%\DocumentManager\documents.db`
- Thumbnails: `%LocalAppData%\DocumentManager\Thumbnails`
- Settings: `%LocalAppData%\DocumentManager\settings.json`
- Debug Log: `%LocalAppData%\DocumentManager\debug.log` (when verbose logging is enabled)

## Database Schema

The Document entity includes:
- Id (auto-generated)
- Title
- Author
- Category
- Year
- Tags (comma-separated)
- FilePath (path to document file)
- FileType (detected file type)
- CoverImagePath (path to thumbnail image)
- PageCount (for PDFs)
- Notes
- DateAdded
- CoverPageIndex (which page to use for PDF thumbnails)

## File Type Indicators

Each file type has a distinctive visual identity:
- **Color-coded badges** on thumbnails
- **File type icons** (📄 PDF, 📝 TXT, 📘 Word, 📊 Excel, 📽️ PowerPoint, 🖼️ Image)
- **Intelligent thumbnails** adapted to content type

## Tips

- Organize documents using categories (e.g., "Technical", "Research", "Personal")
- Use tags for better searchability (comma-separated)
- Extract thumbnails for better visual organization
- Use internal viewers for PDFs, text, RTF, and images
- Office files open in their default applications for full editing
- File type badges help you quickly identify document types

## Troubleshooting

### File Not Found
If a file has been moved or deleted, the application will prompt you to locate it manually when you try to open it.

### Thumbnail Extraction Fails
- Ensure the file is not corrupted
- Check that PDF files are not password-protected
- Some file types use icon-based thumbnails by default
- Enable verbose logging in settings for detailed error information

### Office Files Won't Open
- Ensure you have the appropriate Microsoft Office applications installed
- The application will try to open files in their default associated program
- Check Windows file associations if files don't open properly

### Performance
- Large files may take longer to load and render
- Thumbnail extraction is faster when done in bulk during import
- Thumbnail cache improves loading times after first extraction
- Image files are resized for optimal performance

## Advanced Features

For detailed information about multi-file type support, see [MULTI_FILE_TYPE_SUPPORT.md](MULTI_FILE_TYPE_SUPPORT.md)

## Based on MagazineCollector Template

This application was created using the MagazineCollector app as a template, expanded to support multiple document types for universal document management.
