using BGame.Entities.Games;
using BGame.Entities.Games.Platforms;
using BGame.Persistence.DataContext;
using BGame.Services.Games.Contracts;
using BGame.Services.Games.Contracts.DTOs.Response;
using BGame.Services.Games.Contracts.Queries;
using Microsoft.EntityFrameworkCore;

namespace BGame.Persistence.Games;

public class EfGetGetGamerPlatformsQuery(EfDataContext context) : GetGamerPlatformsQuery
{
    public async Task<List<GetGamerPlatformsDto>> Execute()
    {
        return await context.Set<Platform>()
            .Where(p => p.ForGamer == true)
            .Select(_ => new GetGamerPlatformsDto
            {
                Id = _.Id,
                Title = _.Title,
                Description = _.Description,
                Media = _.Media,
            }).ToListAsync();
    }

   

   
}