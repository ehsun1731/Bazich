using BGame.Entities.Gamenets;
using BGame.Entities.Gamenets.GamenetPlatformCounts;
using BGame.Entities.Gamenets.GamenetPlatformsPrices;
using BGame.Entities.Games.Platforms;
using BGame.Persistence.DataContext;
using BGame.Services.Gamenets.GamenetPlatformsPrices.Contracts.DTOs;
using BGame.Services.Gamenets.GamenetPlatformsPrices.Contracts.DTOs.Queries;
using BGame.Services.Gamenets.GamenetPlatformsPrices.Contracts.Queries;
using Microsoft.EntityFrameworkCore;

namespace BGame.Persistence.Gamenets.GamenetPlatformsPrices.Queries;

public class EfGetPlatformsPriceQuery(EfDataContext context)
    : GetPlatformsPriceQuery
{
    public async Task<List<GetPlatformsPriceQueryDto>> Execute(long gamenetId)
    {
        var query = await (
            from platformPrice in context.Set<GamenetPlatformsPrice>()
            where platformPrice.GamenetPlatformCount.GamenetId == gamenetId
            join platform in context.Set<Platform>()
                on platformPrice.GamenetPlatformCount.PlatformId equals platform.Id
            select new GetPlatformsPriceQueryDto()
            {
                Id = platformPrice.Id,
                Title = platformPrice.Title,
                Media = platform.Media,
                PricePerHour = platformPrice.PricePerHour,
                IsVip = platformPrice.IsVip
            }).ToListAsync();
        return query;
    }
}