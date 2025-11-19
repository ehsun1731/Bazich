using BGame.Entities.Games.Platforms;
using BGame.Services.Games.Platforms.Contracts;
using BGame.Services.Games.Platforms.Contracts.DTOs.Request;
using BGame.Services.Games.Platforms.Exceptions;
using BGame.TestTools.Games.Platforms;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace BGame.Service.Integration.Test.Games.Platforms;

public class PlatformServiceTests : BusinessIntegrationTest
{
    private readonly PlatformService _sut;

    public PlatformServiceTests()
    {
        _sut = PlatformServiceFactory.Generate(SetupContext);
    }

    [Theory]
    [InlineData(null, true, true)]
    [InlineData("notNull", false, true)]
    [InlineData("notNull", true, false)]
    public async Task Add_create_and_add_new_platform_properly(
        string? description, bool forGamer, bool forGamenet)
    {
        //Arrange
        var dto = new AddPlatformDto()
        {
            Title = new string('T', 100),
            Description =
                description is "notNull" ? new string('D', 250) : null,
            Media = new string('M', 36),
            ForGamer = forGamer,
            ForGamenet = forGamenet
        };

        //Act
        await _sut.Add(dto);

        //Assert
        var expected = await ReadContext.Set<Platform>().ToListAsync();
        expected.Should().HaveCount(1)
            .And.Contain(_ =>
                _.Title == dto.Title &&
                _.Description == dto.Description &&
                _.Media == dto.Media &&
                _.ForGamenet == dto.ForGamenet &&
                _.ForGamer == dto.ForGamer);
    }

    [Fact]
    public async Task
        Add_throw_PlatformTitleTooLongException_when_title_is_over_100_length()
    {
        //Arrange
        var dto = new AddPlatformDto()
        {
            Title =new string('T',101),
            Description = "A Nostalgic Platform",
            Media = Guid.NewGuid().ToString(),
            ForGamer = true,
            ForGamenet = true
        };

        //Act
        var expected = async () => await _sut.Add(dto);

        //Assert
        await expected.Should()
            .ThrowExactlyAsync<PlatformTitleTooLongException>();
    }

    [Fact]
    public async Task
        Add_throw_PlatformDescriptionTooLongException_when_Description_is_over_250_length()
    {
        //Arrange
        var dto = new AddPlatformDto()
        {
            Title ="atari",
            Description = new string('D',251),
            Media = Guid.NewGuid().ToString(),
            ForGamer = true,
            ForGamenet = true
        };

        //Act
        var expected = async () => await _sut.Add(dto);

        //Assert
        await expected.Should()
            .ThrowExactlyAsync<PlatformDescriptionTooLongException>();
    }

    [Fact]
    public async Task
        Add_throw_PlatformMediaTooLongException_when_Media_is_over_36_length()
    {
        //Arrange
        var dto = new AddPlatformDto()
        {
            Title ="atari",
            Description = "A Nostalgic Platform",
            Media = new string('D',37),
            ForGamer = true,
            ForGamenet = true
        };

        //Act
        var expected = async () => await _sut.Add(dto);

        //Assert
        await expected.Should()
            .ThrowExactlyAsync<PlatformMediaTooLongException>();
    }

    [Fact]
    public async Task
        Add_throw_PlatformAudienceNotSpecifiedException_when_both_ForGamer_and_ForGamenet_are_false()
    {
        //Arrange
        var dto = new AddPlatformDto()
        {
            Title = "atari",
            Description = "A Nostalgic Platform",
            Media = Guid.NewGuid().ToString(),
            ForGamer = false,
            ForGamenet = false
        };

        //Act
        var expected = async () => await _sut.Add(dto);

        //Assert
        await expected.Should()
            .ThrowExactlyAsync<PlatformAudienceNotSpecifiedException>();
    }

    [Fact]
    public async Task
        Add_throw_PlatformTitleIsDuplicatedException_when_Title_is_duplicated()
    {
        //Arrange
        var title = "atari";
        var platform = new PlatformBuilder()
            .WithTitle(title)
            .Build();
        Save(platform);
        var dto = new AddPlatformDto()
        {
            Title = title,
            Description = "A Nostalgic Platform",
            Media = Guid.NewGuid().ToString(),
            ForGamer = true,
            ForGamenet = true
        };

        //Act
        var expected = async () => await _sut.Add(dto);

        //Assert
        await expected.Should()
            .ThrowExactlyAsync<PlatformTitleIsDuplicatedException>();
    }
}