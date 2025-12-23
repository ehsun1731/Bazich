using BGame.Entities.Gamenets;
using BGame.Entities.Gamenets.GamenetPlatformCounts;
using BGame.Entities.Gamenets.GamenetPlatformsPrices;
using BGame.Entities.Games.Platforms;
using BGame.Persistence.DataContext;
using BGame.Services.Gamenets.GamenetPlatformsPrices.Contracts.DTOs;
using BGame.Services.Gamenets.GamenetPlatformsPrices.Contracts.Queries;
using Microsoft.EntityFrameworkCore;

namespace BGame.Persistence.Gamenets.GamenetPlatformsPrices.Queries;

public class EfGetPlatformsPriceQuery(EfDataContext context)
    : GetPlatformsPriceQuery
{
    public async Task<List<GetPlatformsPriceQueryDto>> Execute(string gamenetUserId)
    {
        var query = await (from platformCount in context.Set<GamenetPlatformCount>()
            where platformCount.Gamenet.UserId == gamenetUserId
            join platform in context.Set<Platform>()
                on platformCount.PlatformId equals platform.Id
            join platformPrice in context.Set<GamenetPlatformsPrice>()
                on platformCount.Id equals platformPrice.GamenetPlatformCountId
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