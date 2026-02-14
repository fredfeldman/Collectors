# Multi-File Type Support Feature

## Overview

DocumentManager now supports multiple file types beyond PDFs, making it a truly universal document management system.

## Supported File Types

### Document Files
- **PDF** (.pdf) - Full viewer with page navigation and zoom
- **Text** (.txt, .log, .md, .csv) - Plain text viewer with syntax preservation
- **Rich Text** (.rtf) - Rich text viewer with formatting

### Microsoft Office Files
- **Word** (.doc, .docx, .docm, .dot, .dotx) - Opens in default application
- **Excel** (.xls, .xlsx, .xlsm, .xlsb, .xlt, .xltx) - Opens in default application
- **PowerPoint** (.ppt, .pptx, .pptm, .pot, .potx) - Opens in default application

### Image Files
- **Images** (.jpg, .jpeg, .png, .gif, .bmp, .tif, .tiff, .ico, .webp) - Built-in image viewer with zoom

## Features

### 1. Universal Import
- Import any supported file type from a folder
- Automatic file type detection
- Thumbnail generation for all file types

### 2. File Type Indicators
- Color-coded file type badges on thumbnails
- File type icons in the viewer
- Visual differentiation in the library

### 3. Smart Viewing
- **Internal viewers** for PDF, Text, RTF, and Images
- **External viewing** for Office files (opens in default application)
- Automatic viewer selection based on file type

### 4. Thumbnail Generation
- **PDF**: Extract cover page as thumbnail
- **Images**: Resize image for thumbnail
- **Text/RTF**: Preview first 500 characters with file type icon
- **Office files**: Generated icon-based thumbnail with file type color

## File Type Colors

Each file type has a distinctive color for easy identification:

- **PDF**: Red (#DC3545)
- **Text**: Gray (#6C757D)
- **RTF**: Dark Gray (#343A40)
- **Word**: Blue (#2B5797)
- **Excel**: Green (#21733E)
- **PowerPoint**: Orange (#B7472A)
- **Image**: Purple (#6F42C1)

## Usage

### Importing Files

1. Click **"Scan Documents"** button
2. Select a folder containing your documents
3. Choose whether to extract thumbnails
4. All supported files will be imported automatically

### Viewing Files

**Internal Viewers (Double-click):**
- PDF files open in the integrated PDF viewer
- Text files open in a text viewer
- RTF files open in a rich text viewer
- Image files open in an image viewer with zoom

**External Viewing (Right-click → Open in Default Application):**
- Office files open in their default applications
- All files can be opened externally if preferred

### Adding Individual Files

1. Click **"Add Document"**
2. Fill in document details
3. Click **"Browse..."** next to "File:"
4. Select any supported file type
5. Click **"Extract Thumbnail"** to generate a preview

## Technical Implementation

### FileTypeHelper Class
Provides centralized file type management:
- `GetFileType()` - Determines file type from extension
- `GetFileTypeDisplayName()` - Returns human-readable name
- `GetFileTypeColor()` - Returns color for UI elements
- `GetFileTypeIcon()` - Returns emoji icon for file type
- `CanViewInternally()` - Checks if file can be viewed in-app

### ThumbnailExtractor Class
Unified thumbnail extraction:
- `ExtractThumbnail()` - Generates appropriate thumbnail for any file type
- Handles PDF, Image, Text, RTF, and default icon generation
- Creates consistent 400x600 thumbnails

### UniversalViewerForm
Adaptive viewer that:
- Detects file type
- Loads appropriate viewing control
- Provides consistent toolbar
- Allows external opening for unsupported types

## Database Schema Update

The Document entity now includes:
- `FileType` (string) - Stores the file type for quick filtering

Existing databases are automatically updated with schema migration.

## Benefits

1. **Single Application** - Manage all your documents in one place
2. **Visual Organization** - Color-coded file types and thumbnails
3. **Quick Access** - Double-click to view or open
4. **Smart Previews** - Appropriate viewers for each file type
5. **Flexible Viewing** - Internal or external viewing options

## Viewer Features by File Type

### PDF Viewer
- Page navigation
- Zoom controls (In/Out, Fit Width, Fit Page)
- Keyboard shortcuts
- Mouse wheel support

### Text Viewer
- Syntax-preserved display
- Monospace font (Consolas)
- Scroll support
- Read-only viewing

### RTF Viewer
- Formatted text display
- Font and style preservation
- Scroll support
- Read-only viewing

### Image Viewer
- Zoom controls
- Fit to window
- Actual size display
- Black background for better viewing

### Office Files
- Opens in default application
- Full editing capabilities
- Preserves original formatting

## Known Limitations

1. Office files cannot be viewed internally (opens in default app)
2. Text preview limited to 500 characters in thumbnail
3. RTF parsing may fail for complex documents (falls back to icon)
4. Page count only available for PDF files

## Future Enhancements

Potential improvements:
- Office file previews using Office Interop
- Enhanced text viewer with syntax highlighting
- PDF annotation support
- Multi-page TIFF support
- Document conversion capabilities

## Migration Notes

For existing DocumentManager installations:
- Database automatically updates to add FileType column
- Existing documents get FileType populated from file extension
- No manual migration required
- Thumbnails can be regenerated using "Extract Thumbnail" button
