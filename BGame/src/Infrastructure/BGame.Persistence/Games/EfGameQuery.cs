using BGame.Entities.Games;
using BGame.Entities.Games.Platforms;
using BGame.Persistence.DataContext;
using BGame.Services.Games.Contracts;
using BGame.Services.Games.Contracts.DTOs.Response;
using Microsoft.EntityFrameworkCore;

namespace BGame.Persistence.Games;

public class EfGameQuery(EfDataContext context) : GameQuery
{
    public async Task<List<GetGamerPlatformsDto>> GetGamerPlatforms()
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

    public async Task<List<GetGameNetPlatformsDto>> GetGameNetPlatforms()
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

    public async Task<List<GetAllGamesDto>> GetAllGames()
    {
        return await context.Set<Game>()
            .Select(g => new GetAllGamesDto
            {
                Id = g.Id,
                Title = g.Tile,
                Description = g.Description,
                Media = g.Media,
            })
            .ToListAsync();
    }
}