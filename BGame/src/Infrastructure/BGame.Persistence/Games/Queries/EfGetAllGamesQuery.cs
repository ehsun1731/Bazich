using BGame.Entities.Games;
using BGame.Persistence.DataContext;
using BGame.Services.Games.Contracts.DTOs.Response;
using BGame.Services.Games.Contracts.Queries;
using Microsoft.EntityFrameworkCore;

namespace BGame.Persistence.Games.Queries;

public class EfGetAllGamesQuery(EfDataContext context) : GetAllGamesQuery
{
    public async Task<List<GetAllGamesQueryDto>> Execute()
    {
        return await context.Set<Game>()
            .Select(g => new GetAllGamesQueryDto
            {
                Id = g.Id,
                Title = g.Title,
                Description = g.Description,
                Media = g.Media,
            })
            .ToListAsync();
    }
}