using Microsoft.EntityFrameworkCore;

namespace MagazineCollector
{
    public class MagazineContext : DbContext
    {
        public DbSet<Magazine> Magazines { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string dbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MagazineCollector", "magazines.db");
            Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);
            optionsBuilder.UseSqlite($"Data Source={dbPath}");
        }
    }
}
