using BGame.Persistence.DataContext;
using BGame.Services.Gamenets.GamenetFacilities.Facilities.Contracts;

namespace BGame.Persistence.Gamenets.GamenetFacilities.Facilities;

public class EfFacilityRepository(EfDataContext context) : FacilityRepository
{
    
}