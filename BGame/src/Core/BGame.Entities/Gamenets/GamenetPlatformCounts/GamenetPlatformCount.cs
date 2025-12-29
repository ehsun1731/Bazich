using BGame.Entities.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices;

namespace BGame.Entities.Gamenets.GamenetPlatformCounts;

public class GamenetPlatformCount
{
    public long Id { get; set; }
    public int SlotCount { get; set; }
    public int PlatformId { get; set; }
    public long GamenetId { get; set; }
    public  Gamenet Gamenet { get; set; } = default!;
    public HashSet<GamenetPlatformsPrice> PlatformsPrices { get; set; } = [];
}