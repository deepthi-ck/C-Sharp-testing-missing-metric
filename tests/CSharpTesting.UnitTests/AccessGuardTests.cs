using CSharpTesting.Application.Services;
using CSharpTesting.Domain.Entities;
using CSharpTesting.Domain.Enums;
using CSharpTesting.Domain.Exceptions;

namespace CSharpTesting.UnitTests;

public sealed class AccessGuardTests
{
    private readonly AccessGuard _guard = new();

    [Fact]
    public void AdminCanManageAnyProject()
    {
        var admin = new UserAccount { Id = 1, Role = Role.Admin, Active = true };
        Assert.True(_guard.CanManageProject(admin, 99));
    }

    [Fact]
    public void ManagerOwnsOnlyTheirProject()
    {
        var manager = new UserAccount { Id = 7, Role = Role.Manager, Active = true };
        Assert.True(_guard.CanManageProject(manager, 7));
        Assert.Throws<DomainException>(() => _guard.AssertCanManageProject(manager, 8));
    }

    [Fact]
    public void InactiveUsersAreRejected()
    {
        Assert.Throws<DomainException>(() => _guard.RequireActive(null));
        Assert.Throws<DomainException>(() => _guard.RequireActive(new UserAccount { Active = false }));
    }
}
