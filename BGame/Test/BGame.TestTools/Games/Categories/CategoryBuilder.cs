using BGame.Entities.Games.Categories;

namespace BGame.TestTools.Games.Categories;

public class CategoryBuilder
{
    private readonly Category _category;

    public CategoryBuilder()
    {
        _category = new Category()
        {
            Title = "dummy category",
        };
    }

    public CategoryBuilder WithDescription(string? description = null)
    {
        _category.Description = description ?? "dummy description";
        return this;
    }

    public CategoryBuilder WithTitle(string title)
    {
        _category.Title = title;
        return this;
    }

    public Category Build()
    {
        return _category;
    }
}