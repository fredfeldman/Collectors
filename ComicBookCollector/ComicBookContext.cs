using Microsoft.EntityFrameworkCore;

namespace ComicBookCollector
{
    public class ComicBookContext : DbContext
    {
        private readonly string _databasePath;

        public DbSet<ComicBook> ComicBooks { get; set; }

        /// <summary>
        /// Creates a context using the default database path (for backward compatibility).
        /// </summary>
        public ComicBookContext()
        {
            _databasePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ComicBookCollector", "comicbooks.db");
        }

        /// <summary>
        /// Creates a context using a specific database path (for multi-library support).
        /// </summary>
        public ComicBookContext(string databasePath)
        {
            _databasePath = databasePath;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_databasePath)!);
            optionsBuilder.UseSqlite($"Data Source={_databasePath}");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // PERFORMANCE OPTIMIZATION: Add indexes for frequently queried columns
            modelBuilder.Entity<ComicBook>()
                .HasIndex(c => c.Title)
                .HasDatabaseName("IX_ComicBooks_Title");

            modelBuilder.Entity<ComicBook>()
                .HasIndex(c => new { c.Title, c.IssueNumber })
                .HasDatabaseName("IX_ComicBooks_Title_IssueNumber");

            modelBuilder.Entity<ComicBook>()
                .HasIndex(c => c.Publisher)
                .HasDatabaseName("IX_ComicBooks_Publisher");

            modelBuilder.Entity<ComicBook>()
                .HasIndex(c => c.Year)
                .HasDatabaseName("IX_ComicBooks_Year");

            modelBuilder.Entity<ComicBook>()
                .HasIndex(c => c.Condition)
                .HasDatabaseName("IX_ComicBooks_Condition");

            // PERFORMANCE: Add indexes for duplicate detection
            modelBuilder.Entity<ComicBook>()
                .HasIndex(c => c.FileHash)
                .HasDatabaseName("IX_ComicBooks_FileHash");

            modelBuilder.Entity<ComicBook>()
                .HasIndex(c => c.FileSize)
                .HasDatabaseName("IX_ComicBooks_FileSize");

            modelBuilder.Entity<ComicBook>()
                .HasIndex(c => new { c.FileSize, c.FileHash })
                .HasDatabaseName("IX_ComicBooks_FileSize_FileHash");

            base.OnModelCreating(modelBuilder);
        }
    }
}
