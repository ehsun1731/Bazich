using BGame.Entities.Locations.Cities;
using BGame.Entities.Locations.Provinces;
using BGame.Persistence.Locations.Provinces.Queries;
using BGame.Services.Locations.Provinces.Contracts;
using BGame.Services.Locations.Provinces.Contracts.Queries;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;
using FluentAssertions;

namespace BGame.Service.Integration.Test.Provinces.Queries;

public class GetAllProvincesQueryTests : BusinessIntegrationTest
{
    private readonly GetAllProvincesQuery _sut;

    public GetAllProvincesQueryTests()
    {
        _sut = new EfGetAllProvincesQuery(SetupContext);
    }

    [Fact]
    public async Task GetProvinces_get_all_provinces_properly()
    {
        var province1 = new Province
        {
            Id = 1,
            Name = "fars"
        };
        Save(province1);
        var province2 = new Province
        {
            Id = 2,
            Name = "tehran"
        };
        Save(province2);

        var actual = await _sut.Execute();

        actual.Should().NotBeNull();
        actual.Should().HaveCount(2);
        actual.Should().ContainSingle(p => p.Name == province1.Name && p.Id == province1.Id);
        actual.Should().ContainSingle(p => p.Name == province2.Name && p.Id == province2.Id);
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

        
        var actual = await _sut.Execute();

        actual.Should().NotBeNull();
        actual.Should().HaveCount(2);
        actual.Should().ContainSingle(c => c.Name == city1.Name && c.Id == city1.Id);
        actual.Should().ContainSingle(c => c.Name == city2.Name && c.Id == city2.Id);
    }
}