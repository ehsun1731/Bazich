using BGame.Entities.Games.Platforms;
using BGame.Persistence.DataContext;
using BGame.Services.Games.Platforms.Contracts;
using Microsoft.EntityFrameworkCore;

namespace BGame.Persistence.Games.Platforms;

public class EfPlatformRepository (
    EfDataContext context) 
    : PlatformRepository
{
    private readonly DbSet<Platform> _platforms = context.Set<Platform>();
    public void Add(Platform platform)
        => _platforms.Add(platform);

    public async Task<bool> ExistsByTitle(string title)
        => await _platforms.AnyAsync(p => p.Title == title);

    public async Task<bool> ExistsById(int platformId)
        => await _platforms.AnyAsync(_ => _.Id == platformId);

    public async Task<bool> DoAllIdsExists(List<int> platformIds)
        => await _platforms.Where(_ =>
            platformIds.Contains(_.Id)).CountAsync() == platformIds.Count;
}