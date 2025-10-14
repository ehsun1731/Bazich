using BGame.Persistence.Games;
using BGame.Services.Games.Contracts;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;

namespace BGame.Service.Integration.Test.Games;

public class GameQueryTest : BusinessIntegrationTest
{
    private readonly GameQuery _sut;

    public GameQueryTest()
    {
        _sut = new EfGameQuery(SetupContext);
    }

    [Fact]
    public async Task GamerPlatforms_get_all_gamer_platforms_properly()
    {


        var actual = await _sut.GetGamerPlatforms();

    }

    [Fact]
    public async Task GameNetPlatforms_get_all_gameNet_platforms_properly()
    {
        var actual = await _sut.GetGameNetPlatforms();
    }

    [Fact]
    public async Task Allgames_get_all_games_properly()
    {

        var actual = await _sut.GetAllGames();
    }
}