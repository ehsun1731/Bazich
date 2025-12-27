using BGame.Contracts;
using BGame.Entities.Gamenets;

namespace BGame.Services.Gamenets.Contracts;

public interface GamenetRepository : IRepository
{
    void Add(Gamenet gamenet);
    Task<bool> LicenceExists(string licence);
    Task<Gamenet?> FindByUserId(string userId);
    Task<bool> IdExists(long gamenetId);
}