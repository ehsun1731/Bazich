using BGame.Entities.Gamenets;
using BGame.Entities.Gamenets.GamenetProperties;
using BGame.Entities.Gamers;
using BGame.Entities.Games.Categories;
using BGame.Entities.Games.Platforms;

namespace BGame.Entities.Games;

public class Game
{
    public int Id { get; set; }
    public string Title { get; set; } = default!;
    public string? Description { get; set; }
    public string Media { get; set; } = default!;
    public List<GamePlatform> Platforms { get; set; } = [];
    public List<GameCategory> Categories { get; set; } = [];
}