using BGame.Contracts;
using BGame.Entities.Games;

namespace BGame.Services.Games.Contracts;

public interface GameRepository : IRepository
{
    Task<Game?> FindById(int gameId);
    Task<bool> IdExists(int gameId);
    Task<bool> AllIdsExists(List<int> gameIds);
    void Add(Game game);
    Task<bool> TitleExists(string title);
}