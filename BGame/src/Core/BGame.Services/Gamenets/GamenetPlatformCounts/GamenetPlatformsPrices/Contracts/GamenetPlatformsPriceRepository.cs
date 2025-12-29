using BGame.Contracts;
using BGame.Entities.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices;

namespace BGame.Services.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices.Contracts;

public interface GamenetPlatformsPriceRepository : IRepository
{
    void Add(GamenetPlatformsPrice gamenetPlatformsPrice);
    Task<bool> TitleExists(string title,long gamenetId);
    Task <GamenetPlatformsPrice?>FindById(long platformPriceId);
    void Delete(GamenetPlatformsPrice platformPrice);
}