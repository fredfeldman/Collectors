namespace DocumentManager
{
    /// <summary>
    /// Represents a document category
    /// </summary>
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty; // Hex color for visual distinction
        public int SortOrder { get; set; }
        public bool IsDefault { get; set; } // Indicates if it's a system default category
        public DateTime DateCreated { get; set; } = DateTime.Now;
    }
}
