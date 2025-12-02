using BGame.Contracts;
using BGame.Services.Users.Contracts.DTOs.Query;
using BGame.Services.Users.Contracts.DTOs.Request;
using BGame.Services.Users.Contracts.DTOs.Response;

namespace BGame.Services.Users.Contracts;

public interface UserService : IService
{
    Task<string> AddGamerUser(AddGamerUserDto dto);
    Task<BaseUserInformationDto> AddGamerRole(string responseId);
    Task<FindUserResponseDto> FindByUsername(string username);
    Task<BaseUserInformationDto> AddGamenetRole(string userId);
    Task UpdateGamerUser(string userId, UpdateGamerUserDto dto);
    Task<string> AddGamenetUser(AddGamenetUserDto dto);
}