using BGame.Entities.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices;
using BGame.Services.Gamenets.Exceptions;
using BGame.Services.Gamenets.GamenetPlatformCounts.Exceptions;
using BGame.Services.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices.Contracts;
using BGame.Services.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices.Exceptions;
using BGame.Services.Games.Platforms.Exceptions;
using BGame.TestTools.Gamenets;
using BGame.TestTools.Gamenets.GamenetPlatformCounts;
using BGame.TestTools.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices;
using BGame.TestTools.Games.Platforms;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;
using FluentAssertions;
using GamenetPlatformCountNotFoundException = BGame.Services.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices.Exceptions.GamenetPlatformCountNotFoundException;

namespace BGame.Service.Integration.Test.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices;

public class GamenetPlatformsPriceServiceTests : BusinessIntegrationTest
{
    private readonly GamenetPlatformsPriceService _sut;

    public GamenetPlatformsPriceServiceTests()
    {
        _sut = GamenetPlatformsPriceServiceFactory.Generate(SetupContext);
    }

    [Fact]
    public async Task Add_should_add_gamenetPlatformsPrice_properly()
    {
        var gamenet = new GamenetBuilder()
            .Build();
        Save(gamenet);
        var platform = new PlatformBuilder()
            .Build();
        Save(platform);
        var platformCount = new GamenetPlatformCountsBuilder()
            .WithGamenetId(gamenet.Id)
            .WithPlatformId(platform.Id)
            .Build();
        Save(platformCount);
        var dto = new AddGamenetPlatformsPriceDtoBuilder()
            .WithPlatformId(platform.Id)
            .Build();


        await _sut.Add(dto, gamenet.Id);

        
        var expected = ReadContext.Set<GamenetPlatformsPrice>()
            .Single();
        expected.Title.Should().Be(dto.Title);
        expected.Count.Should().Be(dto.Count);
        expected.PricePerHour.Should().Be(dto.PricePerHour);
        expected.IsVip.Should().Be(dto.IsVip);
        expected.GamenetPlatformCountId.Should().Be(platformCount.Id);
    }

    [Theory]
    [InlineData(-1, 1)]
    public async Task
        Add_should_throw_GamenetNotFoundException_when_gamenetId_not_found(
            long gamenetId, int platformId)
    {
        var dto = new AddGamenetPlatformsPriceDtoBuilder()
            .WithPlatformId(platformId)
            .Build();
        var result = async () => await _sut.Add(dto, gamenetId);


        await result.Should()
            .ThrowAsync<GamenetNotFoundException>();
    }

    [Theory]
    [InlineData(-1)]
    public async Task
        Add_should_throw_PlatformNotFoundException_when_platformId_not_found(
            int platformId)
    {
        var gamenet = new GamenetBuilder()
            .Build();
        Save(gamenet);
        var dto = new AddGamenetPlatformsPriceDtoBuilder()
            .WithPlatformId(platformId)
            .Build();

        var result = async () => await _sut.Add(dto, gamenet.Id);

        await result.Should()
            .ThrowAsync<PlatformNotFoundException>();
    }

    [Fact]
   
    public async Task
        Add_should_throw_GamenetPlatformCountNotFoundException_when_platformCount_not_found(
           )
    {
        var gamenet = new GamenetBuilder()
            .Build();
        Save(gamenet);
        var platform = new PlatformBuilder()
            .Build();
        Save(platform);
        var dto = new AddGamenetPlatformsPriceDtoBuilder()
            .WithPlatformId(platform.Id)
            .Build();

        var result = async () => await _sut.Add(dto, gamenet.Id);

        await result.Should()
            .ThrowAsync<GamenetPlatformCountNotFoundException>();
    }
    [Theory]
    [InlineData("same title")]
   
    public async Task
        Add_should_throw_GamenetPlatformPriceTitleExistsException_when_title_already_exists(string title)
    {
        
        var gamenet = new GamenetBuilder()
            .Build();
        Save(gamenet);
        var platform = new PlatformBuilder()
            .Build();
        Save(platform);
        var platformCount = new GamenetPlatformCountsBuilder()
            .WithGamenetId(gamenet.Id)
            .WithPlatformId(platform.Id)
            .Build();
        Save(platformCount);
        var platformPrice = new GamenetPlatformPricesBuilder()
            .WithTitle(title)
            .WithGamenetPlatformCountId(platformCount.Id)
            .Build();
        Save(platformPrice);
        var dto = new AddGamenetPlatformsPriceDtoBuilder()
            .WithPlatformId(platform.Id)
            .WithTitle(title)
            .Build();

        var result = async () => await _sut.Add(dto, gamenet.Id);

        await result.Should()
            .ThrowAsync<GamenetPlatformPriceTitleAlreadyExistsException>();
    }

