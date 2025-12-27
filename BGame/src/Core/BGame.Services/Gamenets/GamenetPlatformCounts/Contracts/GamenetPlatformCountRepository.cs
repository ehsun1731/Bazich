using BGame.Contracts;
using BGame.Entities.Gamenets.GamenetPlatformCounts;

namespace BGame.Services.Gamenets.GamenetPlatformCounts.Contracts;

public interface GamenetPlatformCountRepository : IRepository
{
    Task<GamenetPlatformCount?> FindByGamenetIdAndPlatformId(int platformId, long gamenetId);
}