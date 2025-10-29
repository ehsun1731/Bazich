using BGame.Entities.Games.Platforms;
using BGame.Persistence.DataContext;
using BGame.Services.Games.Contracts.DTOs.Response;
using BGame.Services.Games.Contracts.Queries;
using BGame.Services.Games.Platforms.Contracts.DTOs.Query;
using BGame.Services.Games.Platforms.Contracts.Queries;
using Microsoft.EntityFrameworkCore;

namespace BGame.Persistence.Games.Queries;

public class EfGetGamerPlatformsQuery(EfDataContext context) : GetGamerPlatformsQuery
{
    public async Task<List<GetGamerPlatformsQueryDto>> Execute()
    {
        return await context.Set<Platform>()
            .Where(p => p.ForGamer)
            .Select(_ => new GetGamerPlatformsQueryDto
            {
                Id = _.Id,
                Title = _.Title,
                Description = _.Description,
                Media = _.Media,
            }).ToListAsync();
    }

   

   
}