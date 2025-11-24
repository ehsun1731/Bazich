using BGame.Persistence.Gamers.Queries;
using BGame.Services.Gamers.Contracts.Queries;
using BGame.TestTools.Gamers;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;
using BGame.TestTools.Users;

namespace BGame.Service.Integration.Test.Gamers.Queries;

public class GetGamerInfoTests : BusinessIntegrationTest
{
    private readonly GetGamerInfoQuery _sut;

    public GetGamerInfoTests()
    {
        _sut = new EfGetGamerInfoQuery(SetupContext);
    }

    [Fact]
    public async Task GetGamerInfoQuery_should_return_gamer_profile_info_properly()
    {
        var user = new UserBuilder()
            .Build();
        Save(user);
        var gamer = new GamerBuilder()
            .WithUserId(user.Id)
            .Build();
        Save(gamer);

        var expected = await _sut.GetGamerInfoQuery(user.Id);
        
        

    }
}