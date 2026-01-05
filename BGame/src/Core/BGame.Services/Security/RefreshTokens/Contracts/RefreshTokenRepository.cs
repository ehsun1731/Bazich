using BGame.Contracts;
using BGame.Entities.Security.RefreshTokens;

namespace BGame.Services.Security.RefreshTokens.Contracts;

public interface RefreshTokenRepository : IRepository
{
    Task<RefreshToken?> FindByTokenHash(string tokenHashed);
    Task<RefreshToken?> FindLastActiveToken(long deviceId);
    void Add(RefreshToken token);
    Task<RefreshToken?> FindById(long id);
    Task<List<RefreshToken>> FindAllForDevice(long deviceId);
}