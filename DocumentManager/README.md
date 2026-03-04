# 📚 Document Manager

A powerful, modern Windows desktop application for organizing, managing, and viewing your document collection. Built with .NET 8 and Windows Forms, Document Manager helps you keep track of PDFs, Office documents, images, and more with an intuitive interface and robust features.

![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)
![C#](https://img.shields.io/badge/C%23-12.0-239120?logo=csharp)
![Windows Forms](https://img.shields.io/badge/Windows%20Forms-WinForms-0078D4?logo=windows)
![License](https://img.shields.io/badge/license-MIT-blue)

## ✨ Features

### 📄 Document Management
- **Add & Edit Documents** - Rich metadata including title, author, category, year, tags, and notes
- **Smart Import** - Automatically scan folders and import documents with intelligent categorization
- **Category System** - Organize documents with customizable, color-coded categories
- **Search & Filter** - Powerful search by title, author, tags with category and year filtering
- **Thumbnail View** - Visual grid layout with document previews and file type badges

### 📁 Advanced Organization
- **Folder Browser** - Hierarchical folder view with drag-and-drop support
- **Category Manager** - Full CRUD operations for categories with colors, sort order, and descriptions
- **27 Default Categories** - Pre-configured categories for common document types
- **Custom Categories** - Create unlimited custom categories tailored to your needs
- **Tags System** - Multi-tag support for flexible document organization

### 👁️ Document Viewing
- **Universal Viewer** - View documents directly within the application
- **PDF Viewer** - Dedicated high-performance PDF viewing with navigation controls
- **External Viewer** - Open documents in default system applications
- **Thumbnail Extraction** - Automatic or manual thumbnail generation
- **Page Count Detection** - Automatic page counting for supported formats

### 🎨 User Interface
- **Modern Design** - Clean, intuitive interface with professional styling
- **Zoom Controls** - Adjustable thumbnail sizes (50%-200%)
- **Tab Interface** - Switch between Documents and Folders views
- **Status Bar** - Real-time information and version display
- **Responsive Layout** - Adapts to different screen sizes and resolutions

### 🛠️ Technical Features
- **SQLite Database** - Fast, reliable local storage with Entity Framework Core
- **File Type Support** - PDF, Word, Excel, PowerPoint, images, text files, and more
- **Duplicate Detection** - Smart duplicate checking during import
- **Debug Logging** - Comprehensive logging for troubleshooting
- **Performance Optimized** - Efficient caching and database indexing

## 📋 Requirements

### System Requirements
- **Operating System**: Windows 10/11 (64-bit)
- **Framework**: .NET 8.0 Runtime
- **Memory**: 4 GB RAM minimum (8 GB recommended)
- **Disk Space**: 100 MB for application + space for documents and cache
- **Display**: 1024x768 minimum resolution (1920x1080 recommended)

### Dependencies
- .NET 8.0 Desktop Runtime
- Microsoft.EntityFrameworkCore.Sqlite (7.0+)
- PDFiumSharp (for PDF viewing)
- System.Drawing.Common

## 🚀 Getting Started

### Installation

1. **Download Release**
   - Download the latest release from the [Releases](https://github.com/fredfeldman/Collectors/releases) page
   - Extract the ZIP file to your preferred location

2. **Install .NET Runtime** (if not already installed)
   - Download from [Microsoft .NET Downloads](https://dotnet.microsoft.com/download/dotnet/8.0)
   - Install the Desktop Runtime package

3. **Launch Application**
   - Run `DocumentManager.exe`
   - The application will create necessary folders and database on first run

### First Launch

On first launch, Document Manager will:
- Create a local database at `%LocalAppData%\DocumentManager\documents.db`
- Initialize the thumbnail cache at `%LocalAppData%\DocumentManager\Thumbnails`
- Seed 27 default document categories
- Open with an empty document collection

### Quick Start

1. **Configure Preferences** (Optional)
   - Go to **File → Preferences**
   - Set your document library folder
   - Enable/disable verbose logging

2. **Import Documents**
   - Click **Scan Documents** or use **File → Smart Import**
   - Select a folder containing documents
   - Documents will be automatically imported with metadata

3. **Organize Documents**
   - Use **Tools → Category Manager** to customize categories
   - Edit document metadata by right-clicking and selecting **Edit**
   - Add tags for flexible organization

4. **View Documents**
   - Double-click any document to open in the built-in viewer
   - Right-click for context menu with additional options
   - Use zoom controls to adjust thumbnail sizes

## 📖 User Guide

### Adding Documents Manually

1. Click **Add Document** button
2. Fill in document information:
   - **Title** (required)
   - **Author**
   - **Category** (select from dropdown or type new)
   - **Year**
   - **Tags** (comma-separated)
   - **File Path** (browse to document)
   - **Page Count**
   - **Notes**
3. Click **Extract Thumbnail** to generate preview (optional)
4. Click **Save**

### Smart Import

Smart Import scans folders and automatically imports documents:

1. Click **File → Smart Import** (or **Scan Documents** button)
2. Select folder to scan
3. Choose import options:
   - Scan subdirectories
   - Category assignment
   - Duplicate handling
4. Click **Start Import**
5. Review results and imported documents

**Smart Import Features:**
- Automatic file type detection
- Intelligent category suggestions
- Duplicate detection
- Batch thumbnail extraction
- Progress reporting

### Category Manager

Manage your document categories with powerful features:

1. Go to **Tools → Category Manager**
2. Available operations:
   - **New**: Create custom categories
   - **Edit**: Modify existing categories
   - **Delete**: Remove unused categories
   - **Move Up/Down**: Change sort order
   - **Import Defaults**: Add 27 predefined categories

**Category Properties:**
- **Name**: Unique identifier
- **Description**: Optional notes
- **Color**: Visual coding (hex color)
- **Sort Order**: Display position
- **Is Default**: System category flag

### Search & Filter

Find documents quickly with powerful search:

1. **Quick Search**:
   - Enter keywords in search box
   - Searches title, author, and tags
   - Real-time results

2. **Category Filter**:
   - Select category from dropdown
   - Shows only documents in that category

3. **Year Filter**:
   - Select year from dropdown
   - Shows documents from that year

4. **Combine Filters**:
   - Use multiple filters together
   - Click **Show All** to reset

### Folder Browser

Organize documents by folder structure:

1. Switch to **Folders** tab
2. Navigate folder tree in left panel
3. View document details in right panel
4. Drag and drop documents to move between folders

**Folder Features:**
- Hierarchical view
- Drag-and-drop support
- Right-click context menus
- Document count indicators

### Document Viewing

Multiple viewing options:

1. **Internal Viewer** (double-click or right-click → Read Document):
   - PDFs open in PDF Viewer
   - Other formats in Universal Viewer
   - Navigation controls
   - Zoom and page controls

2. **External Viewer** (right-click → Open in External Viewer):
   - Opens in default system application
   - Full native functionality

3. **Context Menu**:
   - Read Document
   - Open in External Viewer
   - Edit (metadata)
   - Delete

### Editing Documents

Edit document metadata at any time:

1. Right-click document → **Edit**
2. Modify any fields
3. Update thumbnail if needed
4. Click **Save**

Changes are immediately reflected in the database and UI.

### Deleting Documents

Remove documents from collection:

1. Right-click document → **Delete**
2. Confirm deletion
3. Choose whether to delete file from disk (optional)

**Note**: Deleting from the collection does not automatically delete the file unless you choose to.

## 🏗️ Architecture

### Technology Stack

```
┌─────────────────────────────────────────┐
│         Document Manager UI              │
│         (Windows Forms)                  │
└─────────────────────────────────────────┘
                 │
    ┌────────────┼────────────┐
    │            │            │
    ▼            ▼            ▼
┌─────────┐  ┌─────────┐  ┌─────────┐
│Document │  │Category │  │ Smart   │
│ Manager │  │ Manager │  │ Import  │
└─────────┘  └─────────┘  └─────────┘
                 │
                 ▼
    ┌────────────────────────────┐
    │   Entity Framework Core    │
    │   (Data Access Layer)      │
    └────────────────────────────┘
                 │
                 ▼
    ┌────────────────────────────┐
    │     SQLite Database        │
    │     (Local Storage)        │
    └────────────────────────────┘
```

### Database Schema

#### Documents Table
| Column | Type | Description |
|--------|------|-------------|
| Id | INTEGER | Primary key |
| Title | TEXT | Document title |
| Author | TEXT | Document author |
| Category | TEXT | Category name |
| Year | INTEGER | Publication year |
| Tags | TEXT | Comma-separated tags |
| FilePath | TEXT | Full path to document |
| CoverImagePath | TEXT | Path to thumbnail |
| PageCount | INTEGER | Number of pages |
| Notes | TEXT | User notes |
| DateAdded | DATETIME | Import timestamp |
| CoverPageIndex | INTEGER | Thumbnail page number |
| FileType | TEXT | File type (PDF, DOCX, etc.) |

#### Categories Table
| Column | Type | Description |
|--------|------|-------------|
| Id | INTEGER | Primary key |
| Name | TEXT | Category name (unique) |
| Description | TEXT | Category description |
| Color | TEXT | Hex color code |
| SortOrder | INTEGER | Display order |
| IsDefault | BOOLEAN | System category flag |
| DateCreated | DATETIME | Creation timestamp |

### File Structure

```
DocumentManager/
├── bin/                      # Compiled binaries
├── obj/                      # Build artifacts
├── AppSettings.cs            # Application settings
├── Category.cs               # Category entity
├── CategoryInitializer.cs    # Category database setup
├── CategoryManagerForm.cs    # Category management UI
├── DefaultCategories.cs      # Predefined categories
├── DebugLogger.cs            # Logging utility
├── Document.cs               # Document entity
├── DocumentContext.cs        # EF Core database context
├── DocumentForm.cs           # Add/Edit document UI
├── FileTypeHelper.cs         # File type detection
├── Form1.cs                  # Main application form
├── PdfThumbnailExtractor.cs  # PDF thumbnail generation
├── PdfViewerForm.cs          # PDF viewing UI
├── PreferencesForm.cs        # Settings UI
├── Program.cs                # Application entry point
├── SmartImportForm.cs        # Bulk import UI
├── SmartImportService.cs     # Import logic
├── ThumbnailExtractor.cs     # Thumbnail generation
├── UniversalViewerForm.cs    # Universal document viewer
└── README.md                 # This file
```

### Data Storage

**Database Location**: `%LocalAppData%\DocumentManager\documents.db`

**Cache Location**: `%LocalAppData%\DocumentManager\Thumbnails\`

**Settings Location**: `%LocalAppData%\DocumentManager\settings.json`

## 🎯 Supported File Types

### Document Types
- **PDF** (`.pdf`) - Portable Document Format
- **Microsoft Word** (`.doc`, `.docx`) - Word documents
- **Microsoft Excel** (`.xls`, `.xlsx`) - Spreadsheets
- **Microsoft PowerPoint** (`.ppt`, `.pptx`) - Presentations
- **Text Files** (`.txt`, `.rtf`) - Plain text and rich text
- **Images** (`.jpg`, `.png`, `.gif`, `.bmp`) - Image files
- **Other** - Additional formats via external viewers

### File Type Features
- Automatic type detection
- Color-coded badges
- Type-specific icons
- Optimized viewing

## ⚙️ Configuration

### Preferences

Access via **File → Preferences**:

- **Library Folder**: Default import location
- **Thumbnail Cache Path**: Thumbnail storage location
- **Verbose Debug Logging**: Enable detailed logs
- **Auto-Extract Thumbnails**: Generate thumbnails on import

### Database Management

Tools available under **File → Preferences** or context menus:

- **Optimize Database**: Run SQLite VACUUM
- **Clear Cache**: Remove all cached thumbnails
- **Rebuild Cache**: Regenerate all thumbnails
- **Export Data**: Backup database (planned)

## 🐛 Troubleshooting

### Common Issues

**Documents not showing thumbnails:**
- Use **Extract Thumbnail** button in Edit form
- Check thumbnail cache folder exists
- Try **Rebuild Cache** in maintenance

**Search not working:**
- Click **Show All** to reset filters
- Check search terms spelling
- Verify documents exist in database

**Import fails:**
- Check file permissions
- Verify file formats supported
- Review debug log for errors

**PDF Viewer crashes:**
- Update .NET 8 runtime
- Check PDF file integrity
- Try external viewer instead

### Debug Logging

Enable verbose logging:
1. **File → Preferences**
2. Check **Verbose Debug Logging**
3. Restart application
4. Logs saved to `%LocalAppData%\DocumentManager\debug.log`

### Database Corruption

If database appears corrupted:
1. Close application
2. Backup `documents.db`
3. Delete corrupted database
4. Restart application (creates new database)
5. Re-import documents

## 📚 Documentation

### Feature Guides
- [Category Manager](CATEGORY_MANAGER_FEATURE.md) - Comprehensive category management
- [Smart Import](SMART_IMPORT_FEATURE.md) - Bulk import documentation
- [Folder Browser](FOLDER_BROWSER_FEATURE.md) - Folder management guide

### Technical Documentation
- [Category Manager Architecture](CATEGORY_MANAGER_DIAGRAM.md)
- [Smart Import Summary](SMART_IMPORT_SUMMARY.md)
- [Database Schema](CATEGORY_MANAGER_FEATURE.md#database-integration)

### Quick References
- [Category Manager Quick Ref](CATEGORY_MANAGER_QUICKREF.md)
- [Smart Import Quick Start](SMART_IMPORT_QUICKSTART.md)
- [Folder Browser Quick Ref](FOLDER_BROWSER_QUICKREF.md)

## 🔧 Development

### Building from Source

**Prerequisites:**
- Visual Studio 2022 or later
- .NET 8 SDK
- Windows 10/11 SDK

**Steps:**
```bash
git clone https://github.com/fredfeldman/Collectors.git
cd Collectors/DocumentManager
dotnet restore
dotnet build
dotnet run
```

### Project Structure

```csharp
namespace DocumentManager
{
    // Core entities
    public class Document { }
    public class Category { }
    
    // Database
    public class DocumentContext : DbContext { }
    
    // Forms
    public partial class Form1 : Form { }
    public partial class DocumentForm : Form { }
    public partial class CategoryManagerForm : Form { }
    
    // Services
    public static class SmartImportService { }
    public static class CategoryInitializer { }
}
```

### Contributing

Contributions are welcome! Please follow these guidelines:

1. **Fork** the repository
2. **Create** a feature branch (`git checkout -b feature/AmazingFeature`)
3. **Commit** your changes (`git commit -m 'Add amazing feature'`)
4. **Push** to the branch (`git push origin feature/AmazingFeature`)
5. **Open** a Pull Request

**Code Standards:**
- Follow C# coding conventions
- Add XML documentation comments
- Include unit tests for new features
- Update README for user-facing changes

## 📝 Changelog

### Version 1.0.0 (Current)

**Features:**
- ✨ Initial release
- 📁 Document management with rich metadata
- 🎨 Category Manager with CRUD operations
- 📥 Smart Import with automatic categorization
- 🗂️ Folder browser with drag-and-drop
- 👁️ Universal document viewer
- 📄 Dedicated PDF viewer
- 🔍 Search and filtering
- 🎯 Zoom controls (50%-200%)
- 💾 SQLite database with Entity Framework Core

**Improvements:**
- Enlarged DocumentForm with better spacing
- Designer-compatible forms
- 27 default categories pre-configured
- Color-coded file type badges
- Comprehensive documentation

**Bug Fixes:**
- Fixed designer lambda expression issues
- Improved form loading performance
- Enhanced error handling

## 🤝 Credits

### Development
- **Lead Developer**: Fred Feldman
- **Framework**: .NET 8 by Microsoft
- **Database**: SQLite with Entity Framework Core

### Libraries & Dependencies
- **PDFiumSharp** - PDF rendering
- **Microsoft.EntityFrameworkCore.Sqlite** - Database ORM
- **System.Drawing.Common** - Image processing

### Special Thanks
- .NET Community
- Stack Overflow Contributors
- GitHub Copilot

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](../LICENSE) file for details.

## 🔗 Links

- **Repository**: [https://github.com/fredfeldman/Collectors](https://github.com/fredfeldman/Collectors)
- **Issues**: [https://github.com/fredfeldman/Collectors/issues](https://github.com/fredfeldman/Collectors/issues)
- **Releases**: [https://github.com/fredfeldman/Collectors/releases](https://github.com/fredfeldman/Collectors/releases)

## 💬 Support

Need help? Have questions?

- 📖 Check the [Documentation](#-documentation)
- 🐛 [Report a Bug](https://github.com/fredfeldman/Collectors/issues)
- 💡 [Request a Feature](https://github.com/fredfeldman/Collectors/issues)
- 📧 Email: support@example.com

## 🎯 Roadmap

### Planned Features
- [ ] Cloud sync support (OneDrive, Dropbox)
- [ ] Advanced search with boolean operators
- [ ] Document version control
- [ ] Bulk operations (move, categorize, tag)
- [ ] Export to various formats (CSV, JSON, XML)
- [ ] Custom metadata fields
- [ ] Document annotations
- [ ] OCR support for scanned documents
- [ ] Full-text search
- [ ] Mobile companion app

### Future Improvements
- [ ] Dark mode theme
- [ ] Customizable UI layouts
- [ ] Plugin system for extensions
- [ ] Multi-language support
- [ ] Advanced reporting and statistics
- [ ] Integration with cloud services
- [ ] Automated backups
- [ ] Document sharing capabilities

---

**Made with ❤️ using .NET 8 and Windows Forms**

*Document Manager - Organize your digital document library with ease*
