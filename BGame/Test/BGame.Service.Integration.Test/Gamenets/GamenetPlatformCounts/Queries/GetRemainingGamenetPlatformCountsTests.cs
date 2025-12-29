using System.Security.Cryptography.X509Certificates;
using BGame.Persistence.Gamenets.GamenetPlatformCounts.Queries;
using BGame.Services.Gamenets.GamenetPlatformCounts.Contracts.DTOs.Queries;
using BGame.Services.Gamenets.GamenetPlatformCounts.Contracts.Queries;
using BGame.TestTools.Gamenets;
using BGame.TestTools.Gamenets.GamenetPlatformCounts;
using BGame.TestTools.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices;
using BGame.TestTools.Games.Platforms;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;
using FluentAssertions;

namespace BGame.Service.Integration.Test.Gamenets.GamenetPlatformCounts.
    Queries;

public class GetRemainingGamenetPlatformCountsTests : BusinessIntegrationTest
{
    private readonly GetRemainingGamenetPlatformCountsQuery _sut;

    public GetRemainingGamenetPlatformCountsTests()
    {
        _sut = new EfGetRemainingGamenetPlatformCountsQuery(SetupContext);
    }

    [Fact]
    public async Task
        Execute_should_return_remaining_gamenet_platform_Counts_properly()
    {
        var gamenet = new GamenetBuilder().Build();
        Save(gamenet);
        var platform = new PlatformBuilder().Build();
        Save(platform);
        var platform2 = new PlatformBuilder().Build();
        Save(platform2);
        var platformCount = new GamenetPlatformCountsBuilder()
            .WithGamenetId(gamenet.Id)
            .WithPlatformId(platform.Id)
            .WithSlotCount(10)
            .Build();
        Save(platformCount);
        var platformCount2 = new GamenetPlatformCountsBuilder()
            .WithGamenetId(gamenet.Id)
            .WithPlatformId(platform2.Id)
            .WithSlotCount(20)
            .Build();
        Save(platformCount2);
        var platformPrice = new GamenetPlatformPricesBuilder()
            .WithGamenetPlatformCountId(platformCount.Id)
            .WithCount(3)
            .Build();
        Save(platformPrice);
        var platformPrice2 = new GamenetPlatformPricesBuilder()
            .WithGamenetPlatformCountId(platformCount.Id)
            .WithCount(5)
            .Build();
        Save(platformPrice2);
        var platformPrice3 = new GamenetPlatformPricesBuilder()
            .WithGamenetPlatformCountId(platformCount2.Id)
            .WithCount(7)
            .Build();
        Save(platformPrice3);

        var expected = await _sut.Execute(gamenet.Id);
        
        expected.Should().HaveCount(2);
        expected.Should().Contain(x =>
            x.Id == platform.Id &&
            x.Title == platform.Title &&
            x.Description == platform.Description &&
            x.Media == platform.Media &&
            x.RemainingCount == 2
        );

        expected.Should().Contain(x =>
            x.Id == platform2.Id &&
            x.Title == platform2.Title &&
            x.Description == platform2.Description &&
            x.Media == platform2.Media &&
            x.RemainingCount == 13
        );
    }
    [Theory]
    [InlineData(-1,-1)]
    public async Task
        Execute_should_return_empty_list_with_GetRemainingGamenetPlatformCountsQueryDto_type_properly(int platformId,long gamenetId)
    {
        Assert.Empty(
            Assert.IsType<List<GetRemainingGamenetPlatformCountsQueryDto>>(
                await _sut.Execute(gamenetId)));
    }
    
}