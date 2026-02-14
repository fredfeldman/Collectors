using Docnet.Core;
using Docnet.Core.Models;
using System.Drawing.Imaging;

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
                // Ensure cache directory exists
                Directory.CreateDirectory(thumbnailCachePath);

                // Generate a unique filename for the thumbnail
                string pdfFileName = Path.GetFileNameWithoutExtension(pdfPath);
                string thumbnailFileName = $"{pdfFileName}_{DateTime.Now:yyyyMMddHHmmss}.jpg";
                string thumbnailPath = Path.Combine(thumbnailCachePath, thumbnailFileName);

                // Open the PDF document using Docnet.Core
                using (var library = DocLib.Instance)
                using (var docReader = library.GetDocReader(pdfPath, new PageDimensions(1080, 1920)))
                {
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

                    // Get the specified cover page
                    using (var pageReader = docReader.GetPageReader(pageIndex))
                    {
                        // Render the page - GetImage without parameters will use defaults
                        var rawBytes = pageReader.GetImage();
                        int width = pageReader.GetPageWidth();
                        int height = pageReader.GetPageHeight();

                        // Create bitmap from raw bytes
                        using (var bitmap = new Bitmap(width, height, System.Drawing.Imaging.PixelFormat.Format32bppArgb))
                        {
                            var bitmapData = bitmap.LockBits(
                                new Rectangle(0, 0, width, height),
                                ImageLockMode.WriteOnly,
                                bitmap.PixelFormat);

                            try
                            {
                                System.Runtime.InteropServices.Marshal.Copy(rawBytes, 0, bitmapData.Scan0, rawBytes.Length);
                            }
                            finally
                            {
                                bitmap.UnlockBits(bitmapData);
                            }

                            // Calculate scaled dimensions while maintaining aspect ratio
                            int newWidth = width;
                            int newHeight = height;

                            double widthRatio = (double)maxWidth / width;
                            double heightRatio = (double)maxHeight / height;
                            double ratio = Math.Min(widthRatio, heightRatio);

                            if (ratio < 1.0) // Only scale down if image is larger than max dimensions
                            {
                                newWidth = (int)(width * ratio);
                                newHeight = (int)(height * ratio);
                            }

                            // Create the thumbnail
                            using (var thumbnail = new Bitmap(newWidth, newHeight))
                            {
                                using (var graphics = Graphics.FromImage(thumbnail))
                                {
                                    graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                                    graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                                    graphics.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
                                    graphics.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;

                                    graphics.DrawImage(bitmap, 0, 0, newWidth, newHeight);
                                }

                                // Save as JPEG with good quality
                                var encoderParameters = new EncoderParameters(1);
                                encoderParameters.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 90L);
                                var jpegCodec = ImageCodecInfo.GetImageEncoders().First(c => c.FormatID == ImageFormat.Jpeg.Guid);

                                thumbnail.Save(thumbnailPath, jpegCodec, encoderParameters);
                            }
                        }
                    }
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
                using (var library = DocLib.Instance)
                using (var docReader = library.GetDocReader(pdfPath, new PageDimensions(1080, 1920)))
                {
                    return docReader.GetPageCount() > 0;
                }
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
                var files = Directory.GetFiles(thumbnailCachePath, "*.jpg");

                int deletedCount = 0;
                foreach (var file in files)
                {
                    var fileInfo = new FileInfo(file);
                    if (fileInfo.LastAccessTime < cutoffDate)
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
