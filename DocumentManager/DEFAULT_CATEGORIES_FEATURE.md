# Default Categories Feature

## Overview

DocumentManager now includes a comprehensive set of default categories to help you organize your documents right from the start. No need to manually type common categories - just select from the dropdown!

## Available Default Categories

The following categories are available by default:

### Business & Professional
- **Product Manual** - User manuals and product documentation
- **Technical Data** - Technical specifications and data sheets
- **Presentations** - PowerPoint and presentation files
- **Reports** - Business reports and analytics
- **Contracts** - Legal contracts and agreements
- **Invoices** - Bills and invoices
- **Receipts** - Purchase receipts and proof of payment
- **Correspondence** - Business letters and emails
- **Meeting Notes** - Notes from meetings and conferences
- **Project Documents** - Project-related files and documentation

### Technical & Reference
- **Reference Documents** - General reference materials
- **Specifications** - Product and technical specifications
- **User Guides** - How-to guides and instructions
- **Training Materials** - Training documents and courses
- **Forms & Templates** - Reusable forms and templates

### Personal & Financial
- **Personal Documents** - General personal files
- **Financial Records** - Financial statements and records
- **Medical Records** - Health and medical documents
- **Travel Documents** - Travel itineraries, tickets, and passports

### Media & Creative
- **Screen Captures** - Screenshots and screen recordings
- **Photos & Images** - Image files and photographs
- **Marketing Materials** - Brochures, flyers, and marketing content

### Academic & Research
- **Research Papers** - Academic papers and research documents
- **Books & eBooks** - Digital books and eBooks

### Other
- **Legal Documents** - Legal forms and documents
- **Archive** - Archived or old documents
- **Uncategorized** - Documents without a specific category

## Features

### Smart ComboBox
- **Dropdown Selection** - Click to see all available categories
- **Auto-Complete** - Start typing and matching categories appear
- **Custom Entry** - Not limited to defaults - type your own category
- **Suggestions** - Auto-suggest as you type

### Benefits
1. **Consistency** - Standard categories across all documents
2. **Speed** - Quick selection from dropdown
3. **Flexibility** - Can still enter custom categories
4. **Organization** - Pre-defined structure for better organization

## Usage

### When Adding a Document

1. Click **"Add Document"**
2. In the **Category** field:
   - Click the dropdown arrow to see all categories
   - OR start typing to filter categories
   - OR type a custom category name
3. Select or enter your desired category
4. Fill in other fields and save

### When Editing a Document

1. Right-click a document and select **"Edit"**
2. The current category will be shown in the dropdown
3. You can:
   - Keep the existing category
   - Select a different category from the dropdown
   - Enter a new custom category

### Auto-Complete Feature

As you type in the category field:
- Matching categories will be suggested
- Press **Down Arrow** to see suggestions
- Press **Enter** to accept a suggestion
- Continue typing for a custom category

## Tips for Category Organization

### For Business Users
- Use **"Contracts"** for all legal agreements
- Use **"Invoices"** and **"Receipts"** for financial tracking
- Use **"Project Documents"** for project-specific files
- Use **"Meeting Notes"** for conference notes

### For Technical Users
- Use **"Technical Data"** for specifications
- Use **"Product Manual"** for user documentation
- Use **"Reference Documents"** for standards and guides
- Use **"Screen Captures"** for bug reports and tutorials

### For Personal Use
- Use **"Personal Documents"** for general files
- Use **"Financial Records"** for taxes and banking
- Use **"Medical Records"** for health documents
- Use **"Travel Documents"** for trips and vacations

### For Mixed Libraries
- Use **"Archive"** for old/deprecated documents
- Use **"Uncategorized"** as a temporary holding category
- Create custom categories as needed for specific projects

## Custom Categories

You are NOT limited to the default categories:

1. **Type Freely** - Just type any category name you want
2. **It Will Be Saved** - Your custom category will be remembered
3. **Appears in Filter** - Custom categories show up in the filter dropdown
4. **Reusable** - Once created, it's available for future documents

## Filter by Category

In the main window:
1. Use the **Category** dropdown in the filter panel
2. All categories (default + custom) appear in the list
3. Select a category to see only those documents
4. Click **"Show All"** to clear the filter

## Category Statistics

The filter dropdown shows:
- **(All Categories)** - Default option showing all documents
- All categories used in your library
- Both default and custom categories are listed
- Categories are sorted alphabetically

## Best Practices

1. **Be Consistent** - Use the same category name for similar documents
2. **Use Defaults First** - Check if a default category fits before creating custom ones
3. **Avoid Over-Categorizing** - Don't create too many categories
4. **Combine with Tags** - Use categories for broad organization, tags for specifics
5. **Review Periodically** - Clean up unused custom categories occasionally

## Examples

### Example 1: Product Documentation
```
Category: Product Manual
Tags: v2.0, api, reference
```

### Example 2: Screenshots for Bug Report
```
Category: Screen Captures
Tags: bug-123, ui-issue, login-page
```

### Example 3: Business Contract
```
Category: Contracts
Tags: 2024, vendor-abc, active
```

### Example 4: Technical Specification
```
Category: Technical Data
Tags: hardware, specifications, server
```

### Example 5: Personal Tax Document
```
Category: Financial Records
Tags: 2024, tax-return, w2
```

## Implementation Details

### DefaultCategories Class
- Provides all default categories as a static array
- `GetAll()` - Returns all 27 default categories
- `GetCommon()` - Returns 8 most commonly used categories
- `IsDefaultCategory()` - Checks if a category is a default one

### Integration
- ComboBox with DropDown style
- Auto-complete enabled for faster selection
- Supports custom text entry
- All defaults pre-loaded on form initialization

## Future Enhancements

Potential improvements:
- Category icons or colors
- Most-used categories at the top
- Category templates with suggested tags
- Bulk category assignment
- Category hierarchy (parent/child categories)
- Import/export category lists

## Migration Note

Existing documents retain their categories:
- Custom categories from before are preserved
- No need to recategorize existing documents
- Default categories are simply available for new documents
- Your existing category filters continue to work
