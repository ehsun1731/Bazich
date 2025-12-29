using BGame.Persistence.Gamenets;
using BGame.Persistence.Gamenets.GamenetPlatformCounts;
using BGame.Persistence.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices;
using BGame.Persistence.Games.Platforms;
using BGame.Persistence.UnitOfWorks;
using BGame.Services.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices;
using BGame.Services.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices.Contracts;

namespace BGame.TestTools.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices;

public static class GamenetPlatformsPriceServiceFactory
{
    public static GamenetPlatformsPriceService Generate(
        EfDataContext context,
        GamenetPlatformsPriceRepository? repository = null)
    {
        var unitOfWork = new EfUnitOfWork(context);
        repository ??= new EfGamenetPlatformsPriceRepository(context);
        var CountRepository = new EfGamenetPlatformCountRepository(context);
        var platformRepository = new EfPlatformRepository(context);
        var gamenetRepository = new EfGamenetRepository(context);
        return new GamenetPlatformsPriceAppService(
            unitOfWork,
            repository,
            CountRepository,
            gamenetRepository,
            platformRepository);
    }
}