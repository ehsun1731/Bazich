using BGame.Persistence.Gamenets.GamenetPlatformCounts.Queries;
using BGame.Services.Gamenets.GamenetPlatformCounts.Contracts.DTOs.Queries;
using BGame.Services.Gamenets.GamenetPlatformCounts.Contracts.Queries;
using BGame.TestTools.Gamenets;
using BGame.TestTools.Gamenets.GamenetPlatformCounts;
using BGame.TestTools.Games.Platforms;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;
using FluentAssertions;

namespace BGame.Service.Integration.Test.Gamenets.GamenetPlatformCounts.
    Queries;

public class GetGamenetPlatformsCountTests : BusinessIntegrationTest
{
    private readonly GetGamenetPlatformsCountQuery _sut;

    public GetGamenetPlatformsCountTests()
    {
        _sut = new EfGetGamenetPlatformsCountQuery(SetupContext);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("notNull")]
    public async Task Execute_should_return_gamenet_platforms_count_properly(
        string? description)
    {
        var gamenet = new GamenetBuilder()
            .Build();
        Save(gamenet);
        var platform = new PlatformBuilder()
            .WithDescription(description)
            .Build();
        Save(platform);
        var platform2 = new PlatformBuilder()
            .WithDescription(description)
            .Build();
        Save(platform2);
        var platformCount = new GamenetPlatformCountsBuilder()
            .WithPlatformId(platform.Id)
            .WithGamenet(gamenet)
            .WithGamenetId(gamenet.Id)
            .Build();
        Save(platformCount);

        var result = await _sut.Execute(gamenet.Id);

        result.Should().HaveCount(2);
        result.Should().Contain(dto =>
            dto.Id == platform.Id &&
            dto.Title == platform.Title &&
            dto.Description == platform.Description &&
            dto.Media == platform.Media &&
            dto.Count == platformCount.SlotCount);

        result.Should().Contain(dto =>
            dto.Id == platform2.Id &&
            dto.Title == platform2.Title &&
            dto.Description == platform2.Description &&
            dto.Media == platform2.Media &&
            dto.Count == 0);
    }
    [Theory]
    [InlineData(-1)]
    public async Task
        Execute_should_return_empty_list_with_GetGamenetPlatformsCountQueryDto_type_properly(long gamenetId)
    {
        Assert.Empty(
            Assert.IsType<List<GetGamenetPlatformsCountQueryDto>>(
                await _sut.Execute(gamenetId)));
    }
}