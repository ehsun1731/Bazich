using BGame.Contracts;
using BGame.Entities.Users;
using BGame.Entities.Users.Roles;
using BGame.Services.Users.Contracts.DTOs.Response;

namespace BGame.Services.Users.Contracts;

public interface UserRepository : IRepository
{
    void Add(User user);
    Task<bool> UsernameExists(string username);

    Task<bool> GamerPhoneNumberExists(string phoneNumber);
    Task<User?> FindByIdWithRoleDetails(string id);
    Task<User?> FindByUsernameWithRoles(string username);
    
    Task<bool> IdExists(string id);
    Task<User?> FindByIdAsGamer(string id);
    Task<bool> GamerUsernameExists(string username);
    Task<bool> GamerEmailExists(string email);
    Task<User?> FindById(string id);
    Task<bool> GamenetNationalCodeExists(string nationalCode);
    Task<bool> GamenetPhoneNumberExists(string phoneNumber);
    Task<bool> GamenetEmailExists(string phoneNumber);
    Task<bool> IdBlocked(string userId);
    Task<User?> FindGamerByUsernameWithRoles(string username);
    Task<User?> FindGamenetByUsernameWithRoles(string username);
    Task<BaseUserInformationDto?> GetUserBasicInfo(string userId);
}