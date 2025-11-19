using BGame.Contracts;
using BGame.Entities.Games;

namespace BGame.Services.Games.Contracts;

public interface GameRepository : IRepository
{
    Task<Game?> FindById(int gameId);
    Task<bool> DoesExistById(int gameId);
    Task<bool> DoAllIdsExists(List<int> gameIds);
    void Add(Game game);
    Task<bool> ExistsByTitle(string title);
}