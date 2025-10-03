using BGame.Entities.Games;

namespace BGame.Entities.Gamers.Games;

public class GamerGame
{
    public long GamerId { get; set; }
    public Gamer Gamer { get; set; } = default!;
    public int GameId { get; set; }
    public Game Game { get; set; } = default!;
}