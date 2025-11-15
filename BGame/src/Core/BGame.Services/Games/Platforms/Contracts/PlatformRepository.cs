using BGame.Contracts;
using BGame.Entities.Games.Platforms;

namespace BGame.Services.Games.Platforms.Contracts;

public interface PlatformRepository : IRepository
{
    void Add(Platform platform);
    Task<bool> ExistsByTitle(string title);
    Task<bool> ExistsById(int platformId);
    Task<bool> DoAllIdsExists(List<int> platformIds);
}