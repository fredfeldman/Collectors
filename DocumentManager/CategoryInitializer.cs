namespace DocumentManager
{
    /// <summary>
    /// Handles initialization and migration of categories in the database
    /// </summary>
    public static class CategoryInitializer
    {
        /// <summary>
        /// Ensure categories table exists and populate with defaults if needed
        /// </summary>
        public static void Initialize(DocumentContext context)
        {
            try
            {
                // Ensure database and tables are created
                context.Database.EnsureCreated();

                // Check if categories table has any entries
                var categoryCount = context.Categories.Count();

                if (categoryCount == 0)
                {
                    DebugLogger.Log("Categories table is empty. Initializing with default categories...");
                    SeedDefaultCategories(context);
                }
                else
                {
                    DebugLogger.Log($"Categories table already initialized with {categoryCount} categories.");
                }
            }
            catch (Exception ex)
            {
                DebugLogger.LogException("Error initializing categories", ex);
            }
        }

        /// <summary>
        /// Seed the database with default categories
        /// </summary>
        private static void SeedDefaultCategories(DocumentContext context)
        {
            var sortOrder = 1;
            var defaultCategories = DefaultCategories.GetAll();

            foreach (var categoryName in defaultCategories)
            {
                context.Categories.Add(new Category
                {
                    Name = categoryName,
                    Description = $"Default category: {categoryName}",
                    Color = GetDefaultColorForCategory(categoryName),
                    SortOrder = sortOrder++,
                    IsDefault = true,
                    DateCreated = DateTime.Now
                });
            }

            context.SaveChanges();
            DebugLogger.Log($"Seeded {defaultCategories.Length} default categories.");
        }

        /// <summary>
        /// Get a default color for common category types
        /// </summary>
        private static string GetDefaultColorForCategory(string categoryName)
        {
            return categoryName.ToLower() switch
            {
                "product manual" => "#E3F2FD",      // Light Blue
                "technical data" => "#F3E5F5",      // Light Purple
                "screen captures" => "#E8F5E9",     // Light Green
                "reference documents" => "#FFF3E0", // Light Orange
                "presentations" => "#FCE4EC",       // Light Pink
                "reports" => "#F1F8E9",             // Light Lime
                "contracts" => "#FFEBEE",           // Light Red
                "invoices" => "#E0F2F1",            // Light Teal
                "receipts" => "#FFF9C4",            // Light Yellow
                "legal documents" => "#EFEBE9",     // Light Brown
                "research papers" => "#E1F5FE",     // Cyan
                "books & ebooks" => "#F9FBE7",      // Lime
                "personal documents" => "#FCE4EC",  // Pink
                "financial records" => "#E8EAF6",   // Indigo
                "medical records" => "#FFCCBC",     // Deep Orange
                "travel documents" => "#B2EBF2",    // Light Cyan
                "archive" => "#E0E0E0",             // Grey
                "uncategorized" => "#FFFFFF",       // White
                _ => "#F5F5F5"                      // Default Light Grey
            };
        }

        /// <summary>
        /// Load categories from database for use in filters/dropdowns
        /// Returns list ordered by sort order
        /// </summary>
        public static List<string> GetCategoryNames(DocumentContext context)
        {
            try
            {
                return context.Categories
                    .OrderBy(c => c.SortOrder)
                    .ThenBy(c => c.Name)
                    .Select(c => c.Name)
                    .ToList();
            }
            catch (Exception ex)
            {
                DebugLogger.LogException("Error loading category names", ex);
                // Fallback to default categories
                return DefaultCategories.GetAll().ToList();
            }
        }

        /// <summary>
        /// Get category by name (for lookups and color information)
        /// </summary>
        public static Category? GetCategoryByName(DocumentContext context, string categoryName)
        {
            try
            {
                return context.Categories
                    .FirstOrDefault(c => c.Name.Equals(categoryName, StringComparison.OrdinalIgnoreCase));
            }
            catch (Exception ex)
            {
                DebugLogger.LogException($"Error getting category '{categoryName}'", ex);
                return null;
            }
        }
    }
}
