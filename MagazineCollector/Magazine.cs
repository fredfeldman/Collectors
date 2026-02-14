namespace MagazineCollector
{
    public class Magazine
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int IssueNumber { get; set; }
        public string Publisher { get; set; } = string.Empty;
        public int Year { get; set; }
        public int Month { get; set; }
        public string Condition { get; set; } = string.Empty;
        public string CoverImagePath { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public decimal PurchasePrice { get; set; }
        public string Notes { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Editor { get; set; } = string.Empty;
        public int PageCount { get; set; }
        public string Keywords { get; set; } = string.Empty;
        public int CoverPageIndex { get; set; } = 1;
    }
}
