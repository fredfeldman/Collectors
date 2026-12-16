using Microsoft.EntityFrameworkCore;

namespace ComicBookCollector
{
    /// <summary>
    /// Opens a library database: creates it if needed and upgrades older schemas in place
    /// (adds missing columns and indexes). Existing data is never modified.
    /// </summary>
    public static class LibraryDatabase
    {
        /// <summary>
        /// Creates the database if needed and adds missing columns/indexes. Runs on any thread
        /// with its own context. Returns an error message, or null on success.
        /// </summary>
        public static string? EnsureReady(string databasePath)
        {
            using var _ = PerformanceProfiler.Instance.Profile("Database.EnsureReady");
            try
            {
                using var context = new ComicBookContext(databasePath);
                context.Database.EnsureCreated();
                EnsureSchemaUpdated(context);
                return null;
            }
            catch (Exception ex)
            {
                DebugLogger.LogException("Opening library database", ex);
                return ex.Message;
            }
        }

        /// <summary>
        /// Refreshes SQLite query-planner statistics. Slow on large libraries, so it runs in the
        /// background after the window is up (it used to block startup).
        /// </summary>
        public static void Analyze(string databasePath)
        {
            try
            {
                using var context = new ComicBookContext(databasePath);
                context.Database.ExecuteSqlRaw("ANALYZE");
                DebugLogger.Log("Database statistics updated (ANALYZE complete)");
            }
            catch (Exception ex)
            {
                DebugLogger.Log($"ANALYZE command failed: {ex.Message}");
            }
        }

        private static void EnsureSchemaUpdated(ComicBookContext context)
        {
            var connection = context.Database.GetDbConnection();
            connection.Open();
            try
            {
                var existingColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = "PRAGMA table_info(ComicBooks)";
                    using var reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        existingColumns.Add(reader.GetString(1));
                    }
                }

                var columnsToAdd = new Dictionary<string, string>
                {
                    { "FilePath", "TEXT NOT NULL DEFAULT ''" },
                    { "ComicVineId", "INTEGER NULL" },
                    { "Description", "TEXT NOT NULL DEFAULT ''" },
                    { "Writer", "TEXT NOT NULL DEFAULT ''" },
                    { "Artist", "TEXT NOT NULL DEFAULT ''" },
                    { "CoverDate", "TEXT NOT NULL DEFAULT ''" },
                    { "IssueName", "TEXT NOT NULL DEFAULT ''" },
                    { "SeriesName", "TEXT NOT NULL DEFAULT ''" },
                    { "VolumeId", "INTEGER NULL" },
                    { "Credits", "TEXT NOT NULL DEFAULT ''" },
                    { "CoverImageUrl", "TEXT NOT NULL DEFAULT ''" },
                    { "FileHash", "TEXT NOT NULL DEFAULT ''" },
                    { "FileSize", "INTEGER NOT NULL DEFAULT 0" }
                };

                foreach (var column in columnsToAdd)
                {
                    if (!existingColumns.Contains(column.Key))
                    {
                        using var alterCommand = connection.CreateCommand();
                        alterCommand.CommandText = $"ALTER TABLE ComicBooks ADD COLUMN {column.Key} {column.Value}";
                        alterCommand.ExecuteNonQuery();
                        DebugLogger.Log($"Added column: {column.Key}");
                    }
                }

                EnsureIndexesExist(connection);
            }
            finally
            {
                connection.Close();
            }
        }

        private static void EnsureIndexesExist(System.Data.Common.DbConnection connection)
        {
            var existingIndexes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using (var command = connection.CreateCommand())
            {
                command.CommandText = "SELECT name FROM sqlite_master WHERE type='index' AND tbl_name='ComicBooks'";
                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    existingIndexes.Add(reader.GetString(0));
                }
            }

            var indexesToCreate = new Dictionary<string, string>
            {
                { "IX_ComicBooks_Title", "CREATE INDEX IF NOT EXISTS IX_ComicBooks_Title ON ComicBooks(Title)" },
                { "IX_ComicBooks_Title_IssueNumber", "CREATE INDEX IF NOT EXISTS IX_ComicBooks_Title_IssueNumber ON ComicBooks(Title, IssueNumber)" },
                { "IX_ComicBooks_Publisher", "CREATE INDEX IF NOT EXISTS IX_ComicBooks_Publisher ON ComicBooks(Publisher)" },
                { "IX_ComicBooks_Year", "CREATE INDEX IF NOT EXISTS IX_ComicBooks_Year ON ComicBooks(Year)" },
                { "IX_ComicBooks_Condition", "CREATE INDEX IF NOT EXISTS IX_ComicBooks_Condition ON ComicBooks(Condition)" }
            };

            foreach (var index in indexesToCreate)
            {
                if (!existingIndexes.Contains(index.Key))
                {
                    using var indexCommand = connection.CreateCommand();
                    indexCommand.CommandText = index.Value;
                    indexCommand.ExecuteNonQuery();
                    DebugLogger.Log($"Created index: {index.Key}");
                }
            }
        }
    }
}
