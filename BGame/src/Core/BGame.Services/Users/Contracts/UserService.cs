using BGame.Contracts;
using BGame.Services.Users.Contracts.DTOs.Query;
using BGame.Services.Users.Contracts.DTOs.Request;
using BGame.Services.Users.Contracts.DTOs.Response;

namespace BGame.Services.Users.Contracts;

public interface UserService : IService
{
    Task<string> Add(AddUserDto dto);
    Task<BaseUserInformationDto> AddGamerRole(string responseId);
    Task<FindUserResponseDto> FindByUsername(string username);
    Task<BaseUserInformationDto> AddGamenetRole(string userId);
    Task<IsGamerPhoneNumberExistsDto> IsGamerPhoneNumberExists(string phoneNumber);
    Task<DoesGamerEmailExistsDto> DoesGamerEmailExists(string email);
    Task<DoesGamerUserNameExistsDto> DoesGamerUserNameExists(string userName);
}