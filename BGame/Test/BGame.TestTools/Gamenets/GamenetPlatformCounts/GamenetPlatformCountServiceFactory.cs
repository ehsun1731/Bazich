using BGame.Persistence.Gamenets;
using BGame.Persistence.Gamenets.GamenetPlatformCounts;
using BGame.Persistence.UnitOfWorks;
using BGame.Services.Gamenets.GamenetPlatformCounts;
using BGame.Services.Gamenets.GamenetPlatformCounts.Contracts;

namespace BGame.TestTools.Gamenets.GamenetPlatformCounts;

public static class GamenetPlatformCountServiceFactory
{
    public static GamenetPlatformCountService Generate(EfDataContext context)
    {
        var unitOfWork = new EfUnitOfWork(context);
        var repository = new EfGamenetPlatformCountRepository(context);
        var gamenetRepository = new EfGamenetRepository(context);
        return new GamenetPlatformCountAppService(
            unitOfWork,
            repository,
            gamenetRepository
        );
    }
}