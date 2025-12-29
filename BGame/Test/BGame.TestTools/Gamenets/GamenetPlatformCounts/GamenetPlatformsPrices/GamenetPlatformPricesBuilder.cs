using BGame.Entities.Gamenets.GamenetPlatformCounts;
using BGame.Entities.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices;

namespace BGame.TestTools.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices;

public class GamenetPlatformPricesBuilder
{
    private readonly GamenetPlatformsPrice _gamenetPlatformsPrice;

    public GamenetPlatformPricesBuilder()
    {
        _gamenetPlatformsPrice = new GamenetPlatformsPrice()
        {
            Title = " test GamenetPlatformPrices",
            Count = 1,
            PricePerHour = 1,
            GamenetPlatformCountId = 1
        };
    }

    public GamenetPlatformPricesBuilder WithPricePerHour(decimal price)
    {
        _gamenetPlatformsPrice.PricePerHour = price;
        return this;
    }

    public GamenetPlatformPricesBuilder WithTitle(string title)
    {
        _gamenetPlatformsPrice.Title = title;
        return this;
    }

    public GamenetPlatformPricesBuilder WithCount(int count)
    {
        _gamenetPlatformsPrice.Count = count;
        return this;
    }

    public GamenetPlatformPricesBuilder WithIsVip(bool isVip = true)
    {
        _gamenetPlatformsPrice.IsVip = isVip;
        return this;
    }

    public GamenetPlatformPricesBuilder WithGamenetPlatformCountId(
        long gamenetPlatformCountId)
    {
        _gamenetPlatformsPrice.GamenetPlatformCountId = gamenetPlatformCountId;
        return this;
    }

    public GamenetPlatformPricesBuilder WithGamenetPlatformCount
        (GamenetPlatformCount gamenetPlatformCount)
    {
        _gamenetPlatformsPrice.GamenetPlatformCount = gamenetPlatformCount;
        return this;
    }

    public GamenetPlatformsPrice Build()
    {
        return _gamenetPlatformsPrice;
    }
    
}