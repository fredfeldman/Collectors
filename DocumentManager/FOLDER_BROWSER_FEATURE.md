# Folder Browser Feature - DocumentManager

## Overview
The Folder Browser provides a dual-pane file explorer for your document library, allowing you to browse the folder structure and view detailed file information. This complements the document card view with a traditional file management interface.

## Features

### Two-Tab Interface

#### 1. **Documents Tab** (Default View)
- Traditional card-based document view
- Thumbnails and metadata
- Filtering and search capabilities
- Quick visual browsing

#### 2. **Folders Tab** (New)
- **Left Pane**: TreeView showing folder hierarchy
- **Right Pane**: ListView with detailed file information
- File explorer-style navigation
- Quick file access

## Using the Folder Browser

### Accessing Folder View
1. Open DocumentManager
2. Click the **"Folders"** tab at the top of the window
3. The folder tree appears on the left, details on the right

### Navigating Folders

#### TreeView (Left Pane)
- **Root Node**: Shows your library folder name
- **Expand/Collapse**: Click the arrow icons to show/hide subfolders
- **Select Folder**: Click any folder to view its contents
- **Lazy Loading**: Subfolders load on-demand when expanded
- **Item Count**: Selected folders show item count in parentheses

#### Detail View (Right Pane)
Shows all items in the selected folder with columns:
- **Name**: File or folder name
- **Type**: Document type or "Folder"
- **Size**: File size (formatted: B, KB, MB, GB)
- **Modified**: Last modification date/time
- **Path**: Full path to the item

### Interacting with Files

#### Double-Click Actions
- **Folders**: Navigates to that folder in the tree
- **Files**: Opens the file
  - Internal viewer for PDF, Text, Images
  - Default application for Office documents

#### File Type Color Coding
Files are color-coded by type:
- 🔴 **Red**: PDF documents
- 🔵 **Blue**: Word documents
- 🟢 **Green**: Excel spreadsheets
- 🟠 **Orange**: PowerPoint presentations
- 🟣 **Purple**: Images
- ⚫ **Gray**: Text files and others

### Navigation Features

#### Automatic Tree Navigation
- Double-click a folder in the detail view
- Tree automatically expands and selects that folder
- Seamless navigation between panes

#### Quick File Opening
- Double-click any supported file
- PDF, Text, Images: Open in internal viewer
- Office files: Open in default application

## Layout Details

### Split Container
- **Draggable Splitter**: Adjust pane sizes by dragging the divider
- **Default Split**: 400 pixels for tree, remainder for details
- **Resizable**: Customizable to your preferences

### TreeView Features
- **Hierarchical Display**: Shows full folder structure
- **Dynamic Loading**: Subfolders load on demand
- **Visual Feedback**: Shows (item count) for selected folders
- **Error Handling**: Displays errors for inaccessible folders

### ListView Features
- **Details View**: Multi-column layout
- **Full Row Select**: Click anywhere on row to select
- **Grid Lines**: Clear visual separation
- **Sortable**: Click column headers to sort (future enhancement)

## Use Cases

### 1. Browse Organized Library
Perfect when you have folders organized by:
- Projects
- Categories
- Clients
- Years
- Departments

### 2. Quick File Access
- No need to add files to database first
- Browse imported files immediately
- Navigate familiar folder structure

### 3. File Management
- See what's in each folder
- Identify files not yet in database
- Verify Smart Import results
- Check file organization

### 4. Traditional File Navigation
- For users who prefer folder structure
- Complements card-based document view
- Best of both worlds

## Integration with Other Features

### Smart Import
After using Smart Import:
1. Switch to **Folders** tab
2. Navigate to imported location
3. Verify files are in correct folders
4. Open files to preview

### Scan Documents
1. Browse folders to find documents
2. Return to **Documents** tab
3. Click **Scan Documents**
4. Files now appear with metadata

### Library Folder
- Must be configured in Preferences
- Tree shows "(No library folder configured)" if not set
- Click File → Preferences to configure

## Tips and Tricks

### 💡 Efficient Navigation
1. Keep commonly-used folders expanded
2. Use double-click for quick navigation
3. Resize panes to see more of what you need

### 💡 File Organization
1. Use Folders tab to verify structure
2. Check Smart Import results
3. Identify files needing database entry

