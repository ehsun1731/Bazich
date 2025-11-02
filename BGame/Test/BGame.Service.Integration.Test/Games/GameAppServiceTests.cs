using BGame.Services.Gamenets.Contracts.DTOs.Request;
using BGame.Services.Games.Contracts;
using BGame.Services.Games.Contracts.DTOs.Request;
using BGame.TestTools.Games;
using BGame.TestTools.Games.Categories;
using BGame.TestTools.Games.Platforms;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;

namespace BGame.Service.Integration.Test.Games;

public class GameAppServiceTests : BusinessIntegrationTest
{
    private readonly GameService _sut;

    public GameAppServiceTests()
    {
        _sut = GameServiceFactory.Generate(SetupContext);
    }

    [Fact]
    public async Task AddGame_should_add_game_properly()
    {
        var category1 = new CategoryBuilder()
            .Build();
        Save(category1);
        var category2 = new CategoryBuilder()
            .Build();
        Save(category2);
        var platform1 = new PlatformBuilder()
            .Build();
        Save(platform1);
        var platform2 = new PlatformBuilder()
            .Build();
        Save(platform2);
        var addGameDto = new AddGameDto()
        {
            Title = "Title",
            Description = "Description",
            Media = "Media",
            PlatformIds = new List<int> { platform1.Id, platform2.Id },
            CategoryIds = new List<int> { category1.Id, category2.Id }
        };

        var actual = await _sut.Add(addGameDto);
    }
}