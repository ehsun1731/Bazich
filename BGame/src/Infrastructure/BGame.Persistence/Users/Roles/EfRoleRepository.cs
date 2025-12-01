using BGame.Entities.Users;
using BGame.Entities.Users.Roles;
using BGame.Persistence.DataContext;
using BGame.Services.Users.Roles.Contracts;
using Microsoft.EntityFrameworkCore;

namespace BGame.Persistence.Users.Roles;

public class EfRoleRepository(
    EfDataContext context)
    : RoleRepository
{
    private readonly DbSet<Role> _role = context.Set<Role>();

    public async Task<Role> FindGamerRoleId()
        => await _role
            .Where(r => r.Title == "Gamer")
            .FirstAsync();

    public async Task<Role> FindGamenetRole()
        => await _role
            .Where(r => r.Title == "Gamenet")
            .FirstAsync();
}