using BGame.Entities.Gamenets.GamenetPlatformCounts;
using BGame.Entities.Games.Platforms;
using BGame.Persistence.DataContext;
using BGame.Services.Gamenets.GamenetPlatformCounts.Contracts.DTOs.Queries;
using BGame.Services.Gamenets.GamenetPlatformCounts.Contracts.Queries;
using Microsoft.EntityFrameworkCore;

namespace BGame.Persistence.Gamenets.GamenetPlatformCounts.Queries;

public class EfGetGamenetPlatformsCountQuery(
    EfDataContext context)
    : GetGamenetPlatformsCountQuery
{
    public Task<List<GetGamenetPlatformsCountQueryDto>> Execute(
        string gamenetUserId)
    {
        var query = (
            from platform in context.Set<Platform>()
            join platformCount in context.Set<GamenetPlatformCount>()
                on platform.Id equals platformCount.PlatformId
                into platformCounts
            from platformCount in platformCounts.DefaultIfEmpty()
            where (platformCount == null ||
                  platformCount.Gamenet.UserId == gamenetUserId)
            select new GetGamenetPlatformsCountQueryDto()
            {
                Id = platform.Id,
                Title = platform.Title,
                Description = platform.Description,
                Media = platform.Media,
                Count = platformCount != null ? platformCount.SlotCount : 0
            }
        ).ToListAsync();
        return query;
    }
}