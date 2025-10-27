using BGame.Persistence.Games;
using BGame.Services.Games.Contracts;
using BGame.Services.Games.Contracts.Queries;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;

namespace BGame.Service.Integration.Test.Games;

public class GetGamerPlatformsQueryTest : BusinessIntegrationTest
{
    private readonly GetGamerPlatformsQuery _sut;

    public GetGamerPlatformsQueryTest()
    {
        _sut = new EfGetGetGamerPlatformsQuery(SetupContext);
    }

    [Fact]
    public async Task GamerPlatforms_get_all_gamer_platforms_properly()
    {


        var actual = await _sut.Execute();

    }

   
}