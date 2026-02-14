using Microsoft.EntityFrameworkCore;

namespace ComicBookCollector
{
    public class ComicBookContext : DbContext
    {
        public DbSet<ComicBook> ComicBooks { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string dbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ComicBookCollector", "comicbooks.db");
            Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);
            optionsBuilder.UseSqlite($"Data Source={dbPath}");
        }
    }
}
