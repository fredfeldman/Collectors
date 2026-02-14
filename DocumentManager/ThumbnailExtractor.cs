using Docnet.Core;
using Docnet.Core.Models;
using System.Drawing.Imaging;

namespace DocumentManager
{
    public static class ThumbnailExtractor
    {
        public static string? ExtractThumbnail(string filePath, string thumbnailCachePath, int coverPageIndex = 1, int maxWidth = 400, int maxHeight = 600)
        {
            if (!File.Exists(filePath))
            {
                DebugLogger.Log($"File not found: {filePath}");
                return null;
            }

            var fileType = FileTypeHelper.GetFileType(filePath);

            return fileType switch
            {
                DocumentFileType.PDF => ExtractPdfThumbnail(filePath, thumbnailCachePath, coverPageIndex, maxWidth, maxHeight),
                DocumentFileType.Image => CopyImageThumbnail(filePath, thumbnailCachePath, maxWidth, maxHeight),
                DocumentFileType.Text => CreateTextThumbnail(filePath, thumbnailCachePath, maxWidth, maxHeight),
                DocumentFileType.RichText => CreateRichTextThumbnail(filePath, thumbnailCachePath, maxWidth, maxHeight),
                _ => CreateDefaultThumbnail(fileType, thumbnailCachePath, maxWidth, maxHeight)
            };
        }

        private static string? ExtractPdfThumbnail(string pdfPath, string thumbnailCachePath, int coverPageIndex, int maxWidth, int maxHeight)
        {
            return PdfThumbnailExtractor.ExtractCoverImage(pdfPath, thumbnailCachePath, coverPageIndex, maxWidth, maxHeight);
        }

        private static string? CopyImageThumbnail(string imagePath, string thumbnailCachePath, int maxWidth, int maxHeight)
        {
            try
            {
                Directory.CreateDirectory(thumbnailCachePath);

                string fileName = Path.GetFileNameWithoutExtension(imagePath);
                string thumbnailFileName = $"{fileName}_{DateTime.Now:yyyyMMddHHmmss}.jpg";
                string thumbnailPath = Path.Combine(thumbnailCachePath, thumbnailFileName);

                using var originalImage = Image.FromFile(imagePath);
                
                double widthRatio = (double)maxWidth / originalImage.Width;
                double heightRatio = (double)maxHeight / originalImage.Height;
                double ratio = Math.Min(widthRatio, heightRatio);

                int newWidth = originalImage.Width;
                int newHeight = originalImage.Height;

                if (ratio < 1.0)
                {
                    newWidth = (int)(originalImage.Width * ratio);
                    newHeight = (int)(originalImage.Height * ratio);
                }

                using var thumbnail = new Bitmap(newWidth, newHeight);
                using (var graphics = Graphics.FromImage(thumbnail))
                {
                    graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                    graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                    graphics.DrawImage(originalImage, 0, 0, newWidth, newHeight);
                }

                var encoderParameters = new EncoderParameters(1);
                encoderParameters.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 90L);
                var jpegCodec = ImageCodecInfo.GetImageEncoders().First(c => c.FormatID == ImageFormat.Jpeg.Guid);

                thumbnail.Save(thumbnailPath, jpegCodec, encoderParameters);

                DebugLogger.Log($"Image thumbnail created: {thumbnailPath}");
                return thumbnailPath;
            }
            catch (Exception ex)
            {
                DebugLogger.LogException($"Failed to create image thumbnail from '{imagePath}'", ex);
                return null;
            }
        }

