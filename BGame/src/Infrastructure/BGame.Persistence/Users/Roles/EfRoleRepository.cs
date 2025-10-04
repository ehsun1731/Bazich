using BGame.Persistence.DataContext;
using BGame.Services.Users.Roles.Contracts;

namespace BGame.Persistence.Users.Roles;

public class EfRoleRepository(
    EfDataContext context)
    : RoleRepository
{
}