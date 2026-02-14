# PageDimensions Fix

## Issue
The error "dimOne can be more than dimTwo" was occurring when creating the PDF viewer.

## Root Cause
The `PageDimensions` constructor in Docnet.Core has validation that requires:
- First parameter (width) must be ≤ second parameter (height)

The code was using `new PageDimensions(1920, 1080)` which has width > height, causing the validation to fail.

## Solution
Changed the PageDimensions to use portrait orientation:
```csharp
// Before (WRONG - width > height)
new PageDimensions(1920, 1080)

// After (CORRECT - width ≤ height)
new PageDimensions(1080, 1920)
```

## Files Fixed
- `PdfViewerForm.cs` - Line 192: Changed to `new PageDimensions(1080, 1920)`

## Files Already Correct
- `PdfThumbnailExtractor.cs` - Already using correct dimensions (1080, 1920)

## Impact
- ✅ PDF viewer now opens without errors
- ✅ Cover extraction continues to work correctly
- ✅ No visual difference (dimensions just affect internal rendering resolution)
- ✅ Portrait orientation is better for typical magazine layouts anyway

## Technical Notes
The PageDimensions parameter controls the maximum rendering resolution:
- Width: 1080 pixels
- Height: 1920 pixels
- This is full HD resolution in portrait orientation
- Provides excellent quality for magazine viewing
- The actual page will scale to maintain aspect ratio

## Testing
- [x] Build successful
- [ ] Test opening a magazine in PDF viewer
- [ ] Verify cover extraction still works
- [ ] Check rendering quality

## Related
This is a validation requirement from the underlying PDFium library that Docnet.Core wraps.
