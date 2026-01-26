using BGame.Entities.Security.RefreshTokens;
using BGame.Entities.Users;
using BGame.Persistence.DataContext;
using BGame.Services.Security.RefreshTokens;
using BGame.Services.Security.RefreshTokens.Contracts;
using BGame.Services.Security.RefreshTokens.Contracts.DTOs.Response;
using Microsoft.EntityFrameworkCore;

namespace BGame.Persistence.Security.refreshTokens;

public class EfRefreshTokenRepository (
    EfDataContext context)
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

    public async Task<GetValidateRefreshTokenDataDto?>
        FindByTokenHashWithValidateData(string hashed)
    {
        var response = await (
            from refreshToken in _refreshTokens
            where refreshToken.TokenHashed == hashed
            join user in context.Set<User>()
                on refreshToken.Device.UserId equals user.Id
             select new GetValidateRefreshTokenDataDto()
        {
            RefreshTokenId = refreshToken.Id,
            DeviceId = refreshToken.DeviceId,
            ExpiresAt = refreshToken.ExpiresAt,
            RevokeAt = refreshToken.RevokedAt,
            UserId = user.Id,
        }).FirstOrDefaultAsync();
        return response;
    }

    public Task<bool> ExistsByPlainToken(string plainToken)
    => _refreshTokens.AnyAsync(_ => _.TokenHashed == plainToken);
}