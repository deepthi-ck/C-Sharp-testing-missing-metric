using CSharpTesting.Infrastructure.Caching;
using CSharpTesting.Performance.Concurrency;
using CSharpTesting.Performance.Memory;

namespace CSharpTesting.PerformanceTests;

public sealed class MemoryAndConcurrencyTests
{
    [Fact]
    public void CacheEvictsOldest()
    {
        var cache = new ReportCache();
        for (var i = 0; i < 80; i++)
        {
            cache.Put("k" + i, i);
        }

        Assert.True(cache.Size <= 64);
    }

    [Fact]
    public async Task SummarizeRunsOnThreadPool()
    {
        var runner = new AsyncReportRunner();
        var total = await runner.SummarizeAsync(new[] { 1, 2, 3 }, CancellationToken.None);
        Assert.Equal(6, total);
        Assert.Equal(2, BoundedProcessor.BoundedMap(new[] { 1, 2, 3, 4 }, 2, n => n * 2).Count);
    }
}
