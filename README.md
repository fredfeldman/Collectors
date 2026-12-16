# Collectors Suite

A comprehensive collection management system built with .NET 8 and Windows Forms. This solution contains three powerful desktop applications for organizing and managing digital collections of comic books, magazines, and general documents. Created with Copilot

![.NET Version](https://img.shields.io/badge/.NET-8.0-blue)
![Platform](https://img.shields.io/badge/Platform-Windows-lightgrey)
![License](https://img.shields.io/badge/License-MIT-green)

## 📦 Projects Overview

### 1. Comic Book Collector
A specialized application for managing comic book collections with CBR/CBZ archive support and Comic Vine API integration.

**Key Features:**
- **CBR/CBZ Import**: Automatically scan and import comic book archive files
- **Comic Vine Integration**: Search and import detailed metadata from Comic Vine API
- **Archive Creator**: Convert loose image folders into CBZ archives
- **Visual Thumbnail Grid**: Browse your collection with front cover thumbnails
- **Metadata Management**: Track title, issue number, publisher, year, condition, writer, artist, and more
- **Built-in Validation**: Verify archive integrity and comic book data
- **Bulk Operations**: Batch import and bulk editing capabilities

**Technologies:**
- Entity Framework Core with SQLite
- SharpCompress for archive handling
- SkiaSharp for image processing
- Comic Vine API integration

📖 [Read Comic Book Collector Documentation →](ComicBookCollector/README.md)

---

### 2. Magazine Collector
A sophisticated application for organizing and managing PDF magazine collections with an integrated PDF viewer.

**Key Features:**
- **PDF Support**: Import and manage magazine collections in PDF format
- **Integrated PDF Viewer**: Read magazines directly within the app with page navigation and zoom
- **Auto Cover Extraction**: Automatically extract first page as cover thumbnail
- **Grouped View**: View magazines individually or grouped by title
- **Bulk Editing**: Select multiple magazines and update common fields at once
- **Smart Search & Filter**: Filter by publisher, year, category, and search by keywords
- **Smart Import**: AI-powered metadata extraction from filenames and folder structures
- **Image Caching**: Optimized thumbnail loading with intelligent cache management

**Technologies:**
- Entity Framework Core with SQLite
- Docnet.Core for PDF rendering and manipulation
- Advanced PDF viewing controls with zoom and navigation

📖 [Read Magazine Collector Documentation →](MagazineCollector/README.md)

---

### 3. Document Manager
A versatile document management system supporting multiple file types with universal viewing capabilities.

**Key Features:**
- **Multi-Format Support**: PDFs, Office documents (Word, Excel, PowerPoint), text files, RTF, images
- **Universal Viewer**: Built-in viewers for PDFs, text, RTF, and images
- **Smart Import**: Intelligent bulk import with automatic metadata extraction
- **Folder Browser**: Organize documents in virtual folders with drag-and-drop support
- **27+ Default Categories**: Pre-configured categories for common document types
- **File Type Indicators**: Color-coded badges for easy file type identification
- **Advanced Search**: Search by title, author, tags, category, or year
- **Thumbnail Zoom**: Adjustable thumbnail sizes (50-200%)

**Technologies:**
- Entity Framework Core with SQLite
- Docnet.Core for PDF rendering
- Rich Text and image viewing controls
- Smart Import Service for intelligent metadata extraction

📖 [Read Document Manager Documentation →](DocumentManager/README.md)

---

## 🚀 Getting Started

### Prerequisites
- **Windows 10/11**
- **.NET 8 SDK** - [Download here](https://dotnet.microsoft.com/download/dotnet/8.0)
- **.NET 10 SDK** for ComicBookCollector (WPF, Fluent theme) - [Download here](https://dotnet.microsoft.com/download/dotnet/10.0)
- **Visual Studio 2022** (recommended) or any IDE that supports .NET 8

### Installation

1. **Clone the repository:**
   ```bash
   git clone https://github.com/fredfeldman/Collectors.git
   cd Collectors
   ```

2. **Open the solution:**
   ```
   Open Collectors.sln in Visual Studio 2022
   ```

3. **Build the solution:**
   - Right-click the solution in Solution Explorer
   - Select "Build Solution" or press `Ctrl+Shift+B`

4. **Run an application:**
   - Set your desired project as the startup project
   - Press `F5` to run with debugging or `Ctrl+F5` without debugging

### Quick Start for Each Application

#### Comic Book Collector
1. Launch the application
2. Go to **File → Preferences** to set your library folder
3. Optionally add your Comic Vine API key for metadata search
4. Click **"Import CBR/CBZ"** to scan your comic collection
5. Use **"Add Comic"** to manually add entries with Comic Vine search

#### Magazine Collector
1. Launch the application
2. Go to **File → Preferences** to configure settings
3. Click **"Import PDFs"** to scan a folder with magazine PDFs
4. Use **Smart Import** for intelligent metadata extraction
5. Click **"Extract Covers"** to generate thumbnails automatically

#### Document Manager
1. Launch the application
2. Go to **File → Preferences** to set your library folder
3. Click **"Scan Documents"** to import files in bulk
4. Use **Smart Import** for automatic categorization
5. Organize documents using the **Folders** tab with drag-and-drop

---

## 🏗️ Solution Architecture

### Common Design Patterns
All three applications follow consistent architectural patterns:

- **Entity Framework Core**: SQLite database with code-first approach
- **Windows Forms**: Modern UI with custom controls and responsive layouts
- **Settings Management**: JSON-based application settings (AppSettings.cs)
- **Debug Logging**: Optional verbose logging for troubleshooting (DebugLogger.cs)
- **Preferences Dialog**: Centralized configuration for library paths and settings

### Shared Technologies
- **.NET 8**: Latest long-term support version
- **Entity Framework Core 8.0**: For data persistence
- **SQLite**: Lightweight, file-based database
- **Windows Forms**: Native Windows desktop UI framework

### Project-Specific Technologies

| Technology | Comic Book | Magazine | Document |
|------------|------------|----------|----------|
| **SharpCompress** | ✅ | ❌ | ❌ |
| **SkiaSharp** | ✅ | ❌ | ❌ |
| **Docnet.Core** | ❌ | ✅ | ✅ |
| **Comic Vine API** | ✅ | ❌ | ❌ |
| **Smart Import** | ❌ | ✅ | ✅ |
| **Folder Browser** | ❌ | ❌ | ✅ |

---

## 💾 Data Storage

Each application maintains its own isolated data storage:

### Comic Book Collector
- **Database**: `%LocalAppData%\ComicBookCollector\comics.db`
- **Thumbnails**: Stored within the database
- **Settings**: `%LocalAppData%\ComicBookCollector\settings.json`

### Magazine Collector
- **Database**: `%LocalAppData%\MagazineCollector\magazines.db`
- **Thumbnails**: `%LocalAppData%\MagazineCollector\Thumbnails\`
- **Settings**: `%LocalAppData%\MagazineCollector\settings.json`
- **Debug Log**: `%LocalAppData%\MagazineCollector\debug.log`

### Document Manager
- **Database**: `%LocalAppData%\DocumentManager\documents.db`
- **Thumbnails**: `%LocalAppData%\DocumentManager\Thumbnails\`
- **Settings**: `%LocalAppData%\DocumentManager\settings.json`
- **Debug Log**: `%LocalAppData%\DocumentManager\debug.log`

---

## 🎯 Key Features Comparison

| Feature | Comic Book | Magazine | Document |
|---------|------------|----------|----------|
| **File Formats** | CBR, CBZ | PDF | PDF, Office, Text, RTF, Images |
| **Built-in Viewer** | Comic Reader | PDF Viewer | Universal Viewer |
| **Bulk Import** | ✅ | ✅ | ✅ |
| **Smart Import** | ❌ | ✅ | ✅ |
| **API Integration** | Comic Vine | ❌ | ❌ |
| **Archive Creation** | ✅ | ❌ | ❌ |
| **Folder Organization** | ❌ | ❌ | ✅ |
| **Thumbnail Zoom** | ✅ | ✅ | ✅ |
| **Search & Filter** | ✅ | ✅ | ✅ |
| **Bulk Edit** | ✅ | ✅ | ❌ |
| **Validation** | ✅ | ❌ | ❌ |

---

## 🛠️ Development

### Project Structure
```
Collectors/
├── ComicBookCollector/
│   ├── ComicBook.cs           # Data model
│   ├── ComicBookContext.cs    # EF Core DbContext
│   ├── ComicVineService.cs    # API integration
│   ├── ArchiveCreator.cs      # CBZ creation
│   └── Form1.cs               # Main UI
├── MagazineCollector/
│   ├── Magazine.cs            # Data model
│   ├── MagazineContext.cs     # EF Core DbContext
│   ├── SmartImportService.cs  # Metadata extraction
│   ├── PdfViewerForm.cs       # PDF viewer
│   └── Form1.cs               # Main UI
└── DocumentManager/
    ├── Document.cs            # Data model
    ├── DocumentContext.cs     # EF Core DbContext
    ├── SmartImportService.cs  # Metadata extraction
    ├── UniversalViewerForm.cs # Universal viewer
    └── Form1.cs               # Main UI
```

### Building from Source

#### Requirements
- Visual Studio 2022 or later
- .NET 8 SDK
- Windows 10/11

#### Build Steps
```bash
# Clone the repository
git clone https://github.com/fredfeldman/Collectors.git
cd Collectors

# Restore dependencies
dotnet restore

# Build all projects
dotnet build

# Or build specific projects
dotnet build ComicBookCollector/ComicBookCollector.csproj
dotnet build MagazineCollector/MagazineCollector.csproj
dotnet build DocumentManager/DocumentManager.csproj
```

---

## 📚 Documentation

### Individual Project Documentation
- [Comic Book Collector README](ComicBookCollector/README.md)
- [Magazine Collector README](MagazineCollector/README.md)
- [Document Manager README](DocumentManager/README.md)

### Feature-Specific Documentation

#### Document Manager
- [Smart Import Feature](DocumentManager/SMART_IMPORT_FEATURE.md)
- [Smart Import Quick Start](DocumentManager/SMART_IMPORT_QUICKSTART.md)
- [Folder Management Feature](DocumentManager/FOLDER_MANAGEMENT_FEATURE.md)
- [Folder Browser Feature](DocumentManager/FOLDER_BROWSER_FEATURE.md)

#### Magazine Collector
- [Smart Import Feature](MagazineCollector/SMART_IMPORT_FEATURE.md)
- [Smart Import Quick Start](MagazineCollector/SMART_IMPORT_QUICKSTART.md)

---

## 🤝 Contributing

Contributions are welcome! Please feel free to submit issues, fork the repository, and create pull requests.

### Development Guidelines
1. Follow the existing code style and patterns
2. Maintain consistency across all three applications
3. Test your changes thoroughly
4. Update documentation when adding new features
5. Ensure backward compatibility with existing databases

---

## 📝 License

This project is licensed under the MIT License - see individual project files for details.

---

## 🙏 Acknowledgments

### Third-Party Libraries
- **Entity Framework Core** - Microsoft's ORM for .NET
- **SQLite** - Lightweight database engine
- **SharpCompress** - Archive file handling (Comic Book Collector)
- **SkiaSharp** - Cross-platform 2D graphics (Comic Book Collector)
- **Docnet.Core** - PDF rendering library (Magazine & Document Manager)
- **Comic Vine API** - Comic book metadata (Comic Book Collector)

---

## 📧 Contact & Support

- **Repository**: [https://github.com/fredfeldman/Collectors](https://github.com/fredfeldman/Collectors)
- **Issues**: Report bugs or request features on GitHub Issues

---

## 🗺️ Roadmap

### Planned Features
- Cloud synchronization across devices
- Mobile companion apps
- Advanced reporting and statistics
- Export functionality (CSV, Excel)
- Backup and restore capabilities
- Tag-based organization
- Reading progress tracking
- Custom metadata fields
- Theme customization

---

**Built with ❤️ using .NET 8 and Windows Forms**
