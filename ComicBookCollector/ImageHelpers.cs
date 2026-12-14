using System.Drawing.Imaging;
using SkiaSharp;

namespace ComicBookCollector
{
    /// <summary>
    /// Shared, thread-safe image helpers. Every Image returned here owns its pixels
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
        /// Copies an SKBitmap into a new GDI+ bitmap without an intermediate managed buffer.
        /// Skia draws straight into the locked GDI+ pixels, which also handles stride and color type.
        /// </summary>
        public static Bitmap ToGdiBitmap(SKBitmap source)
        {
            var bitmap = new Bitmap(source.Width, source.Height, PixelFormat.Format32bppPArgb);
            var data = bitmap.LockBits(new Rectangle(0, 0, bitmap.Width, bitmap.Height), ImageLockMode.WriteOnly, bitmap.PixelFormat);
            try
            {
                var info = new SKImageInfo(source.Width, source.Height, SKColorType.Bgra8888, SKAlphaType.Premul);
                using var target = new SKBitmap();
                target.InstallPixels(info, data.Scan0, data.Stride);
                using var canvas = new SKCanvas(target);
                canvas.Clear(SKColors.Transparent);
                canvas.DrawBitmap(source, 0, 0);
                canvas.Flush();
            }
            finally
            {
                bitmap.UnlockBits(data);
            }
            return bitmap;
        }

        /// <summary>
        /// Decodes encoded image bytes into a self-contained, fully decoded GDI+ image.
        /// </summary>
        public static Image? DecodeToImage(byte[] bytes, string fileNameHint)
        {
            if (bytes.Length == 0)
                return null;

            if (IsWebP(fileNameHint))
            {
                using var skBitmap = SKBitmap.Decode(bytes);
                return skBitmap == null ? null : ToGdiBitmap(skBitmap);
            }

            using var ms = new MemoryStream(bytes, writable: false);
            using var temp = Image.FromStream(ms, useEmbeddedColorManagement: false, validateImageData: false);
            if (temp.Width <= 0 || temp.Height <= 0)
                return null;
            // Copying forces the decode now (GDI+ decodes lazily) and detaches the image from the stream.
            return new Bitmap(temp);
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
