namespace BGame.Entities.Games.Platforms;

public class GamePlatform
{
    public  int GameId { get; set; }
    public Game Game { get; set; } = default!;
    public  int PlatformId { get; set; }
    public Platform Platform { get; set; } = default!;
}