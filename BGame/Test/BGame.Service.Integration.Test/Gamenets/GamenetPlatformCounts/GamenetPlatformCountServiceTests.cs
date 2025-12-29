using BGame.Entities.Gamenets;
using BGame.Services.Gamenets.Exceptions;
using BGame.Services.Gamenets.GamenetPlatformCounts.Contracts;
using BGame.Services.Gamenets.GamenetPlatformCounts.Contracts.DTOs.Requests;
using BGame.Services.Gamenets.GamenetPlatformCounts.Exceptions;
using BGame.TestTools.Gamenets;
using BGame.TestTools.Gamenets.GamenetPlatformCounts;
using BGame.TestTools.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices;
using BGame.TestTools.Games.Platforms;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace BGame.Service.Integration.Test.Gamenets.GamenetPlatformCounts;

public class GamenetPlatformCountServiceTests : BusinessIntegrationTest
{
    private readonly GamenetPlatformCountService _sut;

    public GamenetPlatformCountServiceTests()
    {
        _sut = GamenetPlatformCountServiceFactory.Generate(SetupContext);
    }

    [Fact]
    public async Task Update_should_update_range_gamenetPlatformsCounts_properly()
    {
        var gamenet = new GamenetBuilder().Build();
        Save(gamenet);
        var platform1 = new PlatformBuilder().Build();
        Save(platform1);
        var platformCount1 = new GamenetPlatformCountsBuilder()
            .WithGamenetId(gamenet.Id)
            .WithPlatformId(platform1.Id)
            .WithSlotCount(1)
            .Build();
        Save(platformCount1);
        var platform2 = new PlatformBuilder().Build();
        Save(platform2);
        var platformCount2 = new GamenetPlatformCountsBuilder()
            .WithGamenetId(gamenet.Id)
            .WithPlatformId(platform2.Id)
            .WithSlotCount(2)
            .Build();
        Save(platformCount2);
        var platform3 = new PlatformBuilder().Build();
        Save(platform3);
        var platformCount3 = new GamenetPlatformCountsBuilder()
            .WithGamenetId(gamenet.Id)
            .WithPlatformId(platform3.Id)
            .WithSlotCount(3)
            .Build();
        Save(platformCount3);
        var dto = new UpdateGamenetPlatformsSlotCountsDto
        {
            newPlatformSlotCounts = new List<newPlatformSlotCountsDto>
            {
                new()
                {
                    PlatformId = platform1.Id,
                    Count = 10
                },
                new()
                {
                    PlatformId = platform2.Id,
                    Count = 20
                },
                new()
                {
                    PlatformId = platform3.Id,
                    Count = 3
                }
            }
        };

        await _sut.Update(dto, gamenet.Id);

        var result = ReadContext.Set<Gamenet>()
            .Include(_ => _.Platforms)
            .Single(g => g.Id == gamenet.Id);
        result.Platforms.Should().HaveCount(3);
        result.Platforms.Should().Contain(p =>
            p.PlatformId == platform1.Id && p.SlotCount == 10);
        result.Platforms.Should().Contain(p =>
            p.PlatformId == platform2.Id && p.SlotCount == 20);
        result.Platforms.Should().Contain(p =>
            p.PlatformId == platform3.Id && p.SlotCount == 3);
    }

    [Fact]
    public async Task
        Update_should_throw_GamenetNotFoundException_if_gamenet_not_exists_properly()
    {
        var gamenetId = -1;
        var dto = new UpdateGamenetPlatformsSlotCountsDto();

        var result = async () => await _sut.Update(dto, gamenetId);

        await result.Should().ThrowExactlyAsync<GamenetNotFoundException>();
    }

    [Fact]
    public async Task
        Update_should_throw_GamenetPlatformCountNotFoundException_if_gpc_not_exists_properly()
    {
        var gamenet = new GamenetBuilder().Build();
        Save(gamenet);
        var dto = new UpdateGamenetPlatformsSlotCountsDto
        {
            newPlatformSlotCounts = new List<newPlatformSlotCountsDto>
            {
                new()
                {
                    PlatformId = 1,
                    Count = 10
                }
            }
        };
        var result = async () => await _sut.Update(dto, gamenet.Id);
        
        await result.Should()
            .ThrowExactlyAsync<GamenetPlatformCountNotFoundException>();
    }

    [Fact]
    public async Task
        Update_should_throw_NewSlotCountLessThanPricesCountException_if_gamenet_not_exists()
    {
        var gamenet = new GamenetBuilder().Build();
        Save(gamenet);
        var platform = new PlatformBuilder().Build();
        Save(platform);
        var platformCount = new GamenetPlatformCountsBuilder()
            .WithGamenetId(gamenet.Id)
            .WithPlatformId(platform.Id)
            .WithSlotCount(3)
            .Build();
        Save(platformCount);
        var platformPrice = new GamenetPlatformPricesBuilder()
            .WithGamenetPlatformCountId(platformCount.Id)
            .WithGamenetPlatformCount(platformCount)
            .WithCount(2)
            .Build();
        Save(platformPrice);
        var dto = new UpdateGamenetPlatformsSlotCountsDto
        {
            newPlatformSlotCounts = new List<newPlatformSlotCountsDto>
            {
                new()
                {
                    PlatformId = platform.Id,
                    Count = 1
                }
            }
        };
        
        var result = async () => await _sut.Update(dto, gamenet.Id);
        
        await result.Should()
            .ThrowExactlyAsync<NewSlotCountLessThanMinLimitException>();
    }
    [Fact]
    public async Task
        Update_should_throw_NewSlotCountLessThanMinLimitException_if_new_slotCount_is_less_than_min_limit()
    {
        var gamenet = new GamenetBuilder().Build();
        Save(gamenet);
        var platform = new PlatformBuilder().Build();
        Save(platform);
        var platformCount = new GamenetPlatformCountsBuilder()
            .WithSlotCount(5)
            .WithGamenetId(gamenet.Id)
            .WithPlatformId(platform.Id)
            .Build();
        Save(platformCount);
        var platformPrice = new GamenetPlatformPricesBuilder()
            .WithGamenetPlatformCountId(platformCount.Id)
            .WithCount(2)
            .Build();
        Save(platformPrice);
        var platformPrice2 = new GamenetPlatformPricesBuilder()
            .WithGamenetPlatformCountId(platformCount.Id)
            .WithCount(3)
            .Build();
        Save(platformPrice2);
        var dto = new UpdateGamenetPlatformsSlotCountsDto
        {
            newPlatformSlotCounts = new List<newPlatformSlotCountsDto>
            {
                new()
                {
                    PlatformId = platform.Id,
                    Count = 1
                }
            }
        };
        
        var result = async () => await _sut.Update(dto, gamenet.Id);
        
        await result.Should()
            .ThrowExactlyAsync<NewSlotCountLessThanMinLimitException>();
    }
}