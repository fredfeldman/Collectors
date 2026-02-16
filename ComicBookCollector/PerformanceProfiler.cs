using System.Diagnostics;
using System.Text;

namespace ComicBookCollector
{
    /// <summary>
    /// Performance profiler for measuring and tracking operation timings
    /// </summary>
    public class PerformanceProfiler
    {
        private static PerformanceProfiler? _instance;
        private readonly Dictionary<string, OperationStats> _operationStats = new();
        private readonly object _lock = new object();
        private bool _enabled = true;
        private bool _outputToDebug = false;

        public static PerformanceProfiler Instance => _instance ??= new PerformanceProfiler();

        public bool Enabled
        {
            get => _enabled;
            set => _enabled = value;
        }

        /// <summary>
        /// When enabled, outputs timing information to Debug output in real-time
        /// </summary>
        public bool OutputToDebug
        {
            get => _outputToDebug;
            set => _outputToDebug = value;
        }

        public class OperationStats
        {
            public string OperationName { get; set; } = string.Empty;
            public int CallCount { get; set; }
            public long TotalMilliseconds { get; set; }
            public long MinMilliseconds { get; set; } = long.MaxValue;
            public long MaxMilliseconds { get; set; }
            public double AverageMilliseconds => CallCount > 0 ? (double)TotalMilliseconds / CallCount : 0;
            public DateTime LastCalled { get; set; }

            public void RecordTiming(long milliseconds)
            {
                CallCount++;
                TotalMilliseconds += milliseconds;
                MinMilliseconds = Math.Min(MinMilliseconds, milliseconds);
                MaxMilliseconds = Math.Max(MaxMilliseconds, milliseconds);
                LastCalled = DateTime.Now;
            }
        }

        public IDisposable Profile(string operationName)
        {
            return new ProfileScope(this, operationName);
        }

        private void RecordTiming(string operationName, long milliseconds)
        {
            if (!_enabled) return;

            lock (_lock)
            {
                if (!_operationStats.TryGetValue(operationName, out var stats))
                {
                    stats = new OperationStats { OperationName = operationName };
                    _operationStats[operationName] = stats;
                }

                stats.RecordTiming(milliseconds);

                // Output to debug if enabled
                if (_outputToDebug)
                {
                    Debug.WriteLine($"[PERF] {operationName}: {milliseconds}ms (Avg: {stats.AverageMilliseconds:F2}ms, Calls: {stats.CallCount})");
                }
            }
        }

        public Dictionary<string, OperationStats> GetStats()
        {
            lock (_lock)
            {
                return new Dictionary<string, OperationStats>(_operationStats);
            }
        }

        public void Reset()
        {
            lock (_lock)
            {
                _operationStats.Clear();
            }
        }

        /// <summary>
        /// Writes the performance report to Debug output
        /// </summary>
        public void WriteReportToDebug()
        {
            var report = GetReport();
            Debug.WriteLine("\n" + report);
        }

        public string GetReport()
        {
            var sb = new StringBuilder();
            sb.AppendLine("=== Performance Profile Report ===");
            sb.AppendLine($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine();

            lock (_lock)
            {
                if (_operationStats.Count == 0)
                {
                    sb.AppendLine("No operations recorded.");
                    return sb.ToString();
                }

                // Group by category
                var categories = new Dictionary<string, List<OperationStats>>();
                foreach (var stat in _operationStats.Values.OrderBy(s => s.OperationName))
                {
                    string category = GetCategory(stat.OperationName);
                    if (!categories.ContainsKey(category))
                        categories[category] = new List<OperationStats>();
                    categories[category].Add(stat);
                }

                foreach (var category in categories.OrderBy(c => c.Key))
                {
                    sb.AppendLine($"[{category.Key}]");
                    sb.AppendLine(new string('-', 80));
                    sb.AppendLine($"{"Operation",-40} {"Calls",8} {"Avg",10} {"Min",10} {"Max",10}");
                    sb.AppendLine(new string('-', 80));

                    foreach (var stat in category.Value.OrderByDescending(s => s.AverageMilliseconds))
                    {
                        string opName = stat.OperationName.Length > 40 
                            ? "..." + stat.OperationName.Substring(stat.OperationName.Length - 37) 
                            : stat.OperationName;

                        sb.AppendLine($"{opName,-40} {stat.CallCount,8} {stat.AverageMilliseconds,9:F2}ms {stat.MinMilliseconds,9}ms {stat.MaxMilliseconds,9}ms");
                    }

                    // Category summary
                    var categoryTotal = category.Value.Sum(s => s.TotalMilliseconds);
                    var categoryCalls = category.Value.Sum(s => s.CallCount);
                    sb.AppendLine(new string('-', 80));
                    sb.AppendLine($"{"Category Total",-40} {categoryCalls,8} {categoryTotal,9}ms");
                    sb.AppendLine();
                }

                // Overall summary
                sb.AppendLine("=== Overall Summary ===");
                var totalOps = _operationStats.Values.Sum(s => s.CallCount);
                var totalTime = _operationStats.Values.Sum(s => s.TotalMilliseconds);
                var slowestOp = _operationStats.Values.OrderByDescending(s => s.AverageMilliseconds).FirstOrDefault();

                sb.AppendLine($"Total Operations: {totalOps}");
                sb.AppendLine($"Total Time: {totalTime}ms ({totalTime / 1000.0:F2}s)");
                if (slowestOp != null)
                {
                    sb.AppendLine($"Slowest Operation: {slowestOp.OperationName} ({slowestOp.AverageMilliseconds:F2}ms avg)");
                }
            }

            return sb.ToString();
        }

        private string GetCategory(string operationName)
        {
            if (operationName.Contains("Page")) return "Page Management";
            if (operationName.Contains("Cache")) return "Caching";
            if (operationName.Contains("Image") || operationName.Contains("Thumbnail")) return "Image Processing";
            if (operationName.Contains("Panel")) return "UI Creation";
            if (operationName.Contains("Database") || operationName.Contains("Load")) return "Data Access";
            if (operationName.Contains("Navigation")) return "Navigation";
            return "General";
        }

        private class ProfileScope : IDisposable
        {
            private readonly PerformanceProfiler _profiler;
            private readonly string _operationName;
            private readonly Stopwatch _stopwatch;

            public ProfileScope(PerformanceProfiler profiler, string operationName)
            {
                _profiler = profiler;
                _operationName = operationName;
                _stopwatch = Stopwatch.StartNew();
            }

            public void Dispose()
            {
                _stopwatch.Stop();
                _profiler.RecordTiming(_operationName, _stopwatch.ElapsedMilliseconds);
            }
        }
    }
}
