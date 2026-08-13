using CSharpTesting.Application.Services;
using CSharpTesting.Application.Validators;
using CSharpTesting.Domain.Exceptions;
using CSharpTesting.Performance.Algorithms;
using CSharpTesting.Performance.Memory;

namespace CSharpTesting.UnitTests;

public sealed class MemorySearchAndValidationTests
{
    [Fact]
    public void StreamRowsStopsAtBound()
    {
        Assert.Equal(new[] { "a", "b" }, BoundedProcessor.StreamRows("a\nb\nc\nd\n", 2));
    }

    [Fact]
    public void FilterAndSortIsLinear()
    {
        var found = SearchSupport.FilterAndSort(new[] { "Beta", "Alpha", "Gamma" }, "lph");
        Assert.Equal(new[] { "Alpha" }, found);
        Assert.True(SearchSupport.BinarySearch(found, "Alpha") >= 0);
    }

    [Fact]
    public void ValidatorRejectsBadInput()
    {
        Assert.Equal("backlog", TaskRequestValidator.SanitizeText(" backlog "));
        Assert.Throws<DomainException>(() => TaskRequestValidator.SanitizeText("<script>"));
        Assert.Throws<DomainException>(() => TaskRequestValidator.ValidatePriority(0));
    }

    [Fact]
    public void WorkQueueSerializesMutations()
    {
        var queue = new WorkQueue();
        Parallel.For(0, 8, i => queue.Submit("m" + i));
        var drained = queue.Drain(8);
        Assert.Equal(8, drained.Count);
        Assert.Equal(8, queue.ProcessedCount);
    }
}
