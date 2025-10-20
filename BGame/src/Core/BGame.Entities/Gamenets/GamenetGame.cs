using BGame.Entities.Games;

namespace BGame.Entities.Gamenets;

public class GamenetGame
{
    public long Id { get; set; }
    public int GameId { get; set; }
    public long GamenetId { get; set; }
    public Gamenet Gamenet { get; set; } = default!;
}