using BGame.Entities.Gamenets.GamenetPlatformsPrices;
using BGame.Persistence.DataContext;
using BGame.Services.Gamenets.GamenetPlatformsPrices.Contracts;

namespace BGame.Persistence.Gamenets.GamenetPlatformsPrices;

public class EfGamenetPlatformsPriceRepository(
    EfDataContext context
) : GamenetPlatformsPriceRepository
{
    public void Add(GamenetPlatformsPrice gamenetPlatformsPrice)
        => context.Add(gamenetPlatformsPrice);
}