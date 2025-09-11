using BGame.Entities.Locations.Cities;

namespace BGame.Entities.Locations;

public class Location
{
    public int Id { get; set; }
    public City City { get; set; } = default!;
    public int CityId { get; set; }
}