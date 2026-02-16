# Multiple Libraries Architecture Diagram

## System Overview

```
┌─────────────────────────────────────────────────────────────────────┐
│                         Application Startup                          │
│                                                                       │
│  ┌───────────┐         ┌──────────────────┐       ┌──────────────┐ │
│  │ Program.cs│────────>│ LibraryManager   │──────>│ libraries.json│ │
│  │   Main()  │         │    .Load()       │       │  (disk file)  │ │
│  └───────────┘         └──────────────────┘       └──────────────┘ │
│        │                                                             │
│        ▼                                                             │
│  ┌───────────────────────────────────┐                              │
│  │  LibrarySelectionForm             │                              │
│  │  ┌─────────────────────────────┐  │                              │
│  │  │ □ My Comic Collection       │  │                              │
│  │  │ □ Marvel Library            │◄─┼────── List of Libraries     │
│  │  │ □ DC Universe               │  │                              │
│  │  │ □ Manga Collection          │  │                              │
│  │  └─────────────────────────────┘  │                              │
│  │  [Open] [New] [Rename] [Delete]   │                              │
│  └───────────────────────────────────┘                              │
│        │                                                             │
│        │ (User selects library)                                     │
│        ▼                                                             │
│  ┌───────────────────────────────────┐                              │
│  │ Form1(selectedLibrary)            │                              │
│  │ - Main Application Window         │                              │
│  └───────────────────────────────────┘                              │
└─────────────────────────────────────────────────────────────────────┘
```

## Library Storage Structure

```
📁 %LocalAppData%\ComicBookCollector\
│
├── 📄 libraries.json ─────────────────┐
│   {                                   │
│     "Libraries": [                    │  Master Configuration
│       {                               │  - List of all libraries
│         "Id": "abc123...",            │  - Library metadata
│         "Name": "My Comics",          │  - Paths and dates
│         "DatabasePath": "...",        │
│         "ThumbnailCachePath": "...",  │
│         "DefaultFolder": "...",       │
│         "CreatedDate": "...",         │
│         "LastAccessedDate": "..."    │
│       },                              │
│       ...                             │
│     ]                                 │
│   }                                   │
│                                       │
├── 📄 last-library.txt ───────────────┼─ ID of last opened library
│   "abc123..."                         │
│                                       │
├── 📁 Libraries\ ─────────────────────┘
│   │
│   ├── 📁 abc123-guid-1\ ───────────────┐
│   │   ├── 📄 comicbooks.db             │  Library 1
│   │   ├── 📄 settings.json             │  - Database
│   │   └── 📁 Thumbnails\               │  - Settings
│   │       ├── 🖼️ image1.jpg            │  - Thumbnail cache
│   │       ├── 🖼️ image2.jpg            │
│   │       └── ...                      │
│   │                                    │
│   ├── 📁 def456-guid-2\ ───────────────┼─ Library 2
│   │   ├── 📄 comicbooks.db             │  (same structure)
│   │   ├── 📄 settings.json             │
│   │   └── 📁 Thumbnails\               │
│   │                                    │
│   └── 📁 ghi789-guid-3\ ───────────────┼─ Library 3
│       ├── 📄 comicbooks.db             │  (same structure)
│       ├── 📄 settings.json             │
│       └── 📁 Thumbnails\               │
│                                        │
├── 📄 comicbooks.db ───────────────────┼─ Legacy/Default database
│                                        │  (backward compatibility)
└── 📁 Thumbnails\ ─────────────────────┘
```

## Class Relationships

