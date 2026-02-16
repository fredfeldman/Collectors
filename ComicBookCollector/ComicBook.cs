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

        // Additional ComicVine metadata
        public string IssueName { get; set; } = string.Empty;
        public string SeriesName { get; set; } = string.Empty;
        public int? VolumeId { get; set; }
        public string Credits { get; set; } = string.Empty; // Stored as JSON for multiple credits
        public string CoverImageUrl { get; set; } = string.Empty;

        // File hash for duplicate detection (xxHash64)
        public string FileHash { get; set; } = string.Empty;
        public long FileSize { get; set; }
    }
}
