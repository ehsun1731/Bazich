using BGame.Contracts;

namespace BGame.Services.Gamenets.GamenetFacilities.Facilities.Contracts;

public interface FacilityRepository : IRepository
{
    Task<int> FindIdByTitle(string facilitytitle);
}