using BGame.Persistence.DataContext;
using BGame.Services.Gamenets.GamenetPlatformsPrices.Contracts;

namespace BGame.Persistence.Gamenets.GamenetPlatformsPrices;

public class EfGamenetPlatformsPriceRepository(
    EfDataContext context
    ) : GamenetPlatformsPriceRepository
{
    
}