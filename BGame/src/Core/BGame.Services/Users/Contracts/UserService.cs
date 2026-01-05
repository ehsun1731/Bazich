using BGame.Contracts;
using BGame.Services.Users.Contracts.DTOs.Query;
using BGame.Services.Users.Contracts.DTOs.Request;
using BGame.Services.Users.Contracts.DTOs.Response;

namespace BGame.Services.Users.Contracts;

public interface UserService : IService
{
    Task<string> AddGamerUser(AddGamerUserDto dto);
    Task<BaseUserInformationDto> AddGamerRole(string id);
    Task<FindUserResponseDto> FindByUsername(string username);
    Task<BaseUserInformationDto> AddGamenetRole(string id, long gamenetId); 
    Task UpdateGamerUser(string userId, UpdateGamerUserDto dto);
    Task CompleteProfile(string id);
    Task<string> AddGamenetUser(AddGamenetUserDto dto);
    Task<BaseUserInformationWithHashedPasswordDto>
        CreateGamerBasicInfoWithHashedPassword(string username,
            string password);

    Task<BaseUserInformationWithHashedPasswordDto> CreateGamenetBasicInfoWithHashedPassword(string username, string password);
}