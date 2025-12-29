using BGame.Services.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices.Contracts.DTOs.Request;

namespace BGame.TestTools.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices;

public class AddGamenetPlatformsPriceDtoBuilder
{
    
    private readonly AddGamenetPlatformsPriceDto _gamenetPlatformsPriceDto;
    public AddGamenetPlatformsPriceDtoBuilder()
    {
        _gamenetPlatformsPriceDto = new AddGamenetPlatformsPriceDto()
        {
            Title = "builder title",
            PricePerHour = 100,
            IsVip = false,
            Count = 1,
        };
    }

    public AddGamenetPlatformsPriceDtoBuilder WithPlatformId(int platformId)
    {
        _gamenetPlatformsPriceDto.PlatformId = platformId;
        return this;
    }

    public AddGamenetPlatformsPriceDtoBuilder WithPricePerHour(decimal price)
    {
        _gamenetPlatformsPriceDto.PricePerHour = price;
        return this;
    }

    public AddGamenetPlatformsPriceDtoBuilder WithIsVip(bool isVip)
    {
        _gamenetPlatformsPriceDto.IsVip = isVip;
        return this;
    }

    public AddGamenetPlatformsPriceDtoBuilder WithCount(int count)
    {
        _gamenetPlatformsPriceDto.Count = count;
        return this;
    }

    public AddGamenetPlatformsPriceDtoBuilder WithTitle(string title)
    {
        _gamenetPlatformsPriceDto.Title = title;
        return this;
    }

    public AddGamenetPlatformsPriceDto Build()
    {
        return _gamenetPlatformsPriceDto;
    }
    
}