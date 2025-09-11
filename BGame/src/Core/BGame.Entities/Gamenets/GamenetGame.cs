using BGame.Entities.Games;

namespace BGame.Entities.Gamenets;

public class GamenetGame
{
    public int Id { get; set; }
    public int GameId { get; set; }
    public Game Game { get; set; } = default!;
    public int GamenetId { get; set; }
    public Gamenet Gamenet { get; set; } = default!;
}