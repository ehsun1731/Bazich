using BGame.Entities.Games;
using BGame.Entities.Games.Platforms;

namespace BGame.TestTools.Games.Platforms;

public class PlatformBuilder
{
    private readonly Platform _platform;

    public PlatformBuilder()
    {
        _platform = new Platform()
        {
            Title = "atari",
            Media = "image Id in minio",
            ForGamenet = true,
            ForGamer = true
        };
    }

    public PlatformBuilder WithTitle(string title)
    {
        _platform.Title = title;
        return this;
    }

    public PlatformBuilder WithDescription(string? description = null)
    {
        _platform.Description = description ?? "A nostalgia platform";
        return this;
    }

    public PlatformBuilder WithMedia(string media)
    {
        _platform.Media = media;
        return this;
    }

    public PlatformBuilder WithForGamenet(bool forGamenet)
    {
        _platform.ForGamenet = forGamenet;
        return this;
    }

    public PlatformBuilder WithForGamer(bool forGamer)
    {
        _platform.ForGamer = forGamer;
        return this;
    }

    public PlatformBuilder WithGames(List<Game> games)
    {
        _platform.Games = games.Select(game => new GamePlatform()
        {
            Game = game
        }).ToList();
        return this;
    }

    public Platform Build()
    {
        return _platform;
    }
}