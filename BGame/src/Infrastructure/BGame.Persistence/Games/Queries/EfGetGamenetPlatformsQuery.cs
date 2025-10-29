using BGame.Entities.Games.Platforms;
using BGame.Persistence.DataContext;
using BGame.Services.Games.Contracts.DTOs;
using BGame.Services.Games.Contracts.DTOs.Response;
using BGame.Services.Games.Contracts.Queries;
using BGame.Services.Games.Platforms.Contracts.DTOs.Query;
using BGame.Services.Games.Platforms.Contracts.Queries;
using Microsoft.EntityFrameworkCore;

namespace BGame.Persistence.Games.Queries;

public class EfGetGamenetPlatformsQuery(EfDataContext context) : GetGamenetPlatformsQuery
{
    public async Task<List<GetGameNetPlatformsQueryDto>> Execute()
    {
        return await context.Set<Platform>()
            .Where(p => p.ForGamenet)
            .Select(_ => new GetGameNetPlatformsQueryDto
            {
                Id = _.Id,
                Title = _.Title,
                Description = _.Description,
                Media = _.Media,
            }).ToListAsync();
    }
}