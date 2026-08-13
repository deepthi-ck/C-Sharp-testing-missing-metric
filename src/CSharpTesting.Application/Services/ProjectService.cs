using CSharpTesting.Application.DTOs;
using CSharpTesting.Application.Interfaces;
using CSharpTesting.Application.Validators;
using CSharpTesting.Domain.Entities;
using CSharpTesting.Domain.Exceptions;
using CSharpTesting.Domain.ValueObjects;

namespace CSharpTesting.Application.Services;

public sealed class ProjectService
{
    private readonly IUserRepository _users;
    private readonly IProjectRepository _projects;
    private readonly ITaskRepository _tasks;
    private readonly AccessGuard _access;
    private readonly TaskScoringService _scoring = new();

    public ProjectService(IUserRepository users, IProjectRepository projects, ITaskRepository tasks, AccessGuard access)
    {
        _users = users;
        _projects = projects;
        _tasks = tasks;
        _access = access;
    }

    public async Task<ProjectView> CreateAsync(string actor, CreateProjectRequest request, CancellationToken cancellationToken)
    {
        var user = await RequireUserAsync(actor, cancellationToken);
        _access.RequireActive(user);
        var name = TaskRequestValidator.SanitizeText(request.Name);
        var project = new Project
        {
            Name = name,
            Description = request.Description,
            OwnerId = user.Id
        };
        var saved = await _projects.AddAsync(project, cancellationToken);
        SafeLogger.Info("project_created", new Dictionary<string, object> { ["projectId"] = saved.Id });
        return ToView(saved);
    }

    public async Task<ProjectView> GetAsync(long id, CancellationToken cancellationToken)
    {
        var project = await _projects.GetAsync(id, cancellationToken)
            ?? throw new DomainException("project not found");
        return ToView(project);
    }

    public async Task<int> RiskForOwnerAsync(long ownerId, CancellationToken cancellationToken)
    {
        var owned = await _projects.ListByOwnerAsync(ownerId, cancellationToken);
        var ids = owned.Select(p => p.Id).ToList();
        if (ids.Count == 0)
        {
            return 0;
        }

        // Database Query Analysis: one IN query, then in-memory loop (no N+1).
        var loaded = await _tasks.ListByProjectIdsAsync(ids, cancellationToken);
        return _scoring.BacklogRisk(loaded);
    }

    private async Task<UserAccount> RequireUserAsync(string username, CancellationToken cancellationToken)
    {
        return await _users.FindByUsernameAsync(username, cancellationToken)
            ?? throw new DomainException("unknown user");
    }

    private static ProjectView ToView(Project project) =>
        new(project.Id, project.Name, project.Status, project.OwnerId);
}
