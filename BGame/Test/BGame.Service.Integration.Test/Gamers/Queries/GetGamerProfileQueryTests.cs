using BGame.Persistence.Gamers.Queries;
using BGame.Services.Gamers.Contracts.Queries;
using BGame.TestTools.Gamers;
using BGame.TestTools.Games.Platforms;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;
using BGame.TestTools.Users;
using FluentAssertions;

namespace BGame.Service.Integration.Test.Gamers.Queries;

public class GetGamerProfileQueryTests : BusinessIntegrationTest
{
    private readonly GetGamerProfileQuery _sut;

    public GetGamerProfileQueryTests()
    {
        _sut = new EfGetGamerProfileQuery(SetupContext);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("NotNull")]
    public async Task GetGamerProfileQuery_should_return_gamer_porfile_properly(string? avatar)
    {
        var user = new UserBuilder()
            .Build();
        Save(user);
        var platform = new PlatformBuilder()
            .Build();
        Save(platform);
        var gamer = new GamerBuilder()
            .WithIsActive(true)
            .WithAvatar(avatar)
            .WithUserId(user.Id)
            .WithPlatformId(platform.Id)
            .Build();
        Save(gamer);
        
        var expected = await _sut.Execute(user.Id);
        
        expected.Avatar.Should().Be(gamer.Avatar);
        expected.Nickname.Should().Be(gamer.NickName);
        expected.Username.Should().Be(user.Username);
        expected.CreatedAt.Should().Be(user.CreatedAt);
        expected.TimePlay.Should().Be(0.0);
        expected.Platform.Id.Should().Be(gamer.Platforms.First().PlatformId);
        expected.Platform.Title.Should().Be(platform.Title);
        expected.Platform.Image.Should().Be(platform.Media);
        // expected.Level.Level.Should().Be();
        // expected.Level.Image.Should().Be();
        // expected.Level.Xp.Should().Be();
        // expected.Level.LevelMaxXp.Should().Be();
    }
}