using System.Reflection.Metadata.Ecma335;
using BGame.Entities.Gamenets;

namespace BGame.Entities.Games;

public class Game
{
    public int Id { get; set; }
    public required string Tile{ get; set; }
    public List<string> Category { get; set; } = [];
    public List<GamePlatform> Platforms { get; set; } = [];
    public List<GamerGame> GamerGames { get; set; } = [];
    public List<GamenetGame> GamenetGames { get; set; } = [];
}