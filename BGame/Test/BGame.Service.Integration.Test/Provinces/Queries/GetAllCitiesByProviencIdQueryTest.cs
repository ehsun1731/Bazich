using BGame.Entities.Locations.Cities;
using BGame.Entities.Locations.Provinces;
using BGame.Persistence.Locations.Provinces.Queries;
using BGame.Services.Locations.Provinces.Contracts.DTOs.Query;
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
           
            Name = "fars"
        };
        Save(province1);
        var city1 = new City()
        {
           
            Name = "shiraz",
            ProvinceId = province1.Id
        };
        Save(city1);
        var city2 = new City()
        {
            
            Name = "fasa",
            ProvinceId = province1.Id
        };
        Save(city2);
        var province2 = new Province
        {
           
            Name = "Tehran"
        };
        Save(province2);
        var city3 = new City()
        {
           ProvinceId = province2.Id,
            Name = "tehran",
        };
        Save(city3);

        
        var actual = await _sut.Execute(province1.Id);

        actual.Should().HaveCount(2);
        actual.Should().ContainSingle(c => 
            c.Name == city1.Name && 
            c.Id == city1.Id &&
            c.Coordinate.Lat == city1.CenterCoordinate.Latitude &&
            c.Coordinate.Long == city1.CenterCoordinate.Longitude);
        actual.Should().ContainSingle(c =>
            c.Name == city2.Name && 
            c.Id == city2.Id &&
            c.Coordinate.Lat == city2.CenterCoordinate.Latitude &&
            c.Coordinate.Long == city2.CenterCoordinate.Longitude);
    }

    [Fact]
    public async Task GetCities_returns_empty_when_no_city_exisits()
    {
        //Arrange
        var province = new Province
        {
           
            Name = "fars"
        };
        Save(province);
        
        //Act & Assert
        Assert.Empty(
            Assert.IsType<List<GetAllCitiesByProvinceIdQueryDto>>(
                await _sut.Execute(province.Id)));
    }
    
}