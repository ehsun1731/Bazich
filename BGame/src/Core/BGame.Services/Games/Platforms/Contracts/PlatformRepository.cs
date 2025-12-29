using BGame.Contracts;
using BGame.Entities.Games.Platforms;

namespace BGame.Services.Games.Platforms.Contracts;

public interface PlatformRepository : IRepository
{
    void Add(Platform platform);
    Task<bool> ExistsByTitle(string title);
    Task<bool> IdForGamerExists(int platformId);
    Task<bool> AllIdsForGamerExists(List<int> platformIds);
    Task<bool> AllIdsForGamenetExists(List<int> platformIds);
    Task<bool> AllIdsExists(List<int> platformIds);
    Task<bool> IdExists(int platformId);
}