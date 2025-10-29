using BGame.Entities.Games.Platforms;
using BGame.Persistence.Games;
using BGame.Persistence.Games.Queries;
using BGame.Services.Games.Contracts;
using BGame.Services.Games.Contracts.Queries;
using BGame.TestTools.Games.Platforms;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;
using FluentAssertions;

namespace BGame.Service.Integration.Test.Games;

public class GetGamerPlatformsQueryTest : BusinessIntegrationTest
{
    private readonly GetGamerPlatformsQuery _sut;

    public GetGamerPlatformsQueryTest()
    {
        _sut = new EfGetGamerPlatformsQuery(SetupContext);
    }

    [Fact]
    public async Task GamerPlatforms_get_all_gamer_platforms_properly()
    {
        var platform1 = new PlatformBuilder()
            .WithForGamer(true)
            .Build();
        Save(platform1);
        var platform2 = new PlatformBuilder()
            .WithTitle("platformTitle2")
            .WithForGamer(true)
            .Build();
        Save(platform2);
        var platform3 = new PlatformBuilder()
            .WithForGamenet(true)
            .WithForGamer(false)
            .Build();
        Save(platform3);

        var actual = await _sut.Execute();

        actual.Count.Should().Be(2);
        actual.Should().ContainSingle(platform =>
            platform.Title == platform1.Title &&
            platform.Description == platform1.Description &&
            platform.Media == platform1.Media);
        actual.Should().ContainSingle(platform =>
            platform.Title == platform2.Title &&
            platform.Description == platform2.Description &&
            platform.Media == platform2.Media);
    }
}