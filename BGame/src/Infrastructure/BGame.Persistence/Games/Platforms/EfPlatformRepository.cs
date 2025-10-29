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
}