using BGame.Services.Gamenets.GamenetPlatformsPrices.Contracts;
using BGame.Services.UnitOfWorks;

namespace BGame.Services.Gamenets.GamenetPlatformsPrices;

public class GamenetPlatformsPriceAppService(
    UnitOfWork unitOfWork,
    GamenetPlatformsPriceRepository repository
    ) : GamenetPlatformsPriceService
{
    
}