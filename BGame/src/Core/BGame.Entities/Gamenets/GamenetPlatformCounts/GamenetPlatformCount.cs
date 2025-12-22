using BGame.Entities.Gamenets.GamenetPlatformsPrices;
using BGame.Entities.Games.Platforms;

namespace BGame.Entities.Gamenets;

public class GamenetPlatformCount
{
    public long Id { get; set; }
    public int SlotCount { get; set; }
    public int PlatformId { get; set; }
    public long GamenetId { get; set; }
    public  Gamenet Gamenet { get; set; } = default!;
    public HashSet<GamenetPlatformsPrice> PlatformsPrices { get; set; } = [];
}