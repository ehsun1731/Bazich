using BGame.Contracts;
using BGame.Entities.Security.RefreshTokens;
using BGame.Services.Security.RefreshTokens.Contracts.DTOs.Request;

namespace BGame.Services.Security.RefreshTokens.Contracts;

public interface RefreshTokenService : IService
{
    Task Add(long userDeviceId, AddRefreshTokenDto dto);
    Task<long> Validate(string plainToken, long userDeviceId);
    Task Revoke(long id, RevokeRefreshTokenDto dto);
    Task RevokeAllForDevice(long userDeviceId, RevokeAllForDeviceDto dto);
}