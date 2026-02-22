using BGame.Persistence.Locations.Cities.Queries;
using BGame.Services.Locations.Cities.Contracts.Queries;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;
using FluentAssertions;

namespace BGame.Service.Integration.Test.Provinces.Queries;

public class GetShirazCityIdQueryTests : BusinessIntegrationTest
{
    private readonly GetShirazCityIdQuery _sut;

    public GetShirazCityIdQueryTests()
    {
        _sut = new EfGetShirazCityIdQuery(SetupContext);
    }

    [Fact]
    public async Task Execute_should_return_shiraz_city_id_properly()
    {
        var result = await _sut.Execute();

        result.ShirazCityId.Should().Be(63);
    }
}