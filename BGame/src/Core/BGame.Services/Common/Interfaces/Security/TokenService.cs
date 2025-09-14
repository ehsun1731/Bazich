using BGame.Services.Users.Contracts.DTOs.Response;

namespace BGame.Services.Common.Interfaces.Security;

public interface TokenService
{
    string GenerateToken(BaseUserInformationDto user);
}