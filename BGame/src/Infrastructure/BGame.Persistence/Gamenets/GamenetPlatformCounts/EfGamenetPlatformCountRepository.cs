using BGame.Entities.Gamenets.GamenetPlatformCounts;
using BGame.Persistence.DataContext;
using BGame.Services.Gamenets.GamenetPlatformCounts.Contracts;
using BGame.Services.Gamenets.GamenetPlatformCounts.Contracts.DTOs.Responses;
using Microsoft.EntityFrameworkCore;

namespace BGame.Persistence.Gamenets.GamenetPlatformCounts;

public class EfGamenetPlatformCountRepository(
    EfDataContext context
    ) : GamenetPlatformCountRepository
{
    public async Task<GetIdAndRemainingCountDto?>
        GetIdAndRemainingCountByGamenetIdAndPlatformId(
            int platformId,
            long gamenetId)
        => await context.Set<GamenetPlatformCount>()
            .Where(platformCount =>
                platformCount.GamenetId == gamenetId &&
                platformCount.PlatformId == platformId
            )
            .Select(_ => new GetIdAndRemainingCountDto
            {
                PlatformCountId = _.Id,
                RemainingCount =
                    _.SlotCount - _.PlatformsPrices.Sum(_ => _.Count)
            })
            .FirstOrDefaultAsync();
}