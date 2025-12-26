using BGame.Persistence.Gamenets.GamenetPlatformsPrices;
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
        return new GamenetPlatformsPriceAppService(
            unitOfWork,
            repository);
    }
}