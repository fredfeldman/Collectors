using System.Windows.Media;
using System.Windows.Media.Imaging;
using SkiaSharp;

namespace ComicBookCollector
{
    /// <summary>
    /// Shared, thread-safe image helpers. Every bitmap returned here owns its pixels and is frozen
    /// (no dependency on a still-open stream), so it can be created on a worker thread
    /// and handed to the UI thread.
    /// </summary>
    internal static class ImageHelpers
    {
        private static readonly HashSet<string> ImageExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg", ".jpeg", ".png", ".bmp", ".gif", ".webp"
        };

        public static bool IsImageFile(string fileName) =>
            ImageExtensions.Contains(Path.GetExtension(fileName));

        public static bool IsWebP(string fileName) =>
            string.Equals(Path.GetExtension(fileName), ".webp", StringComparison.OrdinalIgnoreCase);

        /// <summary>
        /// Copies an SKBitmap into a new frozen WPF bitmap (premultiplied BGRA). Frozen bitmaps can be
        /// created on a worker thread and used on the UI thread.
        /// </summary>
        public static BitmapSource ToBitmapSource(SKBitmap source)
        {
            if (source.ColorType == SKColorType.Bgra8888 && source.AlphaType == SKAlphaType.Premul)
                return CreateFrozen(source);

            var info = new SKImageInfo(source.Width, source.Height, SKColorType.Bgra8888, SKAlphaType.Premul);
            using var converted = new SKBitmap(info);
            using (var canvas = new SKCanvas(converted))
            {
                canvas.Clear(SKColors.Transparent);
                canvas.DrawBitmap(source, 0, 0);
                canvas.Flush();
            }
            return CreateFrozen(converted);
        }

        private static BitmapSource CreateFrozen(SKBitmap bgra)
        {
            var bitmap = BitmapSource.Create(bgra.Width, bgra.Height, 96, 96, PixelFormats.Pbgra32, null,
                bgra.GetPixels(), bgra.RowBytes * bgra.Height, bgra.RowBytes);
            bitmap.Freeze();
            return bitmap;
        }

        /// <summary>
        /// Decodes encoded image bytes (JPEG, PNG, BMP, GIF, WebP) into a self-contained, frozen bitmap.
        /// </summary>
        public static BitmapSource? DecodeToBitmapSource(byte[] bytes)
        {
            if (bytes.Length == 0)
                return null;

            using var skBitmap = SKBitmap.Decode(bytes);
            if (skBitmap == null || skBitmap.Width <= 0 || skBitmap.Height <= 0)
                return null;
            return ToBitmapSource(skBitmap);
        }

        /// <summary>
        /// Decodes an image file into a frozen bitmap, or null if it cannot be read.
        /// </summary>
        public static BitmapSource? LoadBitmapSource(string path)
        {
            try
            {
                return File.Exists(path) ? DecodeToBitmapSource(File.ReadAllBytes(path)) : null;
            }
            catch (Exception ex)
            {
                DebugLogger.LogException($"Loading image {path}", ex);
                return null;
            }
        }

        /// <summary>
        /// Decodes an image file scaled to fit the box into a frozen bitmap, or null if it cannot be read.
        /// </summary>
        public static BitmapSource? LoadScaledBitmapSource(string path, int maxWidth, int maxHeight)
        {
            try
            {
                if (!File.Exists(path))
                    return null;
                using var scaled = DecodeScaledToFit(path, maxWidth, maxHeight);
                return scaled == null ? null : ToBitmapSource(scaled);
            }
            catch (Exception ex)
            {
                DebugLogger.LogException($"Loading image {path}", ex);
                return null;
            }
        }

        /// <summary>
        /// Reads the width and height of an encoded image without decoding its pixels.
        /// </summary>
        public static bool TryGetDimensions(Stream stream, out int width, out int height)
        {
            width = height = 0;
            using var codec = SKCodec.Create(stream);
            if (codec == null)
                return false;
            width = codec.Info.Width;
            height = codec.Info.Height;
            return true;
        }

        /// <summary>
        /// Decodes an image file scaled to fit within the target box (aspect preserved).
        /// Uses the codec's native downscaling (e.g. JPEG 1/2, 1/4, 1/8) so large covers
        /// are never fully decoded just to make a small thumbnail.
        /// </summary>
        public static SKBitmap? DecodeScaledToFit(string path, int targetWidth, int targetHeight)
        {
            using var codec = SKCodec.Create(path);
            if (codec == null)
                return null;

            var info = codec.Info;
            if (info.Width <= 0 || info.Height <= 0)
                return null;

            double ratio = Math.Min((double)targetWidth / info.Width, (double)targetHeight / info.Height);
            int newWidth = Math.Max(1, (int)(info.Width * ratio));
            int newHeight = Math.Max(1, (int)(info.Height * ratio));

            // Ask the codec for the smallest native size that is still >= the final size.
            var decodeSize = codec.GetScaledDimensions((float)Math.Min(1.0, ratio));
            if (decodeSize.Width < newWidth || decodeSize.Height < newHeight)
                decodeSize = new SKSizeI(info.Width, info.Height);

            var decodeInfo = new SKImageInfo(decodeSize.Width, decodeSize.Height, SKColorType.Bgra8888, SKAlphaType.Premul);
            using var decoded = new SKBitmap(decodeInfo);
            var result = codec.GetPixels(decodeInfo, decoded.GetPixels());
            if (result != SKCodecResult.Success && result != SKCodecResult.IncompleteInput)
            {
                // Some codecs do not support scaled decoding; fall back to a full decode.
                using var full = SKBitmap.Decode(path);
                if (full == null)
                    return null;
                return full.Resize(new SKImageInfo(newWidth, newHeight, SKColorType.Bgra8888, SKAlphaType.Premul), SKFilterQuality.High);
            }

            if (decoded.Width == newWidth && decoded.Height == newHeight)
                return decoded.Copy();

            return decoded.Resize(new SKImageInfo(newWidth, newHeight, SKColorType.Bgra8888, SKAlphaType.Premul), SKFilterQuality.High);
        }
    }
}
