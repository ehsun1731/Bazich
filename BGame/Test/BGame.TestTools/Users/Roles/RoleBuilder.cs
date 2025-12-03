using BGame.Entities.Users;
using BGame.Entities.Users.Roles;

namespace BGame.TestTools.Users.Roles;

public class RoleBuilder
{
    private readonly Role _role;

    public RoleBuilder()
    {
        _role = new Role()
        {
            Title = "Batman"
        };
    }

    public RoleBuilder WithTitle(string title)
    {
        _role.Title = title;
        return this;
    }

    public RoleBuilder WithUserIds(List<string> userIds)
    {
        _role.UserRoles = userIds.Select(_ => new UserRole()
        {
            UserId = _
        }).ToHashSet();
        return this;
    }

    public Role Build()
    {
        return _role;
    }
}