using BGame.Persistence.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices.Queries;
using BGame.Services.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices.Contracts.DTOs.Queries;
using BGame.Services.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices.Contracts.Queries;
using BGame.TestTools.Gamenets;
using BGame.TestTools.Gamenets.GamenetPlatformCounts;
using BGame.TestTools.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices;
using BGame.TestTools.Games.Platforms;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;
using FluentAssertions;

namespace BGame.Service.Integration.Test.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices.
    Queries;

public class GetPlatformsPriceQueryTests : BusinessIntegrationTest
{
    private readonly GetPlatformsPriceQuery _sut;

    public GetPlatformsPriceQueryTests()
    {
        _sut = new EfGetPlatformsPriceQuery(SetupContext);
    }

    [Fact]
    public async Task Execute_should_return_gamenet_platformsPrice_properly()
    {
        var gamenet = new GamenetBuilder()
            .Build();
        Save(gamenet);
        var platform = new PlatformBuilder()
            .Build();
        Save(platform);
        var platformCount = new GamenetPlatformCountsBuilder()
            .WithPlatformId(platform.Id)
            .WithGamenet(gamenet)
            .WithGamenetId(gamenet.Id)
            .Build();
        Save(platformCount);
        var platformPrice = new GamenetPlatformPricesBuilder()
            .WithGamenetPlatformCountId(platformCount.Id)
            .WithTitle("platformPrice1")
            .WithCount(1)
            .WithPricePerHour(1)
            .Build();
        Save(platformPrice);
        var platformPrice2 = new GamenetPlatformPricesBuilder()
            .WithGamenetPlatformCountId(platformCount.Id)
            .WithTitle("platformPrice2")
            .WithCount(2)
            .WithPricePerHour(2)
            .WithIsVip()
            .Build();
        Save(platformPrice2);

        var result = await _sut.Execute(gamenet.Id);

        result.Should().HaveCount(2);
        result.Should().Contain(_ =>
            _.Id == platformPrice.Id &&
            _.Title == platformPrice.Title &&
            _.PricePerHour == platformPrice.PricePerHour &&
            _.IsVip == platformPrice.IsVip &&
            _.Media == platform.Media);
        result.Should().Contain(_ =>
            _.Id == platformPrice2.Id &&
            _.Title == platformPrice2.Title &&
            _.PricePerHour == platformPrice2.PricePerHour &&
            _.IsVip == platformPrice2.IsVip &&
            _.Media == platform.Media);
    }

    [Theory]
    [InlineData(-1)]
    public async Task Execute_should_return_empty_list_with_GetPlatformsPriceQueryDto_type_properly(long gamenetId)
    {
        Assert.Empty(
            Assert.IsType<List<GetPlatformsPriceQueryDto>>(
                await _sut.Execute(gamenetId)));
    }
    
}