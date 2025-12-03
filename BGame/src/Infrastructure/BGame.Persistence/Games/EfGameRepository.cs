using BGame.Entities.Games;
using BGame.Persistence.DataContext;
using BGame.Services.Common.Tools.StringsAndIntegers.StringNormalizer;
using BGame.Services.Games.Contracts;
using Microsoft.EntityFrameworkCore;

namespace BGame.Persistence.Games;

public class EfGameRepository(EfDataContext context) : GameRepository
{
    private readonly DbSet<Game> _games = context.Set<Game>();
    public async Task<Game?> FindById(int gameId)
        => await _games.FirstOrDefaultAsync(predicate: g => g.Id == gameId);
    

    public async Task<bool> DoesExistById(int gameId)
    => await _games.AnyAsync(predicate: g => g.Id == gameId);


    public async Task<bool> DoAllIdsExists(List<int> gameIds)
        => _ = await _games.Where(predicate: g =>
            gameIds.Contains(g.Id)).CountAsync() == gameIds.Count();

    public void Add(Game game)
        => _games.Add(game);


    public Task<bool> ExistsByTitle(string title)
    {
        title = title.NormalizeForCompare();

        return _games.AnyAsync(game =>
            game.Title.Trim().ToLower() == title
        );
    }
}