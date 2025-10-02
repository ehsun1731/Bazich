namespace BGame.Entities.Games.Categories;

public class Category
{
    public int Id { get; set; }
    public string Title { get; set; } = default!;
    public string? Description { get; set; }
    public List<GameCategory> Games { get; set; } = [];
}