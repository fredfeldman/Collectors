using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace MagazineCollector
{
    public static class PdfThumbnailExtractor
    {
        public static string? ExtractCoverImage(string pdfPath, string thumbnailCachePath, int coverPageIndex = 1, int maxWidth = 400, int maxHeight = 600)
        {
            if (!File.Exists(pdfPath))
            {
                DebugLogger.Log($"PDF file not found: {pdfPath}");
                return null;
            }

            try
            {
                Directory.CreateDirectory(thumbnailCachePath);

                string pdfFileName = Path.GetFileNameWithoutExtension(pdfPath);
                string thumbnailFileName = $"{pdfFileName}_{DateTime.Now:yyyyMMddHHmmss}.jpg";
                string thumbnailPath = Path.Combine(thumbnailCachePath, thumbnailFileName);

                using var docReader = PdfRendering.OpenDocument(pdfPath);

                int pageCount = docReader.GetPageCount();
                if (pageCount == 0)
                {
                    DebugLogger.Log($"PDF has no pages: {pdfPath}");
                    return null;
                }

                // Convert 1-based page index to 0-based and validate
                int pageIndex = coverPageIndex - 1;
                if (pageIndex < 0 || pageIndex >= pageCount)
                {
                    DebugLogger.Log($"Invalid cover page index {coverPageIndex} for PDF with {pageCount} pages. Using page 1.");
                    pageIndex = 0;
                }

                BitmapSource page = PdfRendering.RenderPage(docReader, pageIndex);

                // Only scale down, preserving aspect ratio
                double ratio = Math.Min((double)maxWidth / page.PixelWidth, (double)maxHeight / page.PixelHeight);
                BitmapSource thumbnail = ratio < 1.0
                    ? new TransformedBitmap(page, new ScaleTransform(ratio, ratio))
                    : page;

                var encoder = new JpegBitmapEncoder { QualityLevel = 90 };
                encoder.Frames.Add(BitmapFrame.Create(thumbnail));
                using (var stream = File.Create(thumbnailPath))
                {
                    encoder.Save(stream);
                }

                DebugLogger.Log($"Successfully extracted cover from: {pdfPath} to {thumbnailPath}");
                return thumbnailPath;
            }
            catch (Exception ex)
            {
                DebugLogger.LogException($"Error extracting cover from PDF: {pdfPath}", ex);
                return null;
            }
        }

        public static bool CanExtractCover(string pdfPath)
        {
            if (!File.Exists(pdfPath))
                return false;

            try
            {
                using var docReader = PdfRendering.OpenDocument(pdfPath);
                return docReader.GetPageCount() > 0;
            }
            catch
            {
                return false;
            }
        }

        public static void CleanupOldThumbnails(string thumbnailCachePath, int daysToKeep = 30)
        {
            try
            {
                if (!Directory.Exists(thumbnailCachePath))
                    return;

                var cutoffDate = DateTime.Now.AddDays(-daysToKeep);
                int deletedCount = 0;

                foreach (var file in Directory.GetFiles(thumbnailCachePath, "*.jpg"))
                {
                    if (new FileInfo(file).LastAccessTime < cutoffDate)
                    {
                        try
                        {
                            File.Delete(file);
                            deletedCount++;
                        }
                        catch
                        {
                            // Skip files that can't be deleted
                        }
                    }
                }

                if (deletedCount > 0)
                {
                    DebugLogger.Log($"Cleaned up {deletedCount} old thumbnail(s)");
                }
            }
            catch (Exception ex)
            {
                DebugLogger.LogException("Error cleaning up old thumbnails", ex);
            }
        }
    }
}
