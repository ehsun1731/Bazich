using BGame.Entities.Games;
using BGame.Persistence.DataContext;
using BGame.Services.Games.Contracts;
using Microsoft.EntityFrameworkCore;

namespace BGame.Persistence.Games;

public class EfGameRepository(EfDataContext context) : IGameRepository
{
    public async Task<Game?> FindById(int gameId)
    {
        return await context.Set<Game>()
            .FirstOrDefaultAsync(g => g.Id == gameId);
    }

    public async Task<bool> DoesExistById(int gameId)
    {
        return await context.Set<Game>()
            .AnyAsync(g => g.Id == gameId);
    }
}