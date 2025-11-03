using BGame.Entities.Locations.Cities;
using BGame.Entities.Locations.Provinces;

namespace BGame.TestTools.Locations.Provinces;

public class ProvinceBuilder
{
    private readonly Province _province;

    public ProvinceBuilder()
    {
        _province = new Province()
        {
            Name = "DC Comics"
        };
    }

    public ProvinceBuilder WithCities(List<City>  cities)
    {
        _province.Cities = cities;
        return this;
    }

    public ProvinceBuilder WithName(string name)
    {
        _province.Name = name;
        return this;
    }

    public Province Build()
    {
        return _province;
    }
}