```
┌─────────────────────────────────────────────────────────────────┐
│                        Class Hierarchy                           │
└─────────────────────────────────────────────────────────────────┘

┌──────────────────┐
│  LibraryConfig   │       Data model for a single library
├──────────────────┤
│ + Id             │       Properties:
│ + Name           │       - Unique identifier (GUID)
│ + DatabasePath   │       - Display name
│ + DefaultFolder  │       - File system paths
│ + CachePath      │       - Timestamps
│ + CreatedDate    │
│ + LastAccessed   │       Methods:
│                  │       - CreateNew()
│ - CreateNew()    │       - EnsureDirectoriesExist()
│ - EnsureDirs()   │
└──────────────────┘
         ▲
         │ Contains list of
         │
┌────────┴──────────┐
│  LibraryManager   │      Manages all libraries
├───────────────────┤
│ + Libraries       │      Properties:
│ + CurrentLibrary  │      - List of LibraryConfig
│                   │      - Currently active library
│ + Load()          │
│ + Save()          │      Methods:
│ + AddLibrary()    │      - Load/Save from/to disk
│ + RemoveLibrary() │      - CRUD operations
│ + RenameLibrary() │      - Statistics generation
│ + GetStats()      │      - Current library management
└───────────────────┘
         ▲
         │ Used by
         │
┌────────┴─────────────┐
│ LibrarySelectionForm │  UI for managing libraries
├──────────────────────┤
│ - _libraryManager    │  Fields:
│ + SelectedLibrary    │  - Reference to LibraryManager
│                      │  - Selected library result
│ + OnLoad()           │
│ + OnNew()            │  Event Handlers:
│ + OnRename()         │  - Button clicks
│ + OnDelete()         │  - List selection
│ + OnOpen()           │  - Double-click
└──────────────────────┘
         │
         │ Returns selected library to
         ▼
┌──────────────────┐
│     Form1        │       Main application window
├──────────────────┤
│ - _currentLib    │       Fields:
│ - _context       │       - Current library reference
│ - _settings      │       - Database context
│ - _diskCache     │       - Settings instance
│                  │       - Thumbnail cache
│ + Form1(lib)     │
│ + SwitchLib()    │       Methods:
└──────────────────┘       - Constructor with library
         │                 - Switch library handler
         │ Uses
         ▼
┌──────────────────┐
│ ComicBookContext │       EF Core database context
├──────────────────┤
│ - _databasePath  │       Fields:
│ + ComicBooks     │       - Path to SQLite database
│                  │       - DbSet of comics
│ + Context(path)  │
│ + OnConfiguring()│       Methods:
└──────────────────┘       - Constructor with path
         │                 - Configure SQLite connection
         │ Persists to
         ▼
    📄 comicbooks.db       SQLite database file
```

## Runtime Flow: Switching Libraries

```
┌─────────────────────────────────────────────────────────────────┐
│               Runtime Library Switch Sequence                    │
└─────────────────────────────────────────────────────────────────┘

User Action:
[File → Switch Library...]
         │
         ▼
┌─────────────────────────┐
│ switchLibrary_Click()   │
│ (in Form1)              │
└─────────────────────────┘
         │
         ├─1─> Load LibraryManager
         │     ┌──────────────────┐
         │     │ var mgr =        │
         │     │ LibraryManager   │
         │     │   .Load();       │
         │     └──────────────────┘
         │
         ├─2─> Show Selection Form
         │     ┌──────────────────┐
         │     │ var form = new   │
         │     │ LibrarySelection │
         │     │   Form(mgr);     │
         │     │ form.ShowDialog()│
         │     └──────────────────┘
         │
         ├─3─> Check if different library
         │     ┌──────────────────┐
         │     │ if (selected.Id  │
         │     │  != current.Id)  │
         │     └──────────────────┘
         │            │
         │            │ YES
         │            ▼
         ├─4─> Create new Form1 with new library
         │     ┌──────────────────┐
         │     │ var newForm =    │
         │     │ new Form1(       │
         │     │   selectedLib);  │
         │     │ newForm.Show();  │
         │     └──────────────────┘
         │            │
         │            ├───> Dispose old Form1
         │            │     ┌──────────────────┐
         │            │     │ this.Close();    │
         │            │     │ - Dispose images │
         │            │     │ - Close DB       │
         │            │     │ - Clean caches   │
         │            │     └──────────────────┘
         │            │
         │            └───> Initialize new Form1
         │                  ┌──────────────────┐
         │                  │ - Load DB        │
         │                  │ - Load settings  │
         │                  │ - Init cache     │
         │                  │ - Load comics    │
         │                  └──────────────────┘
         │
         └─> Done! User now in new library context
```

## Data Flow: Library Selection

