# Category Manager - Quick Reference

## Access
**Tools** → **Category Manager...**

## Main Actions

### Create New Category
1. Click **➕ New**
2. Enter name and details
3. Choose color (optional)
4. Click **💾 Save**

### Edit Category
1. Select from list
2. Click **✏️ Edit**
3. Modify fields
4. Click **💾 Save**

### Delete Category
1. Select category
2. Click **🗑️ Delete**
3. Confirm action

### Reorder Categories
- Select category
- Click **↑ Move Up** or **↓ Move Down**

### Import Defaults
- Click **📥 Import Defaults**
- 27 default categories added

## Category Properties
- **Name**: Unique identifier (required)
- **Description**: Optional notes
- **Color**: Visual identifier
- **Sort Order**: Display position
- **Is Default**: System category flag

## Default Categories (27)
Product Manual, Technical Data, Screen Captures, Reference Documents, Presentations, Reports, Contracts, Invoices, Receipts, Legal Documents, Research Papers, Books & eBooks, Forms & Templates, Correspondence, Meeting Notes, Project Documents, Training Materials, Specifications, User Guides, Marketing Materials, Personal Documents, Financial Records, Medical Records, Travel Documents, Photos & Images, Archive, Uncategorized

## Safety Features
- ✅ Duplicate prevention
- ✅ Delete protection for defaults
- ✅ Usage warnings before deletion
- ✅ Auto-reassign to "Uncategorized"

## Database
- Categories stored in `Categories` table
- Indexed for performance
- Unique name constraint
- Sort order support

## Key Files
- `Category.cs` - Entity model
- `CategoryManagerForm.cs` - UI
- `CategoryInitializer.cs` - Database helper
- `DocumentContext.cs` - Database context

## Tips
- Keep names concise
- Use distinct colors
- Organize with sort order
- Document in descriptions
- Review regularly

## Troubleshooting
**Categories not showing**: Run "Import Defaults"  
**Cannot delete**: Check if default or in use  
**Duplicate error**: Names must be unique  
**Color issues**: Use "Choose Color" button
