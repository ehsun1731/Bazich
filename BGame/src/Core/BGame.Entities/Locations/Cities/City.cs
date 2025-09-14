using BGame.Entities.Locations.Locations;
using BGame.Entities.Locations.Provinces;

namespace BGame.Entities.Locations.Cities;

public class City
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public int ProvinceId { get; set; }
    public Province Province { get; set; } = default!;
    public Location CenterLocation { get; set; } = default!;
}