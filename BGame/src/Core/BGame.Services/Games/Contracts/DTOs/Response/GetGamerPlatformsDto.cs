namespace BGame.Services.Games.Contracts.DTOs.Response;

public class GetGamerPlatformsDto
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string? Description { get; set; }
    public string Media { get; set; }
}