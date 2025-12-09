using BGame.Services.Users.Contracts.DTOs.Response;

namespace BGame.Services.Common.Interfaces.Security;

public interface ITokenService
{
    string OldGenerateToken(BaseUserInformationDto user);
    CreateAccessTokenResultDto CreateAccessToken(BaseUserInformationDto user, long deviceId);
    string CreateRefreshToken();
    string HashRefreshToken(string refreshToken);
}