using BGame.Services.Gamenets.GamenetPlatformsPrices.Contracts;
using BGame.TestTools.Gamenets;
using BGame.TestTools.Gamenets.GamenetPlatformCounts;
using BGame.TestTools.Gamenets.GamenetPlatformsPrices;
using BGame.TestTools.Games;
using BGame.TestTools.Games.Platforms;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;

namespace BGame.Service.Integration.Test.Gamenets.GamenetPlatformsPrices;

public class GamenetPlatformsPriceServiceTests : BusinessIntegrationTest
{
    private readonly GamenetPlatformsPriceService _sut;

    public GamenetPlatformsPriceServiceTests()
    {
        _sut = GamenetPlatformsPriceServiceFactory.Generate(SetupContext);
    }

    [Fact]
    public async Task Add_should_add_gamenetPlatformsPrice_properly()
    {
        var gamenet = new GamenetBuilder()
            .Build();
        Save(gamenet);
        var platform = new PlatformBuilder()
            .Build();
        Save(platform);
        var platformCount = new  GamenetPlatformCountsBuilder()
            .WithGamenetId(gamenet.Id)
            .WithPlatformId(platform.Id)
            .Build();
        Save(platformCount);
        var dto = new AddGamenetPlatformsPriceDtoBuilder()
            .WithPlatformId(platform.Id)
            .Build();
        Save(dto);

        var expected = await _sut.Add(dto, gamenet.Id);
        
        


    }
}