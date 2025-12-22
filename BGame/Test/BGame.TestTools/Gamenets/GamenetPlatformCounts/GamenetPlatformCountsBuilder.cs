using BGame.Entities.Gamenets;
using BGame.Entities.Gamenets.GamenetPlatformCounts;

namespace BGame.TestTools.Gamenets.GamenetPlatformCounts;

public class GamenetPlatformCountsBuilder
{
    private readonly GamenetPlatformCount _gamenetPlatformCounts;

    public GamenetPlatformCountsBuilder()
    {
        _gamenetPlatformCounts = new GamenetPlatformCount()
        {
            SlotCount = 1,
            PlatformId = 1,
            GamenetId = 1,
        };
    }

    public GamenetPlatformCountsBuilder WithPlatformId(int platformId)
    {
        _gamenetPlatformCounts.PlatformId = platformId;
        return this;
    }

    public GamenetPlatformCountsBuilder WithGamenetId(long gamenetId)
    {
        _gamenetPlatformCounts.GamenetId = gamenetId;
        return this;
    }

    public GamenetPlatformCountsBuilder WithGamenet(Gamenet gamenet)
    {
        _gamenetPlatformCounts.Gamenet = gamenet;
        return this;
    }

    public GamenetPlatformCountsBuilder WithSlotCount(int slotCount)
    {
        _gamenetPlatformCounts.SlotCount = slotCount;
        return this;
    }

    public GamenetPlatformCount Build()
    {
        return _gamenetPlatformCounts;
    }
    
}