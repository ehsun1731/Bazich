using BGame.Entities.Locations.Coordinates;
using BGame.Entities.Locations.Provinces;

namespace BGame.Entities.Locations.Cities;

public class City
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public int ProvinceId { get; set; }
    public Coordinate CenterCoordinate { get; set; } = default!;
    public Province Province { get; set; } = default!;
}