        private static string? CreateTextThumbnail(string textPath, string thumbnailCachePath, int maxWidth, int maxHeight)
        {
            try
            {
                Directory.CreateDirectory(thumbnailCachePath);

                string fileName = Path.GetFileNameWithoutExtension(textPath);
                string thumbnailFileName = $"{fileName}_{DateTime.Now:yyyyMMddHHmmss}.jpg";
                string thumbnailPath = Path.Combine(thumbnailCachePath, thumbnailFileName);

                // Read first 500 characters
                string content;
                using (var reader = new StreamReader(textPath))
                {
                    char[] buffer = new char[500];
                    int charsRead = reader.Read(buffer, 0, buffer.Length);
                    content = new string(buffer, 0, charsRead);
                }

                // Create thumbnail image with text preview
                using var thumbnail = new Bitmap(maxWidth, maxHeight);
                using (var graphics = Graphics.FromImage(thumbnail))
                {
                    graphics.Clear(Color.White);
                    
                    // Draw text icon background
                    using var iconBrush = new SolidBrush(Color.FromArgb(240, 240, 240));
                    graphics.FillRectangle(iconBrush, 0, 0, maxWidth, 60);
                    
                    // Draw file type label
                    using var titleFont = new Font("Segoe UI", 14, FontStyle.Bold);
                    using var titleBrush = new SolidBrush(Color.FromArgb(108, 117, 125));
                    graphics.DrawString("📝 TEXT", titleFont, titleBrush, 10, 20);
                    
                    // Draw text preview
                    using var textFont = new Font("Consolas", 8);
                    using var textBrush = new SolidBrush(Color.Black);
                    var textRect = new RectangleF(10, 70, maxWidth - 20, maxHeight - 80);
                    graphics.DrawString(content, textFont, textBrush, textRect);
                }

                var encoderParameters = new EncoderParameters(1);
                encoderParameters.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 90L);
                var jpegCodec = ImageCodecInfo.GetImageEncoders().First(c => c.FormatID == ImageFormat.Jpeg.Guid);

                thumbnail.Save(thumbnailPath, jpegCodec, encoderParameters);

                DebugLogger.Log($"Text thumbnail created: {thumbnailPath}");
                return thumbnailPath;
            }
            catch (Exception ex)
            {
                DebugLogger.LogException($"Failed to create text thumbnail from '{textPath}'", ex);
                return null;
            }
        }

        private static string? CreateRichTextThumbnail(string rtfPath, string thumbnailCachePath, int maxWidth, int maxHeight)
        {
            try
            {
                Directory.CreateDirectory(thumbnailCachePath);

                string fileName = Path.GetFileNameWithoutExtension(rtfPath);
                string thumbnailFileName = $"{fileName}_{DateTime.Now:yyyyMMddHHmmss}.jpg";
                string thumbnailPath = Path.Combine(thumbnailCachePath, thumbnailFileName);

                // Create thumbnail with RTF preview
                using var thumbnail = new Bitmap(maxWidth, maxHeight);
                using (var graphics = Graphics.FromImage(thumbnail))
                {
                    graphics.Clear(Color.White);
                    
                    using var iconBrush = new SolidBrush(Color.FromArgb(240, 240, 240));
                    graphics.FillRectangle(iconBrush, 0, 0, maxWidth, 60);
                    
                    using var titleFont = new Font("Segoe UI", 14, FontStyle.Bold);
                    using var titleBrush = new SolidBrush(Color.FromArgb(52, 58, 64));
                    graphics.DrawString("📋 RTF", titleFont, titleBrush, 10, 20);
                    
                    // Try to extract plain text from RTF
                    try
                    {
                        using var rtfBox = new RichTextBox();
                        rtfBox.LoadFile(rtfPath);
                        string text = rtfBox.Text;
                        if (text.Length > 500)
                            text = text.Substring(0, 500);
                        
                        using var textFont = new Font("Segoe UI", 9);
                        using var textBrush = new SolidBrush(Color.Black);
                        var textRect = new RectangleF(10, 70, maxWidth - 20, maxHeight - 80);
                        graphics.DrawString(text, textFont, textBrush, textRect);
                    }
                    catch
                    {
                        // If RTF parsing fails, just show the icon
                    }
                }

                var encoderParameters = new EncoderParameters(1);
                encoderParameters.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 90L);
                var jpegCodec = ImageCodecInfo.GetImageEncoders().First(c => c.FormatID == ImageFormat.Jpeg.Guid);

                thumbnail.Save(thumbnailPath, jpegCodec, encoderParameters);

                DebugLogger.Log($"RTF thumbnail created: {thumbnailPath}");
                return thumbnailPath;
            }
            catch (Exception ex)
            {
                DebugLogger.LogException($"Failed to create RTF thumbnail from '{rtfPath}'", ex);
                return null;
            }
        }

        private static string? CreateDefaultThumbnail(DocumentFileType fileType, string thumbnailCachePath, int maxWidth, int maxHeight)
        {
            try
            {
                Directory.CreateDirectory(thumbnailCachePath);

                string thumbnailFileName = $"{fileType}_{DateTime.Now:yyyyMMddHHmmss}.jpg";
                string thumbnailPath = Path.Combine(thumbnailCachePath, thumbnailFileName);

                using var thumbnail = new Bitmap(maxWidth, maxHeight);
                using (var graphics = Graphics.FromImage(thumbnail))
                {
                    var bgColor = FileTypeHelper.GetFileTypeColor(fileType);
                    graphics.Clear(Color.White);
                    
                    using var bgBrush = new SolidBrush(Color.FromArgb(30, bgColor));
                    graphics.FillRectangle(bgBrush, 0, 0, maxWidth, maxHeight);
                    
                    string icon = FileTypeHelper.GetFileTypeIcon(fileType);
                    string displayName = FileTypeHelper.GetFileTypeDisplayName(fileType);
                    
                    using var iconFont = new Font("Segoe UI", 48);
                    using var iconBrush = new SolidBrush(bgColor);
                    var iconSize = graphics.MeasureString(icon, iconFont);
                    graphics.DrawString(icon, iconFont, iconBrush, 
                        (maxWidth - iconSize.Width) / 2, (maxHeight - iconSize.Height) / 2 - 40);
                    
                    using var textFont = new Font("Segoe UI", 12, FontStyle.Bold);
                    using var textBrush = new SolidBrush(bgColor);
                    var textSize = graphics.MeasureString(displayName, textFont);
                    graphics.DrawString(displayName, textFont, textBrush,
                        (maxWidth - textSize.Width) / 2, (maxHeight / 2) + 40);
                }

                var encoderParameters = new EncoderParameters(1);
                encoderParameters.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 90L);
                var jpegCodec = ImageCodecInfo.GetImageEncoders().First(c => c.FormatID == ImageFormat.Jpeg.Guid);

                thumbnail.Save(thumbnailPath, jpegCodec, encoderParameters);

                DebugLogger.Log($"Default thumbnail created: {thumbnailPath}");
                return thumbnailPath;
            }
            catch (Exception ex)
            {
                DebugLogger.LogException($"Failed to create default thumbnail for {fileType}", ex);
                return null;
            }
        }

        public static int GetPageCount(string filePath)
        {
            var fileType = FileTypeHelper.GetFileType(filePath);

            if (fileType == DocumentFileType.PDF)
            {
                return PdfThumbnailExtractor.GetPageCount(filePath);
            }

            return 0;
        }
    }
}
