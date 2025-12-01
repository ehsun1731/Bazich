using BGame.Contracts;
using BGame.Entities.Users;
using BGame.Entities.Users.Roles;

namespace BGame.Services.Users.Contracts;

public interface UserRepository : IRepository
{
    void Add(User user);
    Task<bool> UsernameExists(string username);

    Task<bool> GamerPhoneNumberExists(string phoneNumber);
    Task<User?> FindById(string userId);
    Task<User?> FindByUsernameWithRoles(string username);
    
    Task<bool> IdExists(string userId);
    Task<User?> FindByIdAsGamer(string userId);
    Task<bool> GamerUsernameExists(string username);
    Task<bool> GamerEmailExists(string email);
}