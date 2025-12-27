using BGame.Persistence.Gamenets;
using BGame.Persistence.Gamenets.GamenetPlatformCounts;
using BGame.Persistence.Gamenets.GamenetPlatformCounts.Queries;
using BGame.Persistence.Gamenets.GamenetPlatformsPrices;
using BGame.Persistence.Games.Platforms;
using BGame.Persistence.UnitOfWorks;
using BGame.Services.Gamenets.GamenetPlatformsPrices;
using BGame.Services.Gamenets.GamenetPlatformsPrices.Contracts;

namespace BGame.TestTools.Gamenets.GamenetPlatformsPrices;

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