# Category Manager Feature

## Overview
The Category Manager is a comprehensive feature for DocumentManager that allows users to create, edit, and organize document categories. Categories are now stored in the database and provide a centralized way to manage document organization.

## Features

### Category Management
- **Create Categories**: Add new custom categories with names, descriptions, and colors
- **Edit Categories**: Modify existing category properties
- **Delete Categories**: Remove unused categories (with safety checks)
- **Reorder Categories**: Use Move Up/Down buttons to organize category display order
- **Color Coding**: Assign unique colors to categories for visual distinction
- **Import Defaults**: Quickly populate with 27 predefined category templates

### Category Properties
Each category has the following properties:
- **Name**: Unique identifier for the category
- **Description**: Optional detailed description
- **Color**: Visual color identifier (hex format)
- **Sort Order**: Determines display order in dropdowns and lists
- **Is Default**: Flag indicating system-provided categories
- **Date Created**: Timestamp of category creation

### Database Integration
- Categories are stored in a dedicated `Categories` table
- Foreign key relationships ensure data integrity
- Indexed for fast lookups and filtering
- Automatic migration from legacy string-based categories

## User Interface

### Accessing Category Manager
1. Open DocumentManager
2. Click **Tools** → **Category Manager...**

### Category Manager Window Layout

**Left Panel - Category List**
- Displays all categories in sort order
- Default categories marked with 📌 icon
- Click to select and view details
- Move Up/Down buttons for reordering

**Right Panel - Category Details**
- **Category Name**: Required field
- **Description**: Optional notes about the category
- **Color**: Visual preview with color picker
- **Sort Order**: Numeric ordering value
- **Is Default**: Checkbox for system categories

**Action Buttons**
- **➕ New**: Create a new category
- **✏️ Edit**: Enable editing for selected category
- **💾 Save**: Save changes (enabled when editing)
- **🗑️ Delete**: Remove category (with safeguards)
- **📥 Import Defaults**: Add all default categories
- **Close**: Exit the manager

### Category Usage in Documents

**Document Form**
- Category dropdown now populated from database
- Auto-complete enabled for quick entry
- New categories can be typed directly
- Categories appear in custom sort order

**Filter Panel**
- Category filter dropdown uses database categories
- Maintains sort order for consistency
- Automatically refreshes after category changes

## Default Categories

The system includes 27 predefined categories:

**Business & Professional**
- Product Manual
- Technical Data
- Presentations
- Reports
- Contracts
- Invoices
- Receipts
- Specifications
- User Guides
- Marketing Materials

**Personal & General**
- Reference Documents
- Screen Captures
- Forms & Templates
- Correspondence
- Meeting Notes
- Project Documents
- Training Materials
- Books & eBooks
- Personal Documents

**Specialized**
- Legal Documents
- Financial Records
- Medical Records
- Travel Documents
- Research Papers
- Photos & Images

**Organizational**
- Archive
- Uncategorized

## Safety Features

### Delete Protection
- Default categories cannot be deleted
- Shows warning if category is in use by documents
- Offers to reassign documents to "Uncategorized"
- Requires confirmation before deletion

### Duplicate Prevention
- Category names must be unique (case-insensitive)
- Validation prevents creating duplicate names
- Clear error messages guide users

### Data Integrity
- Categories table has unique name constraint
- Indexed for performance
- Transactions ensure atomic operations

## Technical Implementation

### Database Schema
```sql
CREATE TABLE Categories (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL UNIQUE,
    Description TEXT,
    Color TEXT,
    SortOrder INTEGER,
    IsDefault BOOLEAN,
    DateCreated DATETIME
);

CREATE UNIQUE INDEX IX_Categories_Name ON Categories(Name);
CREATE INDEX IX_Categories_SortOrder ON Categories(SortOrder);
```

### Key Components

**Category.cs**
- Entity model for categories
- Properties: Id, Name, Description, Color, SortOrder, IsDefault, DateCreated

**CategoryManagerForm.cs**
- Main UI for category management
- CRUD operations
- Sorting and organization
- Import/export functionality

**CategoryInitializer.cs**
- Database initialization
- Default category seeding
- Migration utilities
- Helper methods for category access

**DocumentContext.cs** (Updated)
- Added `DbSet<Category>` for categories table
- Index definitions for performance
- Migration support

