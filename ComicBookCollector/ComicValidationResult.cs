namespace ComicBookCollector
{
    public class ComicValidationResult
    {
        public ComicBook Comic { get; set; } = null!;
        public bool IsValid { get; set; }
        public List<string> Issues { get; set; } = new();
        public List<string> Warnings { get; set; } = new();
        public int TotalImages { get; set; }
        public int ValidImages { get; set; }
        public int CorruptedImages { get; set; }
        public long FileSizeBytes { get; set; }
        public string ArchiveType { get; set; } = string.Empty;
        
        public string GetStatusIcon()
        {
            if (IsValid && Warnings.Count == 0)
                return "✓"; // Perfect
            if (IsValid && Warnings.Count > 0)
                return "⚠"; // Valid but has warnings
            return "✗"; // Invalid/Error
        }
        
        public string GetSummary()
        {
            if (IsValid && Warnings.Count == 0)
                return "OK";
            if (IsValid && Warnings.Count > 0)
                return $"OK with {Warnings.Count} warning(s)";
            return $"{Issues.Count} error(s)";
        }
    }
}
