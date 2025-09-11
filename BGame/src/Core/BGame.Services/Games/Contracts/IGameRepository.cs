using BGame.Contracts;
using BGame.Entities.Games;

namespace BGame.Services.Games.Contracts;

public interface IGameRepository : IRepository
{
    Task<Game?> FindById(int gameId);
    Task<bool> DoesExistById(int gameId);
}