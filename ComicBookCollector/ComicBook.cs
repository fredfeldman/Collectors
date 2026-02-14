namespace ComicBookCollector
{
    public class ComicBook
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int IssueNumber { get; set; }
        public string Publisher { get; set; } = string.Empty;
        public int Year { get; set; }
        public string Condition { get; set; } = string.Empty;
        public string CoverImagePath { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public decimal PurchasePrice { get; set; }
        public string Notes { get; set; } = string.Empty;

        // Comic Vine metadata
        public int? ComicVineId { get; set; }
        public string Description { get; set; } = string.Empty;
        public string Writer { get; set; } = string.Empty;
        public string Artist { get; set; } = string.Empty;
        public string CoverDate { get; set; } = string.Empty;
    }
}
