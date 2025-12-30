using BGame.Entities.Gamenets.GamenetPlatformCounts;
using BGame.Persistence.DataContext;
using BGame.Services.Gamenets.GamenetPlatformCounts.Contracts;
using BGame.Services.Gamenets.GamenetPlatformCounts.Contracts.DTOs.Responses;
using Microsoft.EntityFrameworkCore;

namespace BGame.Persistence.Gamenets.GamenetPlatformCounts;

public class EfGamenetPlatformCountRepository(EfDataContext context) : GamenetPlatformCountRepository
{
    private readonly DbSet<GamenetPlatformCount> _platformCounts =
        context.Set<GamenetPlatformCount>();

    public async Task<List<GetMinLimitSlotCountDto>>
        GetMinLimitSlotCountByGamenetId(long gamenetId)
        => await _platformCounts.Where(_ => _.GamenetId == gamenetId)
            .Select(_ => new GetMinLimitSlotCountDto
            {
                PlatformId = _.PlatformId,
                MinLimitSlotCount = _.PlatformsPrices.Sum(_ => _.Count)
            }).ToListAsync();

    public async Task<List<GamenetPlatformCount>> FindAllByGamenetId(
        long gamenetId)
        => await _platformCounts.Where(_ => _.GamenetId == gamenetId)
            .ToListAsync();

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

    public async Task<int> GetRemainingCountById(long id)
        => await _platformCounts
            .Where(platformCount => platformCount.Id == id)
            .Select(_ =>
                _.SlotCount - _.PlatformsPrices.Sum(_ => _.Count))
            .FirstOrDefaultAsync();
}