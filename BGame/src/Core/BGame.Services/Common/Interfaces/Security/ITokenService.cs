using BGame.Services.Users.Contracts.DTOs.Response;

namespace BGame.Services.Common.Interfaces.Security;

public interface ITokenService
{
    string GenerateToken(BaseUserInformationDto user);
}