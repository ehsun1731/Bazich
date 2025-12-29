using BGame.Persistence.DataContext;
using BGame.Services.Gamenets.GamenetFacilities.Contracts;

namespace BGame.Persistence.Gamenets.GamenetFacilities;

public class EfGamenetFacilityRepository (
    EfDataContext context) 
    : GamenetFacilityRepository
{
    
}