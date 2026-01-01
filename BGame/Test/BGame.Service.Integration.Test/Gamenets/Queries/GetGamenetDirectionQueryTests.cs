using BGame.Persistence.Gamenets.Queries;
using BGame.Services.Gamenets.Contracts.Queries;
using BGame.TestTools.Gamenets;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;
using FluentAssertions;

namespace BGame.Service.Integration.Test.Gamenets.Queries;

public class GetGamenetDirectionQueryTests : BusinessIntegrationTest
{
    private readonly GetGamenetDirectionQuery _sut;

    public GetGamenetDirectionQueryTests()
    {
        _sut = new EfGetGamenetDirectionQuery(SetupContext);
    }

    [Fact]
    public async Task Execute_should_return_gamenetDirection_properly()
    {
         var gamenet = new GamenetBuilder()
            .Build();
        Save(gamenet);
        
        var result = await _sut.Execute(gamenet.Id);

        result!.Address.Should().Be(gamenet.Direction.Address);
        result.CityId.Should().Be(gamenet.Direction.CityId);
        result.Coordinate.Lat.Should().Be(gamenet.Direction.Coordinate.Latitude);
        result.Coordinate.Long.Should().Be(gamenet.Direction.Coordinate.Longitude);
        }
}