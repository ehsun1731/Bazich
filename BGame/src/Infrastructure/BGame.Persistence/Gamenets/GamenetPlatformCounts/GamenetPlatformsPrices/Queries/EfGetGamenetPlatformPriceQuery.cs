using BGame.Entities.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices;
using BGame.Entities.Games.Platforms;
using BGame.Persistence.DataContext;
using BGame.Services.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices.
    Contracts.DTOs.Queries;
using BGame.Services.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices.
    Contracts.Queries;
using Microsoft.EntityFrameworkCore;

namespace
    BGame.Persistence.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices.
    Queries;

public class EfGetGamenetPlatformPriceQuery(
    EfDataContext context
) : GetGamenetPlatformPriceQuery
{
    public async Task<GetGamenetPlatformPriceQueryDto?> Execute(long id)
    {
        var query = await (
            from platformPrice in context.Set<GamenetPlatformsPrice>()
            where platformPrice.Id == id
            join platform in context.Set<Platform>()
                on platformPrice.GamenetPlatformCount.PlatformId equals platform.Id
            select new GetGamenetPlatformPriceQueryDto()
            {
                Id = platformPrice.Id,
                Title = platformPrice.Title,
                Media = platform.Media,
                PricePerHour = platformPrice.PricePerHour,
                IsVip = platformPrice.IsVip,
                Count = platformPrice.Count,

            }
        ).FirstOrDefaultAsync();
            return query;
    }
}