### 💡 Quick Access
1. Double-click to open files
2. No need to search in database
3. Direct file system access

### 💡 Dual View Workflow
1. Browse folders to find files
2. Switch to Documents tab for rich view
3. Use filters and search as needed

## Keyboard Shortcuts

### TreeView
- **Arrow Keys**: Navigate folders
- **Enter**: Expand/collapse selected folder
- **+**: Expand selected node
- **-**: Collapse selected node

### ListView
- **Arrow Keys**: Navigate items
- **Enter**: Open selected item
- **Home**: Go to first item
- **End**: Go to last item

## Technical Details

### Folder Loading
- **Root Load**: Shows library folder on tab switch
- **Lazy Load**: Subfolders load when parent expands
- **On-Demand**: Details load when folder selected
- **Caching**: Tree structure cached for performance

### Error Handling
- **Access Denied**: Shows in red, logs error
- **Invalid Paths**: Displays user-friendly message
- **Missing Folders**: Shows "Folder not found"
- **Load Failures**: Continues with available data

### Performance
- **Lazy Loading**: Only loads visible data
- **Event Throttling**: Efficient event handling
- **Memory Management**: Minimal resource usage
- **Large Directories**: Handles hundreds of files

## Limitations

### Current Version
- No file operations (copy, move, delete)
- No drag-and-drop
- No right-click context menu
- Column sorting not implemented
- No multi-select

### Planned Enhancements
- File operations (copy, move, delete)
- Context menu for common actions
- Drag-and-drop support
- Column sorting
- Multi-select operations
- Search within folder
- Filter by file type

## Troubleshooting

### "No library folder configured"
**Solution**: Go to File → Preferences and set library folder

### Folders not showing
**Solution**: 
- Check library folder exists
- Verify you have read permissions
- Check path in Preferences

### Details not loading
**Solution**:
- Ensure folder is selected in tree
- Check for access permissions
- Look for error messages in detail pane

### Can't open files
**Solution**:
- Verify file exists at shown path
- Check file type is supported
- Ensure default application is installed (for Office files)

### Tree not expanding
**Solution**:
- Click the arrow icon (not just the folder name)
- Check if folder contains subfolders
- Look for error messages

## Comparison with Documents View

| Feature | Documents Tab | Folders Tab |
|---------|---------------|-------------|
| **Display** | Card-based with thumbnails | List-based with details |
| **Organization** | Database-driven | File system-driven |
| **Filtering** | By category, year | By folder structure |
| **Search** | Metadata search | Navigate to folder |
| **Best For** | Quick browsing, visual | Organized libraries |
| **File Access** | Must be in database | Direct file system |

## Best Practices

### 1. Use Both Tabs
- **Folders**: Browse and navigate
- **Documents**: Rich metadata view
- Switch as needed

### 2. Organize Before Import
- Structure folders logically
- Use Smart Import to preserve structure
- Browse results in Folders tab

### 3. Verify Organization
- After Smart Import, check Folders tab
- Ensure files are where expected
- Open files to verify

### 4. Regular Maintenance
- Periodically browse Folders tab
- Identify files not in database
- Check for misplaced files

## Integration Points

### With Smart Import
1. Import files to library
2. Switch to Folders tab
3. Verify import results
4. Navigate to check organization

### With Preferences
1. Set library folder in Preferences
2. Folders tab shows that structure
3. Change folder updates tree automatically

### With Document Scanning
1. Browse folders to find files
2. Note which need database entry
3. Use Scan Documents to add them

## Summary

The Folder Browser adds a traditional file explorer interface to DocumentManager:

✓ **Dual-pane layout**: Tree + Details  
✓ **Full folder structure**: Navigate your library  
✓ **Detailed file info**: Size, type, date, path  
✓ **Quick file access**: Double-click to open  
✓ **Color-coded types**: Visual file type identification  
✓ **Complements card view**: Use both as needed  
✓ **Direct file system access**: No database required  
✓ **Lazy loading**: Efficient for large libraries  

Perfect for users who:
- Prefer folder-based organization
- Want traditional file navigation
- Need to verify file locations
- Want both card and list views
- Have well-organized folder structures

Switch between **Documents** and **Folders** tabs anytime to get the view you need!
