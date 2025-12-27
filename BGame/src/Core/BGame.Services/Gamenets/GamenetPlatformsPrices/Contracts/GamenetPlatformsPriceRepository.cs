using BGame.Contracts;
using BGame.Entities.Gamenets.GamenetPlatformsPrices;

namespace BGame.Services.Gamenets.GamenetPlatformsPrices.Contracts;

public interface GamenetPlatformsPriceRepository : IRepository
{
    void Add(GamenetPlatformsPrice gamenetPlatformsPrice);
}