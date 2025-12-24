using BGame.Services.Gamenets.GamenetFacilities.Facilities.Contracts;
using BGame.Services.UnitOfWorks;

namespace BGame.Services.Gamenets.GamenetFacilities.Facilities;

public class FacilityAppService(
    UnitOfWork unitOfWork,
    FacilityRepository facilityRepository
    ) : FacilityService
{
    
}