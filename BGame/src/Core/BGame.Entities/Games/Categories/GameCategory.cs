namespace BGame.Entities.Games.Categories;

public class GameCategory
{
    public required int GameId { get; set; }
    public Game Game { get; set; } = default!;
    public required int CategoryId { get; set; }
    public Category Category { get; set; } = default!;
}