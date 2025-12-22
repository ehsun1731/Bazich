using BGame.Entities.Gamenets.GamenetPlatformCounts;

namespace BGame.Entities.Gamenets.GamenetPlatformsPrices;

public class GamenetPlatformsPrice
{
    public long Id { get; set; }
    public string Title { get; set; } = default!;
    public int Count { get; set; }
    public decimal PricePerHour { get; set; }
    public bool IsVip { get; set; }
    public long GamenetPlatformCountId { get; set; }
    public GamenetPlatformCount GamenetPlatformCount { get; set; } = default!;

}