using BGame.Entities.Games.Platforms;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;

namespace BGame.TestTools.Games.Platforms;

public class PlatformBuilder
{
    private readonly Platform _platform;

    public PlatformBuilder()
    {
        _platform = new Platform()
        {
            Title = "dummyTitle",
            Media = "dummyMedia",
            Description = "dummyDescription",
        };
    }

    public PlatformBuilder WithTitle(string title)
    {
        _platform.Title = title;
        return this;
    }
    public PlatformBuilder WithMedia(string media)
    {
        _platform.Media = media;
        return this;
    }
    public PlatformBuilder WithDescription(string description)
    {
        _platform.Description = description;
        return this;
    }
    public PlatformBuilder WithForGamer(bool isForGamer)
    {
        _platform.ForGamer = isForGamer;
        return this;
    }

    public PlatformBuilder WithForGameNet(bool isForGameNet)
    {
        _platform.ForGamenet = isForGameNet;
        return this;
    }

    public Platform Build()
    {
        return _platform;
    }
}