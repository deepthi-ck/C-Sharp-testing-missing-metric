namespace CSharpTesting.Application.DTOs;

public sealed record CreateProjectRequest(string Name, string? Description);

public sealed record ProjectView(long Id, string Name, string Status, long OwnerId);

public sealed record CreateTaskRequest(string Title, int StoryPoints, int Priority);

public sealed record TaskView(long Id, long ProjectId, string Title, string Status, int StoryPoints, int Priority);
