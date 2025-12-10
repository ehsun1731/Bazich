using BGame.Contracts;
using BGame.Entities.Security.RefreshTokens;

namespace BGame.Services.Security.RefreshTokens.Contracts;

public interface RefreshTokenService : IService
{
    // Task CreateAsync(string hashedToken, long deviceId, string createdByIp);
    // Task<RefreshToken?> ValidateAsync(string refreshTokenPlain, long deviceId, string ip);
    // Task RevokeAsync(long tokenId, string reason, string? revokedByIp);
    // Task RevokeAllForDeviceAsync(long deviceId, string reason);
}