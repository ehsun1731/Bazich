namespace BGame.Entities.Games.Categories;

public class GameCategory
{
    public int GameId { get; set; }
    public Game Game { get; set; } = default!;
    public int CategoryId { get; set; }
    public Category Category { get; set; } = default!;
}