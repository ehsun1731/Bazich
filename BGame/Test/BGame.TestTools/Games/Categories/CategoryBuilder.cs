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

    public CategoryBuilder WithDescription(string description)
    {
        _category.Description = description;
        return this;
    }

    public Category Build()
    {
        return _category;
    }
}