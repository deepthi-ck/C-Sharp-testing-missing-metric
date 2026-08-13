using CSharpTesting.Application.Interfaces;
using CSharpTesting.Domain.Entities;
using CSharpTesting.Domain.Enums;
using CSharpTesting.Domain.Exceptions;

namespace CSharpTesting.Application.Services;

public sealed class AccessGuard
{
    public void RequireActive(UserAccount? user)
    {
        if (user is null || !user.Active)
        {
            throw new DomainException("inactive user");
        }
    }

    public bool CanManageProject(UserAccount user, long ownerId)
    {
        RequireActive(user);
        if (user.Role == Role.Admin)
        {
            return true;
        }

        return user.Role == Role.Manager && user.Id == ownerId;
    }

    public void AssertCanManageProject(UserAccount user, long ownerId)
    {
        if (!CanManageProject(user, ownerId))
        {
            throw new DomainException("not allowed to manage this project");
        }
    }
}
