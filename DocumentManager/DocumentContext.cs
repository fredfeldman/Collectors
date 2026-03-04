using Microsoft.EntityFrameworkCore;

namespace DocumentManager
{
    public class DocumentContext : DbContext
    {
        public DbSet<Document> Documents { get; set; }
        public DbSet<Category> Categories { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string dbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "DocumentManager", "documents.db");
            Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);
            optionsBuilder.UseSqlite($"Data Source={dbPath}");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Add index on category name for faster lookups
            modelBuilder.Entity<Category>()
                .HasIndex(c => c.Name)
                .IsUnique()
                .HasDatabaseName("IX_Categories_Name");

            // Add index on sort order
            modelBuilder.Entity<Category>()
                .HasIndex(c => c.SortOrder)
                .HasDatabaseName("IX_Categories_SortOrder");

            base.OnModelCreating(modelBuilder);
        }
    }
}
