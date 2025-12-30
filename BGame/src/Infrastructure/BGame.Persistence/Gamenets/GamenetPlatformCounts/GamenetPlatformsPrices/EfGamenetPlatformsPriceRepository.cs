using BGame.Entities.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices;
using BGame.Persistence.DataContext;
using BGame.Services.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices.Contracts;
using Microsoft.EntityFrameworkCore;

namespace BGame.Persistence.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices;

public class EfGamenetPlatformsPriceRepository(
    EfDataContext context
) : GamenetPlatformsPriceRepository
{
    private readonly DbSet<GamenetPlatformsPrice> _platformsPrices = context.Set<GamenetPlatformsPrice>();
    public void Add(GamenetPlatformsPrice gamenetPlatformsPrice)
        => _platformsPrices.Add(gamenetPlatformsPrice);

    public async Task<bool> TitleExists(string title,long gamenetId)
    => await _platformsPrices
        .AnyAsync(_=>_.Title == title && _.GamenetPlatformCount.GamenetId == gamenetId);

    public async Task<GamenetPlatformsPrice?> FindById(long platformPriceId)
    => await _platformsPrices
        .FirstOrDefaultAsync(_ => _.Id == platformPriceId);

    public void Delete(GamenetPlatformsPrice platformPrice)
    => _platformsPrices.Remove(platformPrice);
}