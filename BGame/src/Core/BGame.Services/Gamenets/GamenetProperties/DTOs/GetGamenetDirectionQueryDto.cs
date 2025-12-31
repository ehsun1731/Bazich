using BGame.Services.Common.DTOs;

namespace BGame.Services.Gamenets.GamenetProperties.DTOs;

public class GetGamenetDirectionQueryDto
{
    public string? Address { get; set; }
    public int? CityId { get; set; }
    public  CoordinateDto Coordinate { get; set; } = default!;
}