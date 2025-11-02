using BGame.Entities.Games;

namespace BGame.TestTools.Games;

public class GameBuilder
{
    private readonly Game _game;

    public GameBuilder()
    {
        _game = new Game()
        {
            Media = "dummy Media",
            Title = "dummy Title",
        };
    }

    public GameBuilder WithMedia(string media)
    {
        _game.Media = media;
        return this;
    }

    public GameBuilder WithTitle(string title)
    {
        _game.Title = title;
        return this;
    }

    public GameBuilder WithDescription(string description)
    {
        _game.Description = description;
        return this;
    }

    public Game Build()
    {
        return _game;
    }
}