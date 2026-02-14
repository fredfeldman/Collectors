# Quick Start Guide - Magazine Collector

## What's Different from Comic Book Collector?

This application is specifically designed for managing PDF magazines. Here are the key differences:

### Magazine-Specific Fields
1. **Month Field**: Magazines often have specific months (e.g., January 2024)
2. **Category**: Classify magazines by type (Technology, Fashion, Sports, Cooking, etc.)
3. **Editor**: Track the editor-in-chief or managing editor
4. **Page Count**: Record the number of pages
5. **Keywords**: Add searchable keywords for content (e.g., "iPhone review", "summer fashion")

### PDF Integration
- The app is optimized for PDF files (the standard format for digital magazines)
- Double-click any magazine to open it in your default PDF reader
- Import entire folders of PDF magazines at once

### Simplified Features
- Removed CBR/CBZ archive handling (comic-specific)
- Removed ComicVine API integration (comic-specific)
- Removed archive creation tools (comic-specific)
- Focused on PDF management and organization

## Quick Workflow

### 1. Import Your Magazine Collection
```
1. Click "Import PDFs"
2. Select your folder of PDF magazines
3. All PDFs are added to the database
```

### 2. Add Metadata
```
1. Click on a magazine's context menu (right-click)
2. Select "Edit"
3. Add:
   - Proper title and issue number
   - Publisher name
   - Publication date (year and month)
   - Category
   - Cover image (screenshot the first page or find online)
   - Any other relevant details
```

### 3. Organize and Browse
```
1. Use filters to find magazines:
   - By Publisher (e.g., Conde Nast, Time Inc.)
   - By Year (e.g., 2023, 2024)
   - By Category (e.g., Technology, Fashion)
   
2. Use search to find specific content:
   - Search by title (e.g., "Wired", "Vogue")
   - Search by keywords (e.g., "AI", "summer trends")

3. Switch views:
   - "All Magazines": See every issue
   - "Titles": Group by magazine title, then drill down
```

### 4. Read Your Magazines
```
1. Double-click any magazine thumbnail
2. Opens in your default PDF reader
3. Continue reading where you left off
```

## Best Practices

### Naming Conventions
- **Title**: Use official magazine name (e.g., "Wired", "National Geographic")
- **Publisher**: Use parent company (e.g., "Conde Nast", "National Geographic Partners")
- **Category**: Choose from common categories and stick to them:
  - Technology
  - Fashion
  - News & Politics
  - Science
  - Sports
  - Cooking & Food
  - Home & Garden
  - Business & Finance
  - Travel
  - Entertainment

### Cover Images
1. **Best**: Download official cover from magazine website
2. **Good**: Screenshot the first page of the PDF
3. **Quick**: Let it use a placeholder gray box

### File Organization
Keep your PDFs organized:
```
📁 Magazines/
  📁 Technology/
    📁 Wired/
      📄 Wired_2024_01.pdf
      📄 Wired_2024_02.pdf
  📁 Fashion/
    📁 Vogue/
      📄 Vogue_2024_01.pdf
```

## Pro Tips

1. **Bulk Import Then Bulk Edit**
   - Import all PDFs at once
   - Use selection mode + bulk edit to set publisher/category for multiple issues

2. **Use Keywords Effectively**
   - Add article topics as keywords
   - Example: For a tech magazine → "iPhone 15, AI, Tesla, ChatGPT"
   - Makes searching much more powerful

3. **Track Purchase Price**
   - Record what you paid for subscriptions
   - Useful for tax purposes or budgeting

4. **Backup Your Database**
   - Your database is at: `%LocalAppData%\MagazineCollector\magazines.db`
   - Copy this file regularly to OneDrive, Dropbox, etc.

5. **Thumbnail Zoom**
   - Use the zoom slider based on your screen size
   - 100% is good for 1080p monitors
   - 150%+ for 4K monitors

## Common Scenarios

### Scenario: "I have 1000 PDFs to import"
1. Import them all at once (Import PDFs button)
2. Say "Yes" to automatic cover extraction
3. Go get coffee - this will take 10-15 minutes
4. Group by title (View: Titles button)
5. Click on one magazine title group
6. Select all issues from that title
7. Bulk edit to set publisher, category, editor
8. Repeat for each title

### Scenario: "I imported before but covers are missing"
1. Go to Tools → Extract Missing Covers
2. Click "Yes" to confirm
3. Wait for extraction to complete
4. All magazines now have cover thumbnails

### Scenario: "I want to read all tech magazines from 2024"
1. Set Category filter to "Technology"
2. Set Year filter to "2024"
3. Browse and double-click to read

### Scenario: "Where did I read about AI regulation?"
1. Search for "AI regulation" in the search box
2. Results show all magazines with those keywords
3. Check the matches to find the article

### Scenario: "I need to find all Vogue issues"
1. Type "Vogue" in search box, or
2. Use View: Titles mode and find Vogue, or
3. Set Publisher filter to Vogue's publisher

## Support

For issues or questions:
1. Check the main README.md
2. Enable verbose logging in Preferences
3. Check debug.log in %LocalAppData%\MagazineCollector\

Enjoy organizing your magazine collection! 📚
