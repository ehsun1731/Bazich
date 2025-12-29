using BGame.Entities.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices;
using BGame.Persistence.DataContext;
using BGame.Services.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices.Contracts;
using Microsoft.EntityFrameworkCore;

namespace BGame.Persistence.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices;

public class EfGamenetPlatformsPriceRepository(
    EfDataContext context
) : GamenetPlatformsPriceRepository
{
    public void Add(GamenetPlatformsPrice gamenetPlatformsPrice)
        => context.Add(gamenetPlatformsPrice);

    public Task<bool> TitleExists(string title,long gamenetId)
    => context.Set<GamenetPlatformsPrice>()
        .AnyAsync(_=>_.Title == title && _.GamenetPlatformCount.GamenetId == gamenetId);
}