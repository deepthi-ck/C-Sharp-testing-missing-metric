using CSharpTesting.Application.DTOs;
using CSharpTesting.Application.Interfaces;
using CSharpTesting.Application.Validators;
using CSharpTesting.Domain.Entities;
using CSharpTesting.Domain.Exceptions;
using CSharpTesting.Domain.ValueObjects;

namespace CSharpTesting.Application.Services;

public sealed class TaskService
{
    private readonly IUserRepository _users;
    private readonly IProjectRepository _projects;
    private readonly ITaskRepository _tasks;
    private readonly AccessGuard _access;
    private readonly NotificationService _notifications;

    public TaskService(
        IUserRepository users,
        IProjectRepository projects,
        ITaskRepository tasks,
        AccessGuard access,
        NotificationService notifications)
    {
        _users = users;
        _projects = projects;
        _tasks = tasks;
        _access = access;
        _notifications = notifications;
    }

    public async Task<TaskView> CreateAsync(string actor, long projectId, CreateTaskRequest request, CancellationToken cancellationToken)
    {
        TaskRequestValidator.ValidateTitle(request.Title);
        TaskRequestValidator.ValidatePriority(request.Priority);
        var user = await _users.FindByUsernameAsync(actor, cancellationToken)
            ?? throw new DomainException("unknown user");
        var project = await _projects.GetAsync(projectId, cancellationToken)
            ?? throw new DomainException("project not found");
        _access.AssertCanManageProject(user, project.OwnerId);
        var task = new TaskItem
        {
            ProjectId = project.Id,
            Title = request.Title,
            Priority = request.Priority
        };
        task.SetPoints(StoryPoints.Create(request.StoryPoints));
        var saved = await _tasks.AddAsync(task, cancellationToken);
        _notifications.Submit("task-created:" + saved.Id);
        SafeLogger.Info("task_created", new Dictionary<string, object>
        {
            ["taskId"] = saved.Id,
            ["projectId"] = projectId
        });
        return ToView(saved);
    }

    public async Task<IReadOnlyList<TaskView>> ListAsync(long projectId, CancellationToken cancellationToken)
    {
        var rows = await _tasks.ListByProjectAsync(projectId, cancellationToken);
        return rows.Select(ToView).ToList();
    }

    private static TaskView ToView(TaskItem task) =>
        new(task.Id, task.ProjectId, task.Title, task.Status, task.StoryPoints, task.Priority);
}
