using Docnet.Core;
using Docnet.Core.Models;
using Docnet.Core.Readers;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace MagazineCollector
{
    /// <summary>
    /// Renders PDF pages with Docnet (pdfium) into frozen WPF bitmaps.
    /// </summary>
    public static class PdfRendering
    {
        public static readonly PageDimensions DefaultDimensions = new(1080, 1920);

        public static IDocReader OpenDocument(string pdfPath) =>
            DocLib.Instance.GetDocReader(pdfPath, DefaultDimensions);

        /// <summary>
        /// Renders a page and returns an opaque, frozen bitmap (safe to hand across threads).
        /// </summary>
        public static BitmapSource RenderPage(IDocReader docReader, int pageIndex)
        {
            using var pageReader = docReader.GetPageReader(pageIndex);
            byte[] bgra = pageReader.GetImage();
            int width = pageReader.GetPageWidth();
            int height = pageReader.GetPageHeight();

            FlattenOntoWhite(bgra);

            var bitmap = BitmapSource.Create(width, height, 96, 96, PixelFormats.Bgra32, null, bgra, width * 4);
            bitmap.Freeze();
            return bitmap;
        }

        /// <summary>
        /// pdfium leaves unpainted areas transparent; composite onto white so pages and
        /// JPEG thumbnails don't come out black where the page has no background.
        /// </summary>
        private static void FlattenOntoWhite(byte[] bgra)
        {
            for (int i = 0; i < bgra.Length; i += 4)
            {
                int a = bgra[i + 3];
                if (a == 255) continue;

                int inv = 255 - a;
                bgra[i] = (byte)((bgra[i] * a + 255 * inv) / 255);
                bgra[i + 1] = (byte)((bgra[i + 1] * a + 255 * inv) / 255);
                bgra[i + 2] = (byte)((bgra[i + 2] * a + 255 * inv) / 255);
                bgra[i + 3] = 255;
            }
        }
    }
}
