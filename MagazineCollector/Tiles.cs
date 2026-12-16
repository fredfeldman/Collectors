using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Media;

namespace MagazineCollector
{
    /// <summary>
    /// A card in the main grid: either one magazine issue or a whole title.
    /// Sizes are fixed at creation from the current zoom level.
    /// </summary>
    public abstract class TileBase : INotifyPropertyChanged
    {
        private const double BaseTileWidth = 180;
        private const double BaseTileHeight = 280;
        private const double BaseImageWidth = 160;
        private const double BaseImageHeight = 220;
        private const double BaseFontSize = 12;

        private ImageSource? _cover;

        protected TileBase(string coverPath, int zoomPercent)
        {
            CoverPath = coverPath;
            double scale = zoomPercent / 100.0;
            TileWidth = BaseTileWidth * scale;
            TileHeight = BaseTileHeight * scale;
            ImageWidth = BaseImageWidth * scale;
            ImageHeight = BaseImageHeight * scale;
            LabelFontSize = Math.Max(10, BaseFontSize * scale);
        }

        public string CoverPath { get; }
        public double TileWidth { get; }
        public double TileHeight { get; }
        public double ImageWidth { get; }
        public double ImageHeight { get; }
        public double LabelFontSize { get; }
        public abstract string Heading { get; }
        public abstract string Subheading { get; }

        public ImageSource? Cover
        {
            get => _cover;
            set => SetField(ref _cover, value);
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void SetField<T>(ref T field, T value, [CallerMemberName] string? name = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value)) return;
            field = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }

    public sealed class MagazineTile : TileBase
    {
        private readonly Action<MagazineTile> _selectionChanged;
        private bool _isSelected;

        public MagazineTile(Magazine magazine, int zoomPercent, bool selectionMode, bool isSelected,
            Action<MagazineTile> selectionChanged)
            : base(magazine.CoverImagePath, zoomPercent)
        {
            Magazine = magazine;
            SelectionMode = selectionMode;
            _isSelected = isSelected;
            _selectionChanged = selectionChanged;
        }

        public Magazine Magazine { get; }
        public bool SelectionMode { get; }

        public override string Heading => Magazine.Title;

        public override string Subheading
        {
            get
            {
                string date = Magazine.Month > 0 ? $"{Magazine.Month}/{Magazine.Year}" : Magazine.Year.ToString();
                return $"#{Magazine.IssueNumber} ({date})";
            }
        }

        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                if (_isSelected == value) return;
                SetField(ref _isSelected, value);
                _selectionChanged(this);
            }
        }
    }

    public sealed class TitleTile : TileBase
    {
        public TitleTile(Magazine representative, int count, int zoomPercent)
            : base(representative.CoverImagePath, zoomPercent)
        {
            Title = representative.Title;
            Count = count;
        }

        public string Title { get; }
        public int Count { get; }

        public override string Heading => Title;
        public override string Subheading => $"{Count} issue{(Count != 1 ? "s" : "")}";
        public string ViewMenuHeader => $"View title ({Subheading})";
    }
}
