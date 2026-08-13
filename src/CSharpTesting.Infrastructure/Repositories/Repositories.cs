using CSharpTesting.Application.Interfaces;
using CSharpTesting.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CSharpTesting.Infrastructure.Repositories;

public sealed class UserRepository : IUserRepository
{
    private readonly Persistence.AppDbContext _db;

    public UserRepository(Persistence.AppDbContext db) => _db = db;

    public Task<UserAccount?> FindByUsernameAsync(string username, CancellationToken cancellationToken) =>
        _db.Users.FirstOrDefaultAsync(u => u.Username == username, cancellationToken);

    public async Task<UserAccount> AddAsync(UserAccount user, CancellationToken cancellationToken)
    {
        _db.Users.Add(user);
        await _db.SaveChangesAsync(cancellationToken);
        return user;
    }
}

public sealed class ProjectRepository : IProjectRepository
{
    private readonly Persistence.AppDbContext _db;

    public ProjectRepository(Persistence.AppDbContext db) => _db = db;

    public async Task<Project> AddAsync(Project project, CancellationToken cancellationToken)
    {
        _db.Projects.Add(project);
        await _db.SaveChangesAsync(cancellationToken);
        return project;
    }

    public Task<Project?> GetAsync(long id, CancellationToken cancellationToken) =>
        _db.Projects.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Project>> ListByOwnerAsync(long ownerId, CancellationToken cancellationToken) =>
        await _db.Projects.Where(p => p.OwnerId == ownerId).ToListAsync(cancellationToken);
}

public sealed class TaskRepository : ITaskRepository
{
    private readonly Persistence.AppDbContext _db;

    public TaskRepository(Persistence.AppDbContext db) => _db = db;

    public async Task<TaskItem> AddAsync(TaskItem task, CancellationToken cancellationToken)
    {
        _db.Tasks.Add(task);
        await _db.SaveChangesAsync(cancellationToken);
        return task;
    }

    public async Task<IReadOnlyList<TaskItem>> ListByProjectAsync(long projectId, CancellationToken cancellationToken) =>
        await _db.Tasks.Include(t => t.Project).Where(t => t.ProjectId == projectId).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<TaskItem>> ListByProjectIdsAsync(IReadOnlyCollection<long> projectIds, CancellationToken cancellationToken) =>
        await _db.Tasks.Include(t => t.Project).Where(t => projectIds.Contains(t.ProjectId)).ToListAsync(cancellationToken);
}
