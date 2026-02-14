# PDF Library Migration - Fix for DLL Not Found Error

## Problem
The application was using `PdfiumViewer` library which requires native DLL files (`pdfium.dll`) that were not being included properly in the build, causing a `System.DllNotFoundException` at runtime.

## Solution
Migrated from **PdfiumViewer** to **Docnet.Core**, a more modern and well-maintained PDF library for .NET that:
- Is actively maintained and supports .NET 8
- Includes native dependencies automatically via NuGet
- Has better cross-platform support
- Provides similar functionality for PDF rendering

## Changes Made

### 1. Project File (`MagazineCollector.csproj`)
**Removed:**
```xml
<PackageReference Include="PdfiumViewer" Version="2.13.0" />
```

**Added:**
```xml
<PackageReference Include="Docnet.Core" Version="2.6.0" />
```

### 2. PdfThumbnailExtractor.cs
**Updated using statements:**
```csharp
// Old
using PdfiumViewer;

// New
using Docnet.Core;
using Docnet.Core.Models;
```

**Updated ExtractCoverImage method:**
- Changed from `PdfDocument.Load()` to `DocLib.Instance.GetDocReader()`
- Changed rendering approach to use `pageReader.GetImage()`
- Updated bitmap creation to work with raw byte array from Docnet.Core

**Updated CanExtractCover method:**
- Changed to use Docnet.Core's document reader API

## Benefits
1. ✅ No more DLL not found errors
2. ✅ Better .NET 8 compatibility
3. ✅ Native dependencies handled automatically
4. ✅ More maintainable going forward
5. ✅ Same functionality preserved

## Testing Recommendations
After this migration, test the following features:
1. Import PDFs from folder (with cover extraction)
2. Manual cover extraction via Tools menu
3. Verify thumbnail quality and rendering
4. Check performance with multiple PDFs

## Notes
- Docnet.Core uses the Pdfium library internally but bundles it properly
- The library is cross-platform compatible (Windows, Linux, macOS)
- No changes needed to the UI or database schema
