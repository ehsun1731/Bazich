namespace BGame.Services.Gamenets.GamenetPlatformCounts.Contracts.DTOs.Queries;

public class GetGamenetPlatformsCountQueryDto
{
    public int Id { get; set; }
    public string Title { get; set; } = default!;
    public string? Description { get; set; }
    public string Media { get; set; } =default!;
    public int Count { get; set; }
    
}