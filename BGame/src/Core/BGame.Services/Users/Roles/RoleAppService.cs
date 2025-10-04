using BGame.Services.UnitOfWorks;
using BGame.Services.Users.Roles.Contracts;

namespace BGame.Services.Users.Roles;

public class RoleAppService(
    UnitOfWork unitOfWork,
    RoleRepository repository)
    : RoleService
{
}