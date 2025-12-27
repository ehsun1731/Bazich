using BGame.Entities.Gamenets.GamenetPlatformsPrices;
using BGame.Persistence.DataContext;
using BGame.Services.Gamenets.GamenetPlatformsPrices.Contracts;
using Microsoft.EntityFrameworkCore;

namespace BGame.Persistence.Gamenets.GamenetPlatformsPrices;

public class EfGamenetPlatformsPriceRepository(
    EfDataContext context
) : GamenetPlatformsPriceRepository
{
    public void Add(GamenetPlatformsPrice gamenetPlatformsPrice)
        => context.Add(gamenetPlatformsPrice);

    public Task<bool> TitleExists(string title)
    => context.Set<GamenetPlatformsPrice>()
        .AnyAsync(_=>_.Title == title);
}