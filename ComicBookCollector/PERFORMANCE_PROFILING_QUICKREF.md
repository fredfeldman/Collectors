# Performance Profiling Quick Reference

## Quick Access
**Menu**: Tools → View Performance Profile

## Key Metrics to Watch

### Instant Navigation (Target < 20ms)
```
Navigation.ShowPageQuick: Should be < 15ms average
Page.DisplayCachedControls: Should be < 10ms average
```

### Image Cache Performance (Target > 85% hit rate)
```
Cache.ImageHit: < 1ms (cached images)
Cache.ImageMiss: < 100ms (new images)
Image.CreateThumbnail: < 50ms (thumbnail generation)
```

### Page Loading (Target < 500ms)
```
Page.CachePage: < 500ms (loading full page of 24+ comics)
Database.QueryAllComics: < 200ms (initial database load)
```

## Quick Actions

| Button | Action |
|--------|--------|
| **Refresh** | Update report with latest data |
| **Reset Profile** | Clear all profiling data (starts fresh) |
| **Export to File** | Save report as text file |
| **Write to Debug** | Write full report to Debug output window |
| **Enable Profiling** | Toggle profiling on/off |
| **Output to Debug** | Real-time debug output (development mode) |

## Debug Output Mode

### Real-Time Performance Tracking
Enable **Output to Debug** to see timing data in Visual Studio's Output window:

```
[PERF] Navigation.ShowPageQuick: 12ms (Avg: 11.50ms, Calls: 24)
[PERF] Cache.ImageHit: 1ms (Avg: 0.75ms, Calls: 145)
[PERF] Page.CachePage: 420ms (Avg: 450.00ms, Calls: 6)
```

**Best Practices**:
- ✅ Use during development to track optimizations
- ✅ Enable when debugging performance issues
- ✅ Helps identify which specific operations are slow
- ⚠️ Disable in production (minimal overhead but verbose)
- 💡 Click **Write to Debug** for full formatted report in Output window

## Performance Categories

### 🚀 Excellent Performance
- Navigation: < 15ms
- Cache Hits: < 1ms
- Page Display: < 20ms
- Hit Rate: > 90%

### ✅ Good Performance
- Navigation: 15-30ms
- Cache Hits: 1-3ms
- Page Display: 20-40ms
- Hit Rate: 75-90%

### ⚠️ Needs Attention
- Navigation: 30-50ms
- Cache Hits: 3-5ms
- Page Display: 40-75ms
- Hit Rate: 60-75%

### ❌ Investigate Immediately
- Navigation: > 50ms
- Cache Hits: > 5ms
- Page Display: > 75ms
- Hit Rate: < 60%

## Common Issues & Fixes

### Issue: Slow Page Navigation (> 50ms)
**Fix**: 
- Page not cached yet (normal on first visit)
- If persistent, reduce comics per page
- Check if memory pressure is causing cache eviction

### Issue: Low Cache Hit Rate (< 70%)
**Fix**:
- Increase MAX_CACHE_SIZE in code
- Reduce zoom level changes (each zoom = new cache)
- Check MAX_CACHE_MEMORY_MB setting

### Issue: High Image Load Times (> 150ms)
**Fix**:
- Source images too large (resize originals)
- Slow disk I/O (check drive health)
- Consider SSD upgrade for image storage

## Test Scenarios

### Test 1: Basic Navigation
1. Reset Profile
2. Navigate: Next → Next → Previous → Next
3. Check: ShowPageQuick should be < 20ms

### Test 2: Cache Performance  
1. Reset Profile
2. Visit Page 1 (cold)
3. Visit Page 2 (cold)
4. Visit Page 1 again (warm)
5. Check: Page 1 second visit should be mostly cache hits

### Test 3: Large Collection
1. Load 100+ comics
2. Navigate through 10 pages
3. Check: Performance should remain consistent

## Export and Share

When reporting performance issues:
1. Click "Export to File"
2. Save as: `Performance_[Issue]_[Date].txt`
3. Include:
   - System specs (CPU, RAM, Display)
   - Collection size
   - Zoom level used
   - Actions performed

## Profiling Overhead

The profiler itself is very lightweight:
- < 0.1ms overhead per operation
- Minimal memory usage (< 1MB)
- Safe to leave enabled during normal use

## Quick Diagnosis

| Symptom | Look For | Typical Cause |
|---------|----------|---------------|
| Slow page switch | ShowPageQuick > 50ms | Page not cached or memory pressure |
| Laggy scrolling | Many Cache.ImageMiss | First time viewing those comics |
| Initial load slow | Database.QueryAllComics > 500ms | Large collection or slow disk |
| Inconsistent speed | High Cache.Evictions | Cache too small for usage pattern |

## Keyboard Shortcuts

Once profiler window is open:
- `Ctrl+R`: Refresh report
- `Ctrl+E`: Export to file
- `Ctrl+C`: Copy report to clipboard

## Integration with Debug Log

For complete diagnostics:
1. Tools → View Debug Log (detailed operations)
2. Tools → View Performance Profile (timing metrics)
3. Compare timestamps to correlate events

## Pro Tips

1. **Reset Before Testing**: Always reset profiler before performance test
2. **Warm vs Cold**: First page view will always be slower (cache miss)
3. **Zoom Changes**: Each zoom level creates separate cache entries
4. **Background Caching**: Adjacent pages cache in background (slightly higher CPU)
5. **Memory Monitoring**: Watch total cache memory in debug log

## Report Reading

Example report line:
```
Navigation.ShowPageQuick                24     12.50ms    8ms     45ms
                                       ↑       ↑          ↑       ↑
                                    Calls    Average    Min     Max
```

- **Calls**: How many times operation ran
- **Average**: Mean execution time (most important!)
- **Min**: Best case scenario
- **Max**: Worst case scenario

Look for:
- High averages (slow operations)
- Large Max values (occasional slowdowns)
- High call counts with slow averages (cumulative impact)

## Need Help?

1. Export performance profile
2. Export debug log
3. Note:
   - Collection size
   - System specs
   - Actions that are slow
4. Create issue with both files attached
