namespace BGame.Services.Games.Platforms.Contracts.DTOs.Query;

public class GetGameNetPlatformsQueryDto
{
    public int Id { get; set; }
    public string Title { get; set; } = default!;
    public string? Description { get; set; }
    public string Media { get; set; } = default!;
}