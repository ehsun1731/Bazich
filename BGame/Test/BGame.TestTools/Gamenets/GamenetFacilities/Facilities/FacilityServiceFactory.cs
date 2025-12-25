using BGame.Persistence.Gamenets;
using BGame.Persistence.Gamenets.GamenetFacilities.Facilities;
using BGame.Persistence.UnitOfWorks;
using BGame.Services.Gamenets.Contracts;
using BGame.Services.Gamenets.GamenetFacilities.Facilities;
using BGame.Services.Gamenets.GamenetFacilities.Facilities.Contracts;

namespace BGame.TestTools.Gamenets.GamenetFacilities.Facilities;

public static class FacilityServiceFactory
{
    public static FacilityService Generate(
        EfDataContext context,
        FacilityRepository? repository = null,
        GamenetRepository? gamenetRepository = null
    )
    {
        var unitOfWork = new EfUnitOfWork(context);
        repository ??= new EfFacilityRepository(context);
        gamenetRepository ??= new EfGamenetRepository(context);
        return new FacilityAppService(
            unitOfWork,
            repository,
            gamenetRepository
        );
    }
}