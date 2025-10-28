using BGame.Entities.Games.Platforms;
using BGame.Persistence.DataContext;
using BGame.Services.Games.Contracts.DTOs;
using BGame.Services.Games.Contracts.DTOs.Response;
using BGame.Services.Games.Contracts.Queries;
using Microsoft.EntityFrameworkCore;

namespace BGame.Persistence.Games.Queries;

public class EfGetGameNetPlatformsQuery(EfDataContext context) : GetGameNetPlatformsQuery
{
    public async Task<List<GetGameNetPlatformsDto>> Execute()
    {
        return await context.Set<Platform>()
            .Where(p => p.ForGamenet == true)
            .Select(_ => new GetGameNetPlatformsDto
            {
                Id = _.Id,
                Title = _.Title,
                Description = _.Description,
                Media = _.Media,
            }).ToListAsync();
    }
}