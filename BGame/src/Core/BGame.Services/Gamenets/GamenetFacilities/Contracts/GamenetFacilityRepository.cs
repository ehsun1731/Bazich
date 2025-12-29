using BGame.Contracts;
using BGame.Entities.Gamenets.GamenetFacilities;

namespace BGame.Services.Gamenets.GamenetFacilities.Contracts;

public interface GamenetFacilityRepository : IRepository
{
    void Add(GamenetFacility gamenetFacility);
    Task<bool> UsedByGamenet(int vipFacilityId, long gamenetId);
}