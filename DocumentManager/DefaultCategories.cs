namespace DocumentManager
{
    public static class DefaultCategories
    {
        public static readonly string[] Categories = new[]
        {
            "Product Manual",
            "Technical Data",
            "Screen Captures",
            "Reference Documents",
            "Presentations",
            "Reports",
            "Contracts",
            "Invoices",
            "Receipts",
            "Legal Documents",
            "Research Papers",
            "Books & eBooks",
            "Forms & Templates",
            "Correspondence",
            "Meeting Notes",
            "Project Documents",
            "Training Materials",
            "Specifications",
            "User Guides",
            "Marketing Materials",
            "Personal Documents",
            "Financial Records",
            "Medical Records",
            "Travel Documents",
            "Photos & Images",
            "Archive",
            "Uncategorized"
        };

        public static string[] GetAll()
        {
            return Categories;
        }

        public static string[] GetCommon()
        {
            // Return the most commonly used categories
            return new[]
            {
                "Product Manual",
                "Technical Data",
                "Screen Captures",
                "Reference Documents",
                "Presentations",
                "Reports",
                "Personal Documents",
                "Uncategorized"
            };
        }

        public static bool IsDefaultCategory(string category)
        {
            return Categories.Contains(category, StringComparer.OrdinalIgnoreCase);
        }
    }
}
