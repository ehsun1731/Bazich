using BGame.Entities.Locations.Cities;

namespace BGame.Entities.Locations.Provinces;

public class Province
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public List<City> Cities { get; set; } = [];
}