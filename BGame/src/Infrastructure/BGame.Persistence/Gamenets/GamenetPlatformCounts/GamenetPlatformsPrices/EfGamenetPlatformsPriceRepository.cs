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
        => context.Add(gamenetPlatformsPrice);//ehsan:q:in dorste?

    public Task<bool> TitleExists(string title,long gamenetId)
    => context.Set<GamenetPlatformsPrice>()
        .AnyAsync(_=>_.Title == title && _.GamenetPlatformCount.GamenetId == gamenetId);

    public async Task<GamenetPlatformsPrice?> FindById(long platformPriceId)
    => await context.Set<GamenetPlatformsPrice>()
        .FirstOrDefaultAsync(_ => _.Id == platformPriceId);

    public void Delete(GamenetPlatformsPrice platformPrice)
    => context.Set<GamenetPlatformsPrice>().Remove(platformPrice);//ehsan:q:ya in?ya joftesh?kodoom nazarete?
}