```
┌─────────────────────────────────────────────────────────────────┐
│                   Data Flow Diagram                              │
└─────────────────────────────────────────────────────────────────┘

                    ┌───────────────┐
                    │  User Input   │
                    └───────┬───────┘
                            │
        ┌───────────────────┼───────────────────┐
        │                   │                   │
        ▼                   ▼                   ▼
   [Create New]        [Select]           [Delete]
        │                   │                   │
        ▼                   │                   ▼
┌──────────────┐           │           ┌──────────────┐
│ InputDialog  │           │           │ Confirm      │
│ Get name     │           │           │ Dialog       │
└──────┬───────┘           │           └──────┬───────┘
        │                   │                   │
        ▼                   │                   ▼
┌──────────────────────┐   │   ┌──────────────────────┐
│ LibraryManager       │   │   │ LibraryManager       │
│ .AddLibrary(name)    │   │   │ .RemoveLibrary(lib)  │
└──────┬───────────────┘   │   └──────┬───────────────┘
        │                   │           │
        ├───────────────────┼───────────┤
        │                   │           │
        ▼                   ▼           ▼
┌─────────────────────────────────────────┐
│     LibraryManager.Save()                │
│     └─> libraries.json                   │
└─────────────────┬───────────────────────┘
                  │
                  ▼
        ┌─────────────────────┐
        │ Refresh UI          │
        │ - Update list       │
        │ - Update stats      │
        │ - Select new item   │
        └─────────────────────┘
                  │
                  ▼
        User sees updated list
```

## Component Integration

```
┌─────────────────────────────────────────────────────────────────┐
│              Component Integration Map                           │
└─────────────────────────────────────────────────────────────────┘

Application Layer:
┌──────────────┐    ┌──────────────┐    ┌──────────────┐
│  Program.cs  │───>│    Form1     │───>│ Comic Reader │
│  (startup)   │    │  (main UI)   │    │ Comic Editor │
└──────────────┘    └──────────────┘    └──────────────┘
        │                   │
        │                   │ uses
        ▼                   ▼
┌──────────────────────────────────────┐
│       Library Management Layer        │
│  ┌──────────────┐  ┌───────────────┐│
│  │LibraryManager│  │LibraryConfig  ││
│  └──────────────┘  └───────────────┘│
│  ┌──────────────────────────────┐   │
│  │  LibrarySelectionForm        │   │
│  └──────────────────────────────┘   │
└───────────┬──────────────────────────┘
            │
            │ configures
            ▼
┌──────────────────────────────────────┐
│         Data Access Layer             │
│  ┌──────────────┐  ┌───────────────┐│
│  │AppSettings   │  │ComicBookContext│
│  └──────────────┘  └───────────────┘│
│  ┌──────────────────────────────┐   │
│  │  ThumbnailDiskCache          │   │
│  └──────────────────────────────┘   │
└───────────┬──────────────────────────┘
            │
            │ reads/writes
            ▼
┌──────────────────────────────────────┐
│        File System Layer              │
│  ┌──────────────┐  ┌───────────────┐│
│  │libraries.json│  │comicbooks.db  ││
│  └──────────────┘  └───────────────┘│
│  ┌──────────────┐  ┌───────────────┐│
│  │settings.json │  │Thumbnails\    ││
│  └──────────────┘  └───────────────┘│
└──────────────────────────────────────┘
```

## Use Case: Import Comics to Library

```
┌─────────────────────────────────────────────────────────────────┐
│          Use Case: Import Comics to Library                      │
└─────────────────────────────────────────────────────────────────┘

User starts with Library "Marvel Comics"
         │
         ▼
┌────────────────────────┐
│ Form1                  │
│ Title: "Comic Book     │
│  Collector - Marvel    │
│  Comics"               │
└────────────────────────┘
         │
         │ Click [Import CBR/CBZ]
         ▼
┌────────────────────────┐
│ Select folder with     │
│ comic files            │
└────────────────────────┘
         │
         ▼
┌────────────────────────┐
│ Import Process:        │
│ 1. Extract covers      │
│ 2. Calculate hashes    │
│ 3. Read metadata       │
│ 4. Save to DB ─────────┼──> comicbooks.db (Marvel)
│ 5. Cache thumbnails ───┼──> Thumbnails\ (Marvel)
└────────────────────────┘
         │
         ▼
┌────────────────────────┐
│ Comics appear in       │
│ Marvel Comics library  │
│ (isolated from other   │
│  libraries)            │
└────────────────────────┘
```

## Legend

```
Symbols Used:
─────────────

│  Vertical line (flow continues down)
├  T-junction (splits)
└  Corner (end of branch)
▼  Arrow down (action/flow)
►  Arrow right (action/flow)
┌─┐ Box corners
📁 Folder
📄 File
🖼️ Image file
```

## Notes

- Each library is completely isolated in storage
- LibraryManager maintains the master list of all libraries
- Form1 is recreated when switching libraries for clean state
- All file paths are configurable per library
- Backward compatibility maintained with legacy structure
