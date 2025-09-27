using System.Reflection.Metadata.Ecma335;
using BGame.Entities.Gamers;
using BGame.Entities.Games.Platforms;

namespace BGame.Entities.Games;

public class GamerGame
{
    public long Id { get; set; }
    public int GamerId { get; set; }
    public Gamer Gamer { get; set; } = default!;
    public int GameId { get; set; }
    public Game Game { get; set; } = default!;
}