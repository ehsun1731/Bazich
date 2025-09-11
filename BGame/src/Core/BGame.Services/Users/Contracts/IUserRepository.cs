using BGame.Contracts;
using BGame.Entities.Users;
using BGame.Entities.Users.Roles;
using BGame.Entities.Users.UserRoles;

namespace BGame.Services.Users.Contracts;

public interface IUserRepository : IRepository
{
    Task Add(User user);
    Task<bool> IsExistByUsername(string username);
    Task<Role> FindGamerRole();
    Task<bool> IsExistByPhoneNumber(string phoneNumber);
    Task<User?> FindById(string userId);
    Task<User?> FindByUsername(string username);
}