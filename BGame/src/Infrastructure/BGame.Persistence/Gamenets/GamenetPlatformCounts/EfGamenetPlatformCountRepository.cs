using BGame.Entities.Gamenets.GamenetPlatformCounts;
using BGame.Persistence.DataContext;
using BGame.Services.Gamenets.GamenetPlatformCounts.Contracts;
using Microsoft.EntityFrameworkCore;

namespace BGame.Persistence.Gamenets.GamenetPlatformCounts;

public class EfGamenetPlatformCountRepository(
    EfDataContext context
    ) : GamenetPlatformCountRepository
{
    public async Task<GamenetPlatformCount?> FindByGamenetIdAndPlatformId(
        int platformId, long gamenetId)
        => await context.Set<GamenetPlatformCount>()
            .Where(platformCount =>
                platformCount.GamenetId == gamenetId &&
                platformCount.PlatformId == platformId
                ).FirstOrDefaultAsync();
}