    [Fact]
    public async Task
        Add_should_throw_PlatformPriceCountIsMoreThanRemainingException_when_count_is_more_than_slotCount()
    {
        
        var gamenet = new GamenetBuilder()
            .Build();
        Save(gamenet);
        var platform = new PlatformBuilder()
            .Build();
        Save(platform);
        var platformCount = new GamenetPlatformCountsBuilder()
            .WithGamenetId(gamenet.Id)
            .WithPlatformId(platform.Id)
            .WithSlotCount(5)
            .Build();
        Save(platformCount);
        var dto = new AddGamenetPlatformsPriceDtoBuilder()
            .WithPlatformId(platform.Id)
            .WithCount(6)
            .Build();
        
        var result = async () => await _sut.Add(dto, gamenet.Id);

        await result.Should()
            .ThrowAsync<PlatformPriceCountIsMoreThanRemainingException>();
    }

    [Fact]
    public async Task Delete_should_delete_gamenetPlatformPrice_properly()
    {
        var gamenet = new GamenetBuilder().Build();
        Save(gamenet);
        var platform = new PlatformBuilder().Build();
        Save(platform);
        var platformCount = new GamenetPlatformCountsBuilder()
            .WithGamenetId(gamenet.Id)
            .WithPlatformId(platform.Id)
            .Build();
        Save(platformCount);
        var platformPrice = new GamenetPlatformPricesBuilder()
            .WithGamenetPlatformCountId(platformCount.Id)
            .Build();
        Save(platformPrice);
        var platformPrice2 = new GamenetPlatformPricesBuilder()
            .WithGamenetPlatformCountId(platformCount.Id)
            .Build();
        Save(platformPrice2);
        
        await _sut.Delete(platformPrice.Id);

        var result = ReadContext.Set<GamenetPlatformsPrice>();

        result.Should().HaveCount(1);
        result.Should().NotContain(x => x.Id == platformPrice.Id);
        result.Should().Contain(x => x.Id == platformPrice2.Id);
    }

    [Fact]
    public async Task
        Delete_should_throw_GamenetPlatformPriceNotFoundException_when_gamenetPlatformPrice_not_found()
    {
        var platformPrice = -1;
        
        var result = async () => await _sut.Delete(platformPrice);

        await result.Should()
            .ThrowAsync<GamenetPlatformPriceNotFoundException>();
    }
    

    [Fact]
    public async Task Update_should_update_gamenetPlatformPrice_properly()
    {
        var gamenet = new GamenetBuilder()
            .Build();
        Save(gamenet);
        var platform = new PlatformBuilder()
            .Build();
        Save(platform);
        var platformCount = new GamenetPlatformCountsBuilder()
            .WithGamenetId(gamenet.Id)
            .WithPlatformId(platform.Id)
            .WithSlotCount(5)
            .Build();
        Save(platformCount);
        var platformPrice = new GamenetPlatformPricesBuilder()
            .WithGamenetPlatformCountId(platformCount.Id)
            .Build();
        Save(platformPrice);
        var platformPrice2 = new GamenetPlatformPricesBuilder()
            .WithGamenetPlatformCountId(platformCount.Id)
            .Build();
        Save(platformPrice2);
        var dto = new UpdateGamenetPlatformPriceDtoBuilder()
            .WithCount(2)
            .Build();

        await _sut.Update(dto, gamenet.Id,platformPrice.Id);

        var result = ReadContext.Set<GamenetPlatformsPrice>();
        result.Should().ContainSingle(pp =>
            pp.Id == platformPrice2.Id &&
            pp.IsVip == platformPrice2.IsVip &&
            pp.PricePerHour == platformPrice2.PricePerHour &&
            pp.Title == platformPrice2.Title &&
            pp.Count == platformPrice2.Count);
        result.Should().ContainSingle(pp =>
            pp.Id == platformPrice.Id &&
            pp.IsVip == dto.IsVip &&
            pp.PricePerHour == dto.PricePerHour &&
            pp.Title == dto.Title &&
            pp.Count == dto.Count);
    }
    [Fact]
    public async Task Update_should_update_gamenetPlatformPrice_when_title_has_not_change_properly()
    {
        var gamenet = new GamenetBuilder()
            .Build();
        Save(gamenet);
        var platform = new PlatformBuilder()
            .Build();
        Save(platform);
        var platformCount = new GamenetPlatformCountsBuilder()
            .WithGamenetId(gamenet.Id)
            .WithPlatformId(platform.Id)
            .WithSlotCount(5)
            .Build();
        Save(platformCount);
        var platformPrice = new GamenetPlatformPricesBuilder()
            .WithGamenetPlatformCountId(platformCount.Id)
            .Build();
        Save(platformPrice);
        var platformPrice2 = new GamenetPlatformPricesBuilder()
            .WithGamenetPlatformCountId(platformCount.Id)
            .Build();
        Save(platformPrice2);
        var dto = new UpdateGamenetPlatformPriceDtoBuilder()
            .WithTitle(platformPrice.Title)
            .WithCount(2)
            .Build();

        await _sut.Update(dto, gamenet.Id,platformPrice.Id);

        var result = ReadContext.Set<GamenetPlatformsPrice>();
        result.Should().ContainSingle(pp =>
            pp.Id == platformPrice2.Id &&
            pp.IsVip == platformPrice2.IsVip &&
            pp.PricePerHour == platformPrice2.PricePerHour &&
            pp.Title == platformPrice2.Title &&
            pp.Count == platformPrice2.Count);
        result.Should().ContainSingle(pp =>
            pp.Id == platformPrice.Id &&
            pp.IsVip == dto.IsVip &&
            pp.PricePerHour == dto.PricePerHour &&
            pp.Title == dto.Title &&
            pp.Count == dto.Count);
    }
    [Fact]
    public async Task
        Update_should_throw_GamenetPlatformPriceNotFoundException_when_gamenetPlatformPrice_not_found()
    {
        long gamenetId = -1;
        long platformPriceId = -1;
        var dto = new UpdateGamenetPlatformPriceDtoBuilder().Build();
        
        var result = async () => await _sut.Update(dto,gamenetId,platformPriceId);

        await result.Should()
            .ThrowAsync<GamenetPlatformPriceNotFoundException>();
    }

    [Fact]
    public async Task
        Update_should_throw_PlatformPriceCountIsMoreThanRemainingException_when_new_count_is_more_than_slotCount_properly()
    {
        var gamenet = new GamenetBuilder()
            .Build();
        Save(gamenet);
        var platform = new PlatformBuilder()
            .Build();
        Save(platform);
        var platformCount = new GamenetPlatformCountsBuilder()
            .WithGamenetId(gamenet.Id)
            .WithPlatformId(platform.Id)
            .WithSlotCount(5)
            .Build();
        Save(platformCount);
        var platformPrice = new GamenetPlatformPricesBuilder()
            .WithGamenetPlatformCountId(platformCount.Id)
            .WithCount(3)
            .Build();
        Save(platformPrice);
        var platformPrice2 = new GamenetPlatformPricesBuilder()
            .WithGamenetPlatformCountId(platformCount.Id)
            .WithCount(2)
            .Build();
        Save(platformPrice2);
        var dto = new UpdateGamenetPlatformPriceDtoBuilder()
            .WithCount(6)
            .Build();
        
        var result = async () => await _sut.Update(dto,gamenet.Id,platformPrice.Id);

        await result.Should()
            .ThrowAsync<PlatformPriceCountIsMoreThanRemainingException>();
    }

    [Fact]
    public async Task
        Update_should_throw_GamenetPlatformPriceTitleAlreadyExistsException_when_title_already_exists()
    {
        var gamenet = new GamenetBuilder()
            .Build();
        Save(gamenet);
        var platform = new PlatformBuilder()
            .Build();
        Save(platform);
        var platformCount = new GamenetPlatformCountsBuilder()
            .WithGamenetId(gamenet.Id)
            .WithPlatformId(platform.Id)
            .WithSlotCount(5)
            .Build();
        Save(platformCount);
        var platformPrice = new GamenetPlatformPricesBuilder()
            .WithGamenetPlatformCountId(platformCount.Id)
            .WithCount(3)
            .Build();
        Save(platformPrice);
        var platformPrice2 = new GamenetPlatformPricesBuilder()
            .WithGamenetPlatformCountId(platformCount.Id)
            .WithTitle("SAG")
            .WithCount(3)
            .Build();
        Save(platformPrice2);
        var dto = new UpdateGamenetPlatformPriceDtoBuilder()
            .WithTitle(platformPrice.Title)
            .WithCount(2)
            .Build();
        
        var result = async () => await _sut.Update(dto,gamenet.Id,platformPrice2.Id);

        await result.Should()
            .ThrowAsync<GamenetPlatformPriceTitleAlreadyExistsException>();
    }

}