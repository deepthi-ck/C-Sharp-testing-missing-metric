using CSharpTesting.Application.Services;
using CSharpTesting.Domain.Entities;
using CSharpTesting.Domain.Enums;
using CSharpTesting.Infrastructure.Persistence;
using CSharpTesting.Infrastructure.Repositories;
using CSharpTesting.Performance.Database;
using Microsoft.EntityFrameworkCore;

namespace CSharpTesting.IntegrationTests;

public sealed class ProjectTaskIntegrationTests
{
    [Fact]
    public async Task CreateProjectAndPrefetchTasks()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        await using var db = new AppDbContext(options);
        var users = new UserRepository(db);
        var projects = new ProjectRepository(db);
        var tasks = new TaskRepository(db);
        var user = await users.AddAsync(new UserAccount
        {
            Username = "mgr-it",
            PasswordHash = "x",
            Role = Role.Manager,
            Active = true
        }, CancellationToken.None);
        var service = new ProjectService(users, projects, tasks, new AccessGuard());
        var created = await service.CreateAsync("mgr-it", new("Atlas", "Delivery"), CancellationToken.None);
        db.Tasks.Add(new TaskItem { ProjectId = created.Id, Title = "Write API", StoryPoints = 5, Priority = 2 });
        await db.SaveChangesAsync();
        var loaded = await tasks.ListByProjectAsync(created.Id, CancellationToken.None);
        Assert.Single(loaded);
        Assert.True(await service.RiskForOwnerAsync(user.Id, CancellationToken.None) > 0);
        var totals = TaskQueryAggregator.PointsByStatus(loaded);
        Assert.Equal(5, totals["OPEN"]);
    }
}
