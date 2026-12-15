using System.Windows;
using System.Windows.Media.Imaging;

namespace ComicBookCollector
{
    /// <summary>
    /// Sizes for one zoom level. Thumbnails are decoded at the same pixel sizes as the WinForms
    /// version (so existing disk-cache entries are reused) and shown at 1:1 physical pixels.
    /// </summary>
    public sealed record TileMetrics(int ThumbPixelWidth, int ThumbPixelHeight,
        double TileWidth, double TileHeight, double ThumbWidth, double ThumbHeight,
        Thickness TileMargin, double CaptionFontSize, double IndexFontSize)
    {
        public static TileMetrics Create(int zoom, double dpiScale)
        {
            double z = zoom / 100.0;
            double ToDip(double px) => px / dpiScale;

            int thumbPxW = (int)(160 * z);
            int thumbPxH = (int)(220 * z);
            return new TileMetrics(thumbPxW, thumbPxH,
                ToDip((int)(180 * z)), ToDip((int)(280 * z)),
                ToDip(thumbPxW), ToDip(thumbPxH),
                new Thickness(ToDip(10)),
                ToDip(Math.Max(12, 15 * z)), ToDip(Math.Max(11, 13 * z)));
        }

        public double OuterWidth => TileWidth + TileMargin.Left + TileMargin.Right;
        public double OuterHeight => TileHeight + TileMargin.Top + TileMargin.Bottom;
    }

    /// <summary>One cover in the grid: a comic, or a series (unique-series view).</summary>
    public sealed class ComicTileViewModel : ObservableObject
    {
        private readonly Action<ComicTileViewModel>? _selectionChanged;
        private BitmapSource? _thumbnail;
        private string? _placeholderText;
        private bool _isError;
        private bool _isSelected;

        public ComicTileViewModel(ComicBook comic, int index, TileMetrics metrics, bool isSelectionMode,
            bool isSelected, Action<ComicTileViewModel>? selectionChanged, int? seriesCount = null)
        {
            Comic = comic;
            Index = index;
            Metrics = metrics;
            IsSelectionMode = isSelectionMode && seriesCount == null;
            _isSelected = isSelected;
            _selectionChanged = selectionChanged;
            SeriesCount = seriesCount;
            Caption = seriesCount is int count
                ? $"{comic.Title}\n({count} issue{(count != 1 ? "s" : "")})"
                : $"{comic.Title} #{comic.IssueNumber}";
        }

        public ComicBook Comic { get; }
        public int Index { get; }
        public TileMetrics Metrics { get; }
        public string Caption { get; }
        public int? SeriesCount { get; }
        public bool IsSeries => SeriesCount != null;
        public string SeriesTitle => Comic.Title;
        public string ViewSeriesHeader => $"View Series ({SeriesCount} issues)";
        public bool IsSelectionMode { get; }
        public bool ShowIndex => Index > 0;

        public BitmapSource? Thumbnail
        {
            get => _thumbnail;
            set => SetProperty(ref _thumbnail, value);
        }

        /// <summary>"No Image" / "Load Error" text shown instead of a cover.</summary>
        public string? PlaceholderText
        {
            get => _placeholderText;
            set => SetProperty(ref _placeholderText, value);
        }

        public bool IsError
        {
            get => _isError;
            set => SetProperty(ref _isError, value);
        }

        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                if (SetProperty(ref _isSelected, value))
                    _selectionChanged?.Invoke(this);
            }
        }
    }

    /// <summary>One row of tiles. Rows are what the virtualizing panel realizes.</summary>
    public sealed class TileRow
    {
        public TileRow(IReadOnlyList<ComicTileViewModel> items) => Items = items;
        public IReadOnlyList<ComicTileViewModel> Items { get; }
    }
}