## Usage Examples

### Creating a New Category
1. Open Category Manager (Tools → Category Manager)
2. Click "➕ New"
3. Enter category name (e.g., "Technical Specs")
4. Add optional description
5. Click "Choose Color" to pick a color
6. Set sort order (higher = later in list)
7. Click "💾 Save"

### Editing an Existing Category
1. Select category from list
2. Click "✏️ Edit"
3. Modify fields as needed
4. Click "💾 Save"

### Reordering Categories
1. Select a category
2. Click "↑ Move Up" or "↓ Move Down"
3. Changes save automatically

### Importing Default Categories
1. Click "📥 Import Defaults"
2. Confirm the import
3. Default categories are added (existing ones preserved)

### Deleting a Category
1. Select a non-default category
2. Click "🗑️ Delete"
3. If in use, confirm reassignment to "Uncategorized"
4. Confirm deletion

## Best Practices

### Naming Conventions
- Use clear, descriptive names
- Keep names concise (under 50 characters)
- Use title case for consistency
- Avoid special characters

### Color Coding
- Use distinct colors for main categories
- Group related categories with similar color shades
- Maintain contrast for readability
- Consider colorblind-friendly palettes

### Organization
- Use sort order to group related categories
- Place frequently-used categories near the top
- Keep "Uncategorized" at the bottom
- Use "Archive" for old/inactive documents

### Category Management
- Regularly review unused categories
- Merge similar categories when appropriate
- Document category purposes in descriptions
- Train users on category conventions

## Migration Notes

### From Legacy String-Based Categories
The system automatically handles migration:
1. On first launch, Categories table is created
2. Default categories are seeded if table is empty
3. Existing document categories are preserved
4. New documents use database categories
5. Filters and dropdowns transition seamlessly

### Backward Compatibility
- Legacy installations work without changes
- Documents retain string-based category field
- Category Manager is optional but recommended
- No data loss during transition

## Performance Considerations

### Database Optimization
- Category table has indexes on Name and SortOrder
- Queries are optimized for dropdown population
- Caching reduces database round-trips
- Bulk operations for imports

### UI Responsiveness
- Async loading of categories
- Debounced filter updates
- Minimal redraws during edits
- Efficient list box rendering

## Troubleshooting

### Categories Not Showing
- Check database connection
- Run "Import Defaults" to seed categories
- Verify Categories table exists
- Check debug log for errors

### Cannot Delete Category
- Ensure it's not a default category
- Check if documents are using it
- Reassign documents first if needed
- Contact support if issue persists

### Duplicate Category Error
- Category names must be unique
- Check for similar names (case-insensitive)
- Use Edit to modify existing category
- Consider merging similar categories

### Color Not Saving
- Ensure valid hex color format
- Use "Choose Color" button for safety
- Check for database write permissions
- Verify color preview updates

## Future Enhancements

### Planned Features
- Category icons/images
- Hierarchical categories (parent/child)
- Category-based access control
- Category usage statistics
- Export/import category definitions
- Category templates for specific industries
- Bulk category assignment
- Category merge wizard

### Integration Opportunities
- Smart Import category suggestions
- Auto-categorization based on file type
- AI-powered category recommendations
- Category-based folder mapping
- Category analytics dashboard

## API Reference

### CategoryInitializer Methods
```csharp
// Initialize categories with defaults if needed
CategoryInitializer.Initialize(DocumentContext context)

// Get all category names in sort order
List<string> GetCategoryNames(DocumentContext context)

// Get category by name
Category? GetCategoryByName(DocumentContext context, string name)
```

### Category Entity
```csharp
public class Category
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string Color { get; set; }
    public int SortOrder { get; set; }
    public bool IsDefault { get; set; }
    public DateTime DateCreated { get; set; }
}
```

## Support

For issues or questions:
1. Check the debug log (enable verbose logging in Preferences)
2. Review this documentation
3. Check for database file permissions
4. Contact support with error details

## Version History

### Version 1.0 (Current)
- Initial release of Category Manager
- 27 default categories
- CRUD operations
- Color coding
- Sort order management
- Database integration
- Safety features
- Import defaults functionality

---

**Note**: This feature requires .NET 8 and Entity Framework Core. Existing documents are not affected and will continue to work normally.
