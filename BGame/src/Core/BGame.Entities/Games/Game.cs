using BGame.Entities.Gamenets;
using BGame.Entities.Gamers;
using BGame.Entities.Games.Categories;
using BGame.Entities.Games.Platforms;

namespace BGame.Entities.Games;

public class Game
{
    public int Id { get; set; }
    public string Tile { get; set; } = default!;
    public string? Description { get; set; }
    public string Media { get; set; } = default!;
    public List<GamePlatform> Platforms { get; set; } = [];
    public List<GameCategory> Categories { get; set; } = [];
    public List<GamerGame> Gamers { get; set; } = [];
    public List<GamenetGame> Gamenets { get; set; } = [];
}