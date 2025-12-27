using BGame.Entities.Gamenets.GamenetPlatformCounts;
using BGame.Entities.Games.Platforms;
using BGame.Persistence.DataContext;
using BGame.Services.Gamenets.GamenetPlatformCounts.Contracts.DTOs.Queries;
using BGame.Services.Gamenets.GamenetPlatformCounts.Contracts.Queries;
using Microsoft.EntityFrameworkCore;

namespace BGame.Persistence.Gamenets.GamenetPlatformCounts.Queries;

public class EfGetRemainingGamenetPlatformCountsQuery(
    EfDataContext context
) : GetRemainingGamenetPlatformCountsQuery
{
    public async Task<List<GetRemainingGamenetPlatformCountsQueryDto>> Execute(
        long gamenetId)
    {
        var query = await (
            from platformCount in context.Set<GamenetPlatformCount>()
            where platformCount.GamenetId == gamenetId
            join platform in context.Set<Platform>()
                on platformCount.PlatformId equals platform.Id
            select new GetRemainingGamenetPlatformCountsQueryDto()
            {
                Id = platform.Id,
                Title = platform.Title,
                Description = platform.Description,
                Media = platform.Media,
                RemainingCount = platformCount.SlotCount -
                                 platformCount.PlatformsPrices.Sum(pp =>
                                     pp.Count)
            }
        ).ToListAsync();
        return query;
    }
}