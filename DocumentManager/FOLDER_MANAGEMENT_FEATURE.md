# Folder Management Features

## Overview
Enhanced the Folders tab with right-click menu options and drag-and-drop import functionality for better folder and document management.

## Features

### 1. Right-Click Context Menu
Access folder management operations by right-clicking on any folder in the tree view.

#### Add Folder
- **Purpose**: Create a new subfolder within the selected folder
- **How to Use**:
  1. Right-click on a folder in the tree view
  2. Select "Add Folder" from the context menu
  3. Enter the name for the new folder in the dialog
  4. Click OK to create the folder

- **Validation**: 
  - Prevents invalid characters in folder names
  - Checks for duplicate folder names
  - Validates parent folder exists

#### Delete Folder
- **Purpose**: Remove empty folders from the library structure
- **How to Use**:
  1. Right-click on a folder in the tree view
  2. Select "Delete Folder" from the context menu
  3. Confirm the deletion when prompted

- **Safety Features**:
  - Only allows deletion of **empty folders**
  - Prevents deletion of the root library folder
  - Requires confirmation before deletion
  - Shows clear error messages if folder contains files or subfolders

### 2. Drag-and-Drop Import
Import documents directly into specific folders by dragging files from Windows Explorer.

#### How to Use
1. Open the Folders tab
2. In Windows Explorer, select one or more files or folders
3. Drag them onto a folder in the DocumentManager tree view
4. The folder will be highlighted when hovering over it
5. Release the mouse button to drop the files

#### Import Options
When files are dropped, you'll be presented with several options:

1. **Copy Files**:
   - **Yes**: Files will be copied to the target folder in your library
   - **No**: Files will be imported to the database but remain in their original location
   - **Cancel**: Abort the import operation

2. **Extract Thumbnails**:
   - **Yes**: Automatically generate preview thumbnails for documents
   - **No**: Import without thumbnails (faster)
   - **Cancel**: Abort the import operation

#### Supported Features
- Import individual files
- Import entire folders (recursively scans for supported files)
- Automatically handles duplicate file names by appending numbers
- Filters out unsupported file types
- Updates database and refreshes views automatically
- Shows summary of import results

#### Supported File Types
All file types supported by DocumentManager can be imported via drag-and-drop:
- PDF Documents (*.pdf)
- Text Files (*.txt, *.log, *.md, *.csv)
- Rich Text Files (*.rtf)
- Word Documents (*.doc, *.docx)
- Excel Spreadsheets (*.xls, *.xlsx)
- PowerPoint Presentations (*.ppt, *.pptx)
- Image Files (*.jpg, *.jpeg, *.png, *.gif, *.bmp, *.tif)

## Technical Implementation

### Context Menu
- Created `InitializeFolderContextMenu()` method to set up the context menu
- Added event handlers for Add Folder and Delete Folder operations
- Integrated with existing folder refresh logic

### Drag-and-Drop
- Enabled `AllowDrop` property on the TreeView
- Implemented three drag-and-drop event handlers:
  - `DragEnter`: Validates if dropped data is files
  - `DragOver`: Highlights target folder while dragging
  - `DragDrop`: Processes the dropped files
- Created `ImportFilesToFolder()` method to handle file copying and database import

### Key Methods
- `AddFolderMenuItem_Click`: Handles folder creation
- `DeleteFolderMenuItem_Click`: Handles folder deletion with validation
- `treeViewFolders_MouseDown`: Enables right-click selection
- `treeViewFolders_DragEnter`: Validates drag operation
- `treeViewFolders_DragOver`: Highlights target folder
- `treeViewFolders_DragDrop`: Processes dropped files
- `ImportFilesToFolder`: Imports files with optional copying and thumbnail extraction

## Benefits
1. **Improved Organization**: Easily create and organize folder structures
2. **Quick Import**: Import documents directly into specific folders
3. **Safety**: Prevents accidental deletion of folders with content
4. **Flexibility**: Choose whether to copy files or reference them in place
5. **Efficiency**: Import multiple files or entire folders at once
6. **User-Friendly**: Intuitive drag-and-drop interface familiar to Windows users
