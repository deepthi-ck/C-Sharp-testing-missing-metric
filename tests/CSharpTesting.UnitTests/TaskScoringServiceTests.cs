using CSharpTesting.Application.Services;
using CSharpTesting.Domain.Entities;

namespace CSharpTesting.UnitTests;

public sealed class TaskScoringServiceTests
{
    private readonly TaskScoringService _scoring = new();

    [Fact]
    public void EmptyBacklogIsZero()
    {
        Assert.Equal(0, _scoring.BacklogRisk(Array.Empty<TaskItem>()));
    }

    [Fact]
    public void OpenAndBlockedIncreaseRisk()
    {
        var tasks = new[]
        {
            new TaskItem { Status = "OPEN", StoryPoints = 8, Priority = 3 },
            new TaskItem { Status = "BLOCKED", StoryPoints = 1, Priority = 1 }
        };
        Assert.Equal(8 + 5 + 2, _scoring.BacklogRisk(tasks));
    }

    [Fact]
    public void RiskIsCappedAtOneHundred()
    {
        var tasks = new[] { new TaskItem { Status = "OPEN", StoryPoints = 200, Priority = 1 } };
        Assert.Equal(100, _scoring.BacklogRisk(tasks));
    }

    [Fact]
    public void SlaBandsCoverDecisionOutcomes()
    {
        Assert.Equal("P1", _scoring.SlaBand(80, true, false));
        Assert.Equal("P2", _scoring.SlaBand(50, false, false));
        Assert.Equal("P2", _scoring.SlaBand(10, false, true));
        Assert.Equal("P3", _scoring.SlaBand(20, false, false));
        Assert.Equal("P4", _scoring.SlaBand(0, false, false));
    }
}
