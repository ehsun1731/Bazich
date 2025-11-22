using BGame.Contracts;
using BGame.Entities.Gamers;

namespace BGame.Services.Gamers.Contracts;

public interface GamerRepository : IRepository
{
    void Add(Gamer gamer);
    Task<Gamer> FindByUserId(string userId);
    Task<bool> ExistsById(long gamerId);
}