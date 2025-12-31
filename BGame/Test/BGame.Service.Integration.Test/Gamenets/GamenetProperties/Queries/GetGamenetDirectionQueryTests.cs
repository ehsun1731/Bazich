using BGame.Entities.Gamenets.GamenetProperties;
using BGame.Entities.Infrastructure.Entities.Coordinates;
using BGame.Persistence.Gamenets.GamenetProperties.Queries;
using BGame.Services.Gamenets.GamenetProperties.Queries;
using BGame.TestTools.Gamenets;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;
using FluentAssertions;
using FluentAssertions.Equivalency;

namespace BGame.Service.Integration.Test.Gamenets.GamenetProperties.Queries;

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