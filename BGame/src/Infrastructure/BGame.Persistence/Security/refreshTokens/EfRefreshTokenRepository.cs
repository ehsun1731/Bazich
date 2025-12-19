using BGame.Entities.Security.RefreshTokens;
using BGame.Infrastructure.DateTimes.Services;
using BGame.Persistence.DataContext;
using BGame.Services.Common.Interfaces.DateTimes;
using BGame.Services.Security.RefreshTokens;
using BGame.Services.Security.RefreshTokens.Contracts;
using Microsoft.EntityFrameworkCore;

namespace BGame.Persistence.Security.refreshTokens;

public class EfRefreshTokenRepository (
    EfDataContext context
    )
    : RefreshTokenRepository
{
    private readonly DbSet<RefreshToken> _refreshTokens =
        context.Set<RefreshToken>();

    public async Task<RefreshToken?> FindByTokenHash(string tokenHashed)
        => await _refreshTokens.FirstOrDefaultAsync(x =>
            x.TokenHashed == tokenHashed);

    public async Task<RefreshToken?> FindLastActiveToken(long deviceId)
        => await _refreshTokens
            .Where(x => x.DeviceId == deviceId && x.RevokedAt == null)
            .OrderByDescending(x => x.CreatedAt)
            .FirstOrDefaultAsync();

    public void Add(RefreshToken token)
        => _refreshTokens.Add(token);

    public async Task<RefreshToken?> FindById(long id)
        => await _refreshTokens.FirstOrDefaultAsync(_ => _.Id == id);

    public async Task<List<RefreshToken>> FindAllForDevice(long deviceId)
        => await _refreshTokens
            .Where(x => x.DeviceId == deviceId && x.RevokedAt == null)
            .ToListAsync();

     public async Task<List<RefreshToken>> FindExpiredOrRevoked(DateTime date)
        => await _refreshTokens
            .Where(x =>
                x.ExpiresAt <= date ||
                (x.RevokedAt != null && x.RevokedAt <= date.AddDays(-7)))
            .ToListAsync();

    public void RemoveRange(List<RefreshToken> tokens)
        => _refreshTokens.RemoveRange(tokens);
}