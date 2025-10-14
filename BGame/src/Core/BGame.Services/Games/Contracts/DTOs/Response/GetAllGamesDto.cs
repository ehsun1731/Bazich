namespace BGame.Services.Games.Contracts.DTOs.Response;

public class GetAllGamesDto
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string? Description { get; set; }
    public string Media { get; set; }
}