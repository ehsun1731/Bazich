using BGame.Contracts;
using BGame.Entities.Gamenets;
using BGame.Entities.Gamenets.GamenetFacilities;
using BGame.Entities.Gamenets.GamenetFacilities.Facilities;
using BGame.Entities.Gamenets.GamenetProperties;

namespace BGame.Services.Gamenets.Contracts;

public interface GamenetRepository : IRepository
{
    void Add(Gamenet gamenet);
    Task<bool> LicenceExists(string licence);
    Task<Gamenet?> FindByUserId(string userId);
   Task <Gamenet?> FindWithFacilitiesById(long id);
   Task<bool> VipPlatformsPriceExists(long id);
   Task<bool> IdExists(long id);
   Task<Gamenet?> FindById(long id);
}