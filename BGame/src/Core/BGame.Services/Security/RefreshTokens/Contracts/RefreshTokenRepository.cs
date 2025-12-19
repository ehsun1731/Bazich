using BGame.Contracts;
using BGame.Entities.Security.RefreshTokens;
using BGame.Services.Common.Interfaces.DateTimes;


namespace BGame.Services.Security.RefreshTokens.Contracts;

public interface RefreshTokenRepository : IRepository
{
    Task<RefreshToken?> FindByTokenHash(string tokenHashed);
    Task<RefreshToken?> FindLastActiveToken(long deviceId);
    void Add(RefreshToken token);
    Task<RefreshToken?> FindById(long id);
    Task<List<RefreshToken>> FindAllForDevice(long deviceId);
    Task<List<RefreshToken>> FindExpiredOrRevoked(DateTime date);
    void RemoveRange(List<RefreshToken> tokens);
}