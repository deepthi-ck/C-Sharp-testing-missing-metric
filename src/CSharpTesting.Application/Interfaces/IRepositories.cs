using CSharpTesting.Domain.Entities;

namespace CSharpTesting.Application.Interfaces;

public interface IUserRepository
{
    Task<UserAccount?> FindByUsernameAsync(string username, CancellationToken cancellationToken);
    Task<UserAccount> AddAsync(UserAccount user, CancellationToken cancellationToken);
}

public interface IProjectRepository
{
    Task<Project> AddAsync(Project project, CancellationToken cancellationToken);
    Task<Project?> GetAsync(long id, CancellationToken cancellationToken);
    Task<IReadOnlyList<Project>> ListByOwnerAsync(long ownerId, CancellationToken cancellationToken);
}

public interface ITaskRepository
{
    Task<TaskItem> AddAsync(TaskItem task, CancellationToken cancellationToken);
    Task<IReadOnlyList<TaskItem>> ListByProjectAsync(long projectId, CancellationToken cancellationToken);
    Task<IReadOnlyList<TaskItem>> ListByProjectIdsAsync(IReadOnlyCollection<long> projectIds, CancellationToken cancellationToken);
}
