using BGame.Persistence.Games.Platforms;
using BGame.Persistence.UnitOfWorks;
using BGame.Services.Games.Platforms;
using BGame.Services.Games.Platforms.Contracts;

namespace BGame.TestTools.Games.Platforms;

public static class PlatformServiceFactory
{
    public static PlatformService Generate(
        EfDataContext context,
        PlatformRepository? repository = null)
    {
        repository ??= new EfPlatformRepository(context);
        var unitOfWork = new EfUnitOfWork(context);
        return new PlatformAppService(unitOfWork, repository);
    }
}