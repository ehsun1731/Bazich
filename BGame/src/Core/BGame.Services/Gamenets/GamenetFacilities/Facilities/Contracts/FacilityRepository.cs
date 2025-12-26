using BGame.Contracts;

namespace BGame.Services.Gamenets.GamenetFacilities.Facilities.Contracts;

public interface FacilityRepository : IRepository
{
    Task<int> FindIdByTitle(string facilityTitle);
    Task<bool> AllIdsExists(List<int> facilityIds);
}