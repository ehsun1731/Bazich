namespace BGame.Services.Gamenets.Contracts.DTOs.Request;

public class AddGamenetDto
{
    public required string UserId { get; set; }
    public string Name { get; set; } = default!;
    public string Licence { get; set; } = default!;
    public string National { get; set; } = default!;
    public string Address { get; set; } = default!;
    public string? LandLinePhone { get; set; }
    public int CityId { get; set; }
    public LocationDto Location { get; set; } = default!;
    public PlatformCountDto PlatformCount { get; set; } = default!;
}