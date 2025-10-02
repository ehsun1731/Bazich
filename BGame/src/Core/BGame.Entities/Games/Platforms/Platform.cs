namespace BGame.Entities.Games.Platforms;

public class Platform
{
    public int Id { get; set; }
    public string Title { get; set; } = default!;
    public string? Description { get; set; } = default!;
    public string Media { get; set; } = default!;
    public bool ForGamer { get; set; }
    public bool ForGamenet { get; set; }
    public List<GamePlatform> Games { get; set; } = [];
}