using BGame.Entities.Games;
using BGame.Services.Gamenets.Contracts.DTOs.Request;
using BGame.Services.Games.Categories.Exceptions;
using BGame.Services.Games.Contracts;
using BGame.Services.Games.Contracts.DTOs.Request;
using BGame.Services.Games.Exceptions;
using BGame.Services.Games.Platforms.Exceptions;
using BGame.TestTools.Games;
using BGame.TestTools.Games.Categories;
using BGame.TestTools.Games.Platforms;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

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

        await _sut.Add(addGameDto);

        var expected = await ReadContext.Set<Game>()
            .Include(game => game.Categories)
            .Include(game => game.Platforms)
            .ToListAsync();
        expected.Should().HaveCount(1)
            .And.Contain(_ => _.Title == "Title" &&
                              _.Description == "Description" &&
                              _.Media == "Media" &&
                              _.Platforms.Count == 2 &&
                              _.Categories.Count == 2);
    }

    [Fact]
    public async Task
        Add_throw_GameTitleTooLongException_when_title_is_over_100_length()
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
            Title = new string('T', 101),
            Description = "Description",
            Media = "Media",
            PlatformIds = new List<int> { platform1.Id, platform2.Id },
            CategoryIds = new List<int> { category1.Id, category2.Id }
        };

        var expected = async () => await _sut.Add(addGameDto);

        await expected.Should()
            .ThrowExactlyAsync<GameTitleTooLongException>();
    }

    [Fact]
    public async Task
        Add_throw_GameMediaTooLongException_when_Media_is_over_36_length()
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
            Title = "title",
            Description = "Description",
            Media = new string('T', 37),
            PlatformIds = new List<int> { platform1.Id, platform2.Id },
            CategoryIds = new List<int> { category1.Id, category2.Id }
        };

        var expected = async () => await _sut.Add(addGameDto);

        await expected.Should()
            .ThrowExactlyAsync<GameMediaTooLongException>();
    }

    [Fact]
    public async Task
        Add_throw_GameDescriptionTooLongException_when_description_is_over_250_length()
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
            Title = "title",
            Description = new string('T', 251),
            Media = "media",
            PlatformIds = new List<int> { platform1.Id, platform2.Id },
            CategoryIds = new List<int> { category1.Id, category2.Id }
        };

        var expected = async () => await _sut.Add(addGameDto);

        await expected.Should()
            .ThrowExactlyAsync<GameDescriptionTooLongException>();
    }

    [Fact]
    public async Task
        Add_throw_GameTitleIsDuplicatedException_when_Title_is_duplicated()
    {
        var title = "dota2";
        var game = new GameBuilder()
            .WithTitle(title)
            .Build();
        Save(game);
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
            Title = title,
            Description = "Description",
            Media = "Media",
            PlatformIds = new List<int> { platform1.Id, platform2.Id },
            CategoryIds = new List<int> { category1.Id, category2.Id }
        };

        var expected = async () => await _sut.Add(addGameDto);

        await expected.Should()
            .ThrowExactlyAsync<GameTitleIsDuplicatedException>();
    }

    [Fact]
    public async Task
        Add_throw_StopIfGamePlatformNotSpecified_when_there_is_no_platformId()
    {
        var category1 = new CategoryBuilder()
            .Build();
        Save(category1);
        var category2 = new CategoryBuilder()
            .Build();
        Save(category2);
        var addGameDto = new AddGameDto()
        {
            Title = "Title",
            Description = "Description",
            Media = "Media",
            PlatformIds = new List<int> { },
            CategoryIds = new List<int> { category1.Id, category2.Id }
        };

        var expected = async () => await _sut.Add(addGameDto);

        await expected.Should()
            .ThrowExactlyAsync<SomePlatformsNotFoundException>();
    }

    [Fact]
    public async Task
        Add_throw_StopIfGameCategoryNotSpecified_when_there_is_no_categoryId()
    {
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
            CategoryIds = new List<int> { }
        };

        var expected = async () => await _sut.Add(addGameDto);

        await expected.Should()
            .ThrowExactlyAsync<SomeCategoriesNotFoundsException>();
    }

    [Fact]
    public async Task
        Add_throw_SomePlatformsNotFoundException()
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
       var addGameDto = new AddGameDto()
        {
            Title = "Title",
            Description = "Description",
            Media = "Media",
            PlatformIds = new List<int> { platform1.Id,-1},
            CategoryIds = new List<int> { category1.Id, category2.Id }
        };
        
        var expected = async () => await _sut.Add(addGameDto);
        
        await expected.Should()
            .ThrowExactlyAsync<SomePlatformsNotFoundException>();
    }
    [Fact]
    public async Task
        Add_throw_SomeCategoriesNotFoundException()
    {
        var category = new CategoryBuilder()
            .Build();
        Save(category);
        var platform1 = new PlatformBuilder()
            .Build();
        Save(platform1);
        var addGameDto = new AddGameDto()
        {
            Title = "Title",
            Description = "Description",
            Media = "Media",
            PlatformIds = new List<int> { platform1.Id},
            CategoryIds = new List<int> { category.Id,-1}
        };
        
        var expected = async () => await _sut.Add(addGameDto);
        
        await expected.Should()
            .ThrowExactlyAsync<SomeCategoriesNotFoundsException>();
    }

}