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

    public PlatformBuilder WithIsForGamer(bool isForGamer)
    {
        _platform.ForGamer = isForGamer;
        return this;
    }

    public PlatformBuilder WithIsForGameNet(bool isForGameNet)
    {
        _platform.ForGamenet = isForGameNet;
        return this;
    }
}