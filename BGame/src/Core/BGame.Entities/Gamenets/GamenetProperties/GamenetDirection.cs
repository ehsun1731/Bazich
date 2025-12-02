using BGame.Entities.Infrastructure.Entities.Coordinates;

namespace BGame.Entities.Gamenets.GamenetProperties;

public class GamenetDirection
{
    public bool IsActive { get; set; }
    public string? Address { get; set; } 
    public int? CityId { get; set; }
    public Coordinate Coordinate { get; set; } = new();
}