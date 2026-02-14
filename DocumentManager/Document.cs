namespace DocumentManager
{
    public class Document
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public int Year { get; set; }
        public string Tags { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public string CoverImagePath { get; set; } = string.Empty;
        public int PageCount { get; set; }
        public string Notes { get; set; } = string.Empty;
        public DateTime DateAdded { get; set; } = DateTime.Now;
        public int CoverPageIndex { get; set; } = 1;
        public string FileType { get; set; } = string.Empty;
    }
}
