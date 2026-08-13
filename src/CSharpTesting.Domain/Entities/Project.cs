namespace CSharpTesting.Domain.Entities;

public sealed class Project
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public long OwnerId { get; set; }
    public string Status { get; set; } = "ACTIVE";
    public List<TaskItem> Tasks { get; set; } = new();
}
