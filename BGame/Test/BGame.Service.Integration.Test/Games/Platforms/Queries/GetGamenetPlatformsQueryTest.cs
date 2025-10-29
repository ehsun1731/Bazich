using BGame.Persistence.Games.Queries;
using BGame.Services.Games.Platforms.Contracts.Queries;
using BGame.TestTools.Games.Platforms;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;
using FluentAssertions;

namespace BGame.Service.Integration.Test.Games.Platforms.Queries;

public class GetGamenetPlatformsQueryTest : BusinessIntegrationTest
{
   private readonly GetGamenetPlatformsQuery _sut;

        public GetGamenetPlatformsQueryTest()
        {
            _sut = new EfGetGamenetPlatformsQuery(SetupContext);
        }

        [Fact]
        public async Task GetGameNetPlatforms_get_all_gamenet_platforms_properly()
        {
            var platform1 = new PlatformBuilder()
                .WithForGamenet(true)
                .Build();
            Save(platform1);
            var platform2 = new PlatformBuilder()
                .WithTitle("platformTitle2")
                .WithForGamenet(true)
                .Build();
            Save(platform2);
            var platform3 = new PlatformBuilder()
                .WithForGamenet(false)
                .WithForGamer(true)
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