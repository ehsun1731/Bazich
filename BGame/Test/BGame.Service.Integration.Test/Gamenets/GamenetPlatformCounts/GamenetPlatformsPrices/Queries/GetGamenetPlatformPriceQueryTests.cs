using BGame.Persistence.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices.
    Queries;
using BGame.Services.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices.
    Contracts.DTOs.Queries;
using BGame.Services.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices.
    Contracts.Queries;
using BGame.TestTools.Gamenets;
using BGame.TestTools.Gamenets.GamenetPlatformCounts;
using BGame.TestTools.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices;
using BGame.TestTools.Games.Platforms;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;
using FluentAssertions;

namespace
    BGame.Service.Integration.Test.Gamenets.GamenetPlatformCounts.
    GamenetPlatformsPrices.Queries;

public class GetGamenetPlatformPriceQueryTests : BusinessIntegrationTest
{
    private readonly GetGamenetPlatformPriceQuery _sut;

    public GetGamenetPlatformPriceQueryTests()
    {
        _sut = new EfGetGamenetPlatformPriceQuery(SetupContext);
    }

    [Fact]
    public async Task Execute_should_return_gamenetPlatformPrice_properly()
    {
        var gamenet = new GamenetBuilder().Build();
        Save(gamenet);
        var platform = new PlatformBuilder().Build();
        Save(platform);
        var platformCount = new GamenetPlatformCountsBuilder()
            .WithPlatformId(platform.Id)
            .WithGamenetId(gamenet.Id)
            .Build();
        Save(platformCount);
        var platformPrice = new GamenetPlatformPricesBuilder()
            .WithGamenetPlatformCountId(platformCount.Id)
            .WithTitle("platformPrice1")
            .WithIsVip()
            .WithCount(1)
            .WithPricePerHour(1)
            .Build();
        Save(platformPrice);
        var platformPrice2 = new GamenetPlatformPricesBuilder()
            .WithGamenetPlatformCountId(platformCount.Id)
            .Build();
        Save(platformPrice2);

        var expected = await _sut.Execute(platformPrice.Id);

        expected!.Id.Should().Be(platformPrice.Id);
        expected.Title.Should().Be(platformPrice.Title);
        expected.Media.Should().Be(platform.Media);
        expected.PricePerHour.Should().Be(platformPrice.PricePerHour);
        expected.IsVip.Should().Be(platformPrice.IsVip);
        expected.Count.Should().Be(platformPrice.Count);
    }
}