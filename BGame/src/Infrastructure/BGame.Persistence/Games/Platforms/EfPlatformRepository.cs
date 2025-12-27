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
        => await _platforms.AnyAsync(p => 
            p.Title.ToLower().Trim() == title.ToLower().Trim());

    public async Task<bool> IdForGamerExists(int platformId)
        => await _platforms.AnyAsync(_ => _.Id == platformId && _.ForGamer);

    public async Task<bool> AllIdsForGamerExists(List<int> platformIds)
        => await _platforms.Where(_ =>
               platformIds.Contains(_.Id) &&
               _.ForGamer).CountAsync() == platformIds.Count;

    public async Task<bool> AllIdsForGamenetExists(List<int> platformIds)
        => await _platforms.Where(_ =>
            platformIds.Contains(_.Id) &&
            _.ForGamenet).CountAsync() == platformIds.Count;

    public async Task<bool> AllIdsExists(List<int> platformIds)
        => await _platforms.Where(_ =>
            platformIds.Contains(_.Id)).CountAsync() == platformIds.Count;

    public async Task<bool> IdExists(int platformId)
     => await _platforms.AnyAsync(platform => 
         platform.Id == platformId);
    
}