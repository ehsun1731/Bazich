using BGame.Persistence.Games.Queries;
using BGame.Services.Games.Contracts.DTOs.Response;
using BGame.Services.Games.Contracts.Queries;
using BGame.TestTools.Games;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;
using FluentAssertions;

namespace BGame.Service.Integration.Test.Games.Queries;

public class GetAllGamesQueryTests : BusinessIntegrationTest
{
    private readonly GetAllGamesQuery _sut;

    public GetAllGamesQueryTests()
    {
        _sut = new EfGetAllGamesQuery(SetupContext);
    }

    [Fact]
    public async Task GetAllGamesQuery_should_return_all_games_properly()
    {
        var game1 = new GameBuilder()
            .WithTitle("game1")
            .Build();
        Save(game1);
        var game2 = new GameBuilder()
            .WithTitle("game2")
            .Build();
        Save(game2);

        var actual = await _sut.Execute();
        
        actual.Count.Should().Be(2);
        actual.Should().ContainSingle(game =>
            game.Id == game1.Id &&
            game.Title == game1.Title &&
            game.Description == game1.Description &&
            game.Media == game1.Media);
        actual.Should().ContainSingle(game =>
            game.Id == game2.Id &&
            game.Title == game2.Title &&
            game.Description == game2.Description &&
            game.Media == game2.Media);
    }
    [Fact]
    public async Task GetProvinces_returns_empty_when_no_provinces()
    {
       
        Assert.Empty(Assert.IsType<List<GetAllGamesQueryDto>>(await _sut.Execute()));
    }
}