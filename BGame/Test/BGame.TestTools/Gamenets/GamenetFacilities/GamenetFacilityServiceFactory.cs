using BGame.Persistence.Gamenets;
using BGame.Persistence.Gamenets.GamenetFacilities;
using BGame.Persistence.Gamenets.GamenetFacilities.Facilities;
using BGame.Persistence.UnitOfWorks;
using BGame.Services.Gamenets.Contracts;
using BGame.Services.Gamenets.GamenetFacilities;
using BGame.Services.Gamenets.GamenetFacilities.Contracts;

namespace BGame.TestTools.Gamenets.GamenetFacilities;

public static class GamenetFacilityServiceFactory
{
    public static GamenetFacilityService Generate(
        EfDataContext context,
        GamenetFacilityRepository? repository = null,
        GamenetRepository? gamenetRepository = null
    )
    {
        var unitOfWork = new EfUnitOfWork(context);
        repository ??= new EfGamenetFacilityRepository(context);
        gamenetRepository ??= new EfGamenetRepository(context);
        var facilityRepository = new EfFacilityRepository(context);
        return new GamenetFacilityAppService(
            unitOfWork,
            repository,
            gamenetRepository,
            facilityRepository
        );
    }
}