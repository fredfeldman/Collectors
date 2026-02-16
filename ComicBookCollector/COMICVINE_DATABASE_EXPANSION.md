# ComicVine Database Expansion

## Overview
The database has been expanded to store comprehensive ComicVine metadata, and the MetadataForm has been redesigned with a tabbed interface to display both basic information and ComicVine data.

## Database Changes

### New Fields Added to ComicBook Entity

1. **IssueName** (string) - The specific name/title of the issue from ComicVine
2. **SeriesName** (string) - The series/volume name from ComicVine
3. **VolumeId** (int?) - The ComicVine Volume ID for reference
4. **Credits** (string) - JSON-serialized list of all person credits (writers, artists, colorists, etc.)
5. **CoverImageUrl** (string) - URL to the cover image on ComicVine

### Existing ComicVine Fields (Already Present)

- **ComicVineId** (int?) - The unique ComicVine issue ID
- **Description** (string) - Synopsis/description of the issue
- **Writer** (string) - Comma-separated list of writers
- **Artist** (string) - Comma-separated list of artists
- **CoverDate** (string) - Cover date from ComicVine

## MetadataForm Changes

### New Tabbed Interface

The MetadataForm has been redesigned with a TabControl containing two tabs:

#### 1. Basic Info Tab
Displays the original metadata fields:
- Title
- Issue Number
- Publisher
- Year
- Condition
- Purchase Price
- File Path
- Notes

#### 2. ComicVine Data Tab
Displays ComicVine-specific metadata:
- **ComicVine ID** - The unique identifier on ComicVine
- **Issue Name** - The specific issue title
- **Series Name** - The series/volume name
- **Cover Date** - Publication date
- **Writer** - Comma-separated writers
- **Artist** - Comma-separated artists
- **Description** - Synopsis (multiline with scrollbar)
- **Credits** - Full credits in JSON format (multiline with scrollbar)

### Form Size
The form has been expanded to accommodate the tabbed interface:
- **Width**: 802px (previously 684px)
- **Height**: 563px (previously 461px)

## Features

### Search ComicVine Button
When clicked, the button:
1. Checks if the ComicVine API key is configured
2. Searches ComicVine using the comic's title and issue number
3. Allows the user to select the correct match
4. Prompts the user to save the metadata to the database
5. If saved, updates all ComicVine fields in the database
6. Refreshes the form to display the newly saved data
7. Logs the retrieved data to the debug output

### Automatic Data Processing
When saving ComicVine data:
- **HTML Stripping** - Removes HTML tags from descriptions
- **HTML Decoding** - Decodes HTML entities (e.g., `&amp;` → `&`)
- **Writer Extraction** - Finds all credits with "writer" role
- **Artist Extraction** - Finds credits with "artist", "penciler", or "penciller" roles
- **Year Parsing** - Extracts year from cover date (YYYY-MM-DD format)
- **Credits Serialization** - Stores full credits list as JSON for future use

## Debug Logging

The following information is logged when ComicVine data is retrieved:
- Comic title and issue number
- ComicVine Issue ID
- Series name and publisher
- Start year and cover date
- First 5 credits (with total count)
- Truncated description (200 characters)
- Cover image URL

Additional log entry when data is saved to database.

## Usage Workflow

1. Open the Metadata form for any comic
2. Click the "Search ComicVine" button
3. The search form opens with pre-filled search query (title + issue number)
4. Select the correct match from search results
5. Confirm to save the metadata to the database
6. Switch to the "ComicVine Data" tab to view all retrieved information
7. Close the form

## Data Persistence

All ComicVine data is saved to the SQLite database in the `ComicBooks` table. The data persists across application restarts and is displayed whenever the Metadata form is opened for a comic that has ComicVine data associated with it.

## Technical Details

### Credits Storage Format
Credits are stored as JSON in the following format:
```json
[
  {
    "Id": 12345,
    "Name": "Stan Lee",
    "Role": "writer"
  },
  {
    "Id": 67890,
    "Name": "Steve Ditko",
    "Role": "artist"
  }
]
```

### Database Migration
The new fields are automatically created when the application runs with the updated `ComicBook` entity. Entity Framework Core will handle the schema changes.

## Future Enhancements

Potential future improvements:
1. Download and cache cover images from ComicVine
2. Display credits in a formatted grid instead of JSON
3. Add ability to manually edit ComicVine fields
4. Bulk import ComicVine data for multiple comics
5. Link to ComicVine website from the form
6. Show ComicVine data quality indicators
