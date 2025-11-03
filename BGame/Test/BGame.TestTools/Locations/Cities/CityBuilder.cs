using BGame.Entities.Infrastructure.Entities.Coordinates;
using BGame.Entities.Locations.Cities;

namespace BGame.TestTools.Locations.Cities;

public class CityBuilder
{
    private readonly City _city;

    public CityBuilder()
    {
        _city = new City()
        {
            Name = "gotham",
            ProvinceId = -1,
            CenterCoordinate = new Coordinate()
            {
                Latitude = 0.0,
                Longitude = 0.0
            }
        };
    }

    public CityBuilder WithProvinceId(int provinceId)
    {
        _city.ProvinceId = provinceId;
        return this;
    }

    public CityBuilder WithName(string name)
    {
        _city.Name = name;
        return this;
    }

    public CityBuilder WithCenterCoordinate(Coordinate  centerCoordinate)
    {
        _city.CenterCoordinate = centerCoordinate;
        return this;
    }

    public City Build()
    {
        return _city;
    }
}