using BGame.Contracts;
using BGame.Entities.Gamenets.GamenetFacilities;

namespace BGame.Services.Gamenets.GamenetFacilities.Contracts;

public interface GamenetFacilityRepository : IRepository
{
    Task Add(GamenetFacility gamenetFacility);
    Task<bool> VipFacilityExists(int vipFacilityId, long gamenetId);
}