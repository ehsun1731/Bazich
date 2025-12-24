using BGame.Services.Common.Interfaces.Security.DTOs;
using BGame.Services.Users.Contracts.DTOs.Response;

namespace BGame.Services.Common.Interfaces.Security;

public interface ITokenService
{
    string OldGenerateToken(BaseUserInformationDto user);
    CreateAccessTokenResultDto CreateAccessToken(BaseUserInformationDto user, long deviceId);
    string CreateRefreshToken();
}