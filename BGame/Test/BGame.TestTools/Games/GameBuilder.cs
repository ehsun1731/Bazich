using BGame.Entities.Games;
using BGame.Entities.Games.Categories;
using BGame.Entities.Games.Platforms;
using BGame.Entities.Games.Categories;
using BGame.Entities.Games.Platforms;
using FluentAssertions;

namespace BGame.TestTools.Games;

public class GameBuilder
{
    private readonly Game _game;

    public GameBuilder()
    {
        _game = new Game()
        {
            Title = "IGI",
            Media = Guid.NewGuid().ToString()
        };
    }

    public GameBuilder WithTitle(string title)
    {
        _game.Title = title;
        return this;
    }

    public GameBuilder WithDescription(string? description)
    {
        _game.Description = description;
        return this;
    }

    public GameBuilder WithMedia(string media)
    {
        _game.Media = media;
        return this;
    }

    public GameBuilder WithPlatforms(List<Platform>  platforms)
    {
        _game.Platforms = platforms.Select(_ => new GamePlatform()
        {
            PlatformId = _.Id,
        }).ToList();
        return this;
    }

    public GameBuilder WithCategories(List<GameCategory> categories)
    {
        _game.Categories = categories;
        return this;
    }

    public Game Build()
    {
        return _game;
    }
}