using BGame.Entities.Locations.Cities;
using BGame.Entities.Locations.Provinces;
using BGame.Persistence.Locations.Provinces.Queries;
using BGame.Services.Locations.Provinces.Contracts.Queries;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;
using FluentAssertions;

namespace BGame.Service.Integration.Test.Provinces.Queries;

public class GetAllCitiesByProvinceIdQueryTest : BusinessIntegrationTest
{
    private readonly GetAllCitiesByProvinceIdQuery _sut;

    public GetAllCitiesByProvinceIdQueryTest()
    {
        _sut = new EfGetAllAllCitiesByProvinceIdQuery(SetupContext);
    }
    [Fact]
    public async Task GetCities_get_cities_by_province_id_properly()
    {
        var province1 = new Province
        {
            Id = 1,
            Name = "fars"
        };
        Save(province1);
        var city1 = new City()
        {
            Id = 1,
            Name = "shiraz",
            ProvinceId = province1.Id
        };
        Save(city1);
        var city2 = new City()
        {
            Id = 2,
            Name = "fasa",
            ProvinceId = province1.Id
        };
        Save(city2);
        var province2 = new Province
        {
            Id = 2,
            Name = "Tehran"
        };
        Save(province2);
        var city3 = new City()
        {
            Id = 3,
            Name = "tehran",
        };
        Save(city3);

        
        var actual = await _sut.Execute(province1.Id);

        actual.Should().NotBeNull();
        actual.Should().HaveCount(2);
        actual.Should().ContainSingle(c => c.Name == city1.Name && c.Id == city1.Id);
        actual.Should().ContainSingle(c => c.Name == city2.Name && c.Id == city2.Id);
    }
}