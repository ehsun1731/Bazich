namespace BGame.Entities.Games.Platforms;

public class GamePlatform
{
    public required int GameId { get; set; }
    public Game Game { get; set; } = default!;
    public required int PlatformId { get; set; }
    public Platform Platform { get; set; } = default!;
}