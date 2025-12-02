using BGame.Entities.Infrastructure.Entities.Coordinates;

namespace BGame.Entities.Gamenets.GamenetProperties;

public class GamenetDirection
{
    public int Id { get; set; }
    public string Address { get; set; } = default!;
    public int CityId { get; set; }
    public Coordinate Coordinate { get; set; } = default!;
}