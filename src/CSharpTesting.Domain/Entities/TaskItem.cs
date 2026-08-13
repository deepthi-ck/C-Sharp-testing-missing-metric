using CSharpTesting.Domain.ValueObjects;

namespace CSharpTesting.Domain.Entities;

public sealed class TaskItem
{
    public long Id { get; set; }
    public long ProjectId { get; set; }
    public Project? Project { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Status { get; set; } = "OPEN";
    public int StoryPoints { get; set; } = 1;
    public int Priority { get; set; } = 3;

    public void SetPoints(StoryPoints points)
    {
        StoryPoints = points.Value;
    }
}
