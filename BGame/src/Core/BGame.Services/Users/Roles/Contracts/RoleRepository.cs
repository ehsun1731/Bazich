using BGame.Contracts;
using BGame.Entities.Users.Roles;

namespace BGame.Services.Users.Roles.Contracts;

public interface RoleRepository :  IRepository
{
    Task<Role> FindGamerRoleId();
    Task<Role> FindGamenetRole();
}