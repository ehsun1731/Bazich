using BGame.Services.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices.
    Contracts.DTOs.Request;

namespace BGame.TestTools.Gamenets.GamenetPlatformCounts.
    GamenetPlatformsPrices;

public class UpdateGamenetPlatformPriceDtoBuilder
{
    private readonly UpdateGamenetPlatformPriceDto _dto;

    public UpdateGamenetPlatformPriceDtoBuilder()
    {
        _dto = new UpdateGamenetPlatformPriceDto()
        {
            Title = "builder title",
            PricePerHour = 100,
            IsVip = false,
            Count = 1,
        };
    }

    public UpdateGamenetPlatformPriceDtoBuilder WithPricePerHour(decimal price)
    {
        _dto.PricePerHour = price;
        return this;
    }

    public UpdateGamenetPlatformPriceDtoBuilder WithIsVip(bool isVip)
    {
        _dto.IsVip = isVip;
        return this;
    }

    public UpdateGamenetPlatformPriceDtoBuilder WithCount(int count)
    {
        _dto.Count = count;
        return this;
    }

    public UpdateGamenetPlatformPriceDtoBuilder WithTitle(string title)
    {
        _dto.Title = title;
        return this;
    }

    public UpdateGamenetPlatformPriceDto Build()
    {
        return _dto;
    }
}