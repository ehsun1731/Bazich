using BGame.Entities.Gamers;
using BGame.Entities.Gamers.GamerProperties;
using BGame.Entities.Users;
using BGame.Services.Gamers.Contracts;
using BGame.Services.Gamers.Contracts.DTOs.Request;
using BGame.Services.Gamers.Exceptions;
using BGame.Services.Games.Exceptions;
using BGame.Services.Games.Platforms.Exceptions;
using BGame.Services.Locations.Cities.Exceptions;
using BGame.Services.Users.Exceptions;
using BGame.TestTools.Gamers;
using BGame.TestTools.Gamers.DTOs;
using BGame.TestTools.Games;
using BGame.TestTools.Games.Platforms;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;
using BGame.TestTools.Locations.Cities;
using BGame.TestTools.Locations.Provinces;
using BGame.TestTools.Users;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace BGame.Service.Integration.Test.Gamers;

public class GamerServiceTests : BusinessIntegrationTest
{
    private readonly GamerService _sut;

    public GamerServiceTests()
    {
        _sut = GamerServiceFactory.Generate(SetupContext);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("notNull")]
    public async Task
        Add_create_and_add_new_gamer_with_primary_required_information_properly(
            string? avatar)
    {
        //Arrange
        var user = new UserBuilder().Build();
        Save(user);
        var platform = new PlatformBuilder().Build();
        Save(platform);
        var firstGame = new GameBuilder().Build();
        Save(firstGame);
        var secondGame = new GameBuilder().Build();
        Save(secondGame);
        var province = new ProvinceBuilder().Build();
        Save(province);
        var city = new CityBuilder()
            .WithProvinceId(province.Id)
            .Build();
        Save(city);
        var dto = new AddGamerDtoBuilder()
            .WithUserId(user.Id)
            .WithPlatformId(platform.Id)
            .WithGameIds(new List<int>()
            {
                firstGame.Id,
                secondGame.Id,
                secondGame.Id
            })
            .WithAvatar(avatar)
            .WithCityId(city.Id)
            .Build();

        //Act
        await _sut.Add(dto);

        //Assert
        var expected = ReadContext.Set<Gamer>()
            .Include(_ => _.Platforms)
            .Include(_ => _.Games)
            .Single();
        expected.UserId.Should().Be(user.Id);
        expected.Gender.Should().Be(dto.Gender);
        expected.CityId.Should().Be(dto.CityId);
        expected.Avatar.Should().Be(dto.Avatar);
        expected.NickName.Should().Be(dto.NickName);
        expected.BirthDate.Should().Be(dto.BirthDate);
        expected.IsActive.Should().BeTrue();
        expected.IsDeleted.Should().BeFalse();
        expected.Experience.Should().BeEquivalentTo(new GamerExperience()
        {
            Level = 0,
            Xp = 0,
            LevelId = 0
        });
        expected.Platforms.Single().PlatformId.Should().Be(dto.PlatformId);
        expected.Games.Should().HaveCount(2)
            .And.ContainSingle(_ => _.GameId == firstGame.Id)
            .And.ContainSingle(_ => _.GameId == secondGame.Id);
    }

    [Fact]
    public async Task Add_throw_UserNotFoundException_when_user_not_found()
    {
        //Arrange
        var dto = new AddGamerDtoBuilder()
            .Build();

        //Act
        var expected = async () => await _sut.Add(dto);

        //Assert
        await expected.Should().ThrowExactlyAsync<UserNotFoundException>();
    }

    [Fact]
    public async Task Add_throw_PlatformNotFoundException_when_platform_not_found()
    {
        //Arrange
        var user = new UserBuilder().Build();
        Save(user);
        var dto = new AddGamerDtoBuilder()
            .WithUserId(user.Id)
            .Build();

        //Act
        var expected = async () => await _sut.Add(dto);

        //Assert
        await expected.Should().ThrowExactlyAsync<PlatformNotFoundException>();
    }

    [Fact]
    public async Task Add_throw_CityNotFoundException_when_city_not_found()
    {
        //Arrange
        var user = new UserBuilder().Build();
        Save(user);
        var platform = new PlatformBuilder().Build();
        Save(platform);
        var dto = new AddGamerDtoBuilder()
            .WithUserId(user.Id)
            .WithPlatformId(platform.Id)
            .Build();

        //Act
        var expected = async () => await _sut.Add(dto);

        //Assert
        await expected.Should().ThrowExactlyAsync<CityNotFoundException>();
    }

    [Fact]
    public async Task Add_throw_SomeGamesNotFoundException_when_one_or_more_games_not_found()
    {
        //Arrange
        var fakeGameId = -1;
        var user = new UserBuilder().Build();
        Save(user);
        var platform = new PlatformBuilder().Build();
        Save(platform);
        var province = new ProvinceBuilder().Build();
        Save(province);
        var city = new CityBuilder()
            .WithProvinceId(province.Id)
            .Build();
        Save(city);
        var game = new GameBuilder().Build();
        Save(game);
        var dto = new AddGamerDtoBuilder()
            .WithUserId(user.Id)
            .WithPlatformId(platform.Id)
            .WithCityId(city.Id)
            .WithGameIds(new List<int>()
            {
                fakeGameId,
                game.Id
            })
            .Build();

        //Act
        var expected = async () => await _sut.Add(dto);

        //Assert
        await expected.Should().ThrowExactlyAsync<SomeGamesNotFoundException>();
    }

    [Fact]
    public async Task Update_should_update_gamer_info_properly()
    {
        var user = new UserBuilder()
            .Build();
        Save(user);
        var gamer = new GamerBuilder()
            .WithUserId(user.Id)
            .Build();
        Save(gamer);
        var user2 = new UserBuilder()
            .Build();
        Save(user2);
        var fakeGamer = new GamerBuilder()
            .WithUserId(user2.Id)
            .Build();
        Save(fakeGamer);
        var platform = new PlatformBuilder()
            .Build();
        Save(platform);
        var province = new ProvinceBuilder().Build();
        Save(province);
        var city = new CityBuilder()
            .WithProvinceId(province.Id)
            .Build();
        Save(city);
        var updateGamerDto = new UpdateGamerDto()
        {
            Avatar = "newAvatar",
            NicKName = "newNickName",
            PlatformId = platform.Id,
            CityId = city.Id,
        };

        await _sut.Update(updateGamerDto, gamer.UserId);

        var expectedGamers = await ReadContext.Set<Gamer>()
            .Include(gamer => gamer.Platforms)
            .ToListAsync();
        expectedGamers.Should().HaveCount(2);
        expectedGamers.Should().ContainEquivalentOf(fakeGamer);
        expectedGamers.Should().Contain(g => g.UserId == gamer.UserId &&
                                             g.Rank == gamer.Rank &&
                                             g.InviteCode == gamer.InviteCode &&
                                             g.IsActive == gamer.IsActive &&
                                             g.IsDeleted == gamer.IsDeleted &&
                                             g.Gender == gamer.Gender &&
                                             g.BirthDate == gamer.BirthDate &&
                                             g.Experience.Level == gamer.Experience.Level &&
                                             g.Experience.LevelId == gamer.Experience.LevelId &&
                                             g.Experience.Xp == gamer.Experience.Xp &&
                                             g.Avatar == updateGamerDto.Avatar &&
                                             g.NickName == updateGamerDto.NicKName &&
                                             g.CityId == updateGamerDto.CityId);
        //g.Platforms.first.Plat Id == dto.Plat Id?);
    }

    [Theory]
    [InlineData("fakeId")]
    public async Task Update_throw_GamerNotFoundException_when_gamer_not_found(string gamerId)
    {
        var platform = new PlatformBuilder()
            .Build();
        Save(platform);
        var province = new ProvinceBuilder().Build();
        Save(province);
        var city = new CityBuilder()
            .WithProvinceId(province.Id)
            .Build();
        Save(city);
        var updateGamerDto = new UpdateGamerDto()
        {
            Avatar = "newAvatar",
            NicKName = "newNickName",
            PlatformId = platform.Id,
            CityId = city.Id,
        };

        var expected = async () => await _sut.Update(updateGamerDto, gamerId);
        
        await expected.Should().ThrowExactlyAsync<GamerNotFoundException>();
    }
    [Theory]
    [InlineData(-1)]
    public async Task Update_throw_CityNotFoundException_when_city_not_found(int cityId)
    {
        var platform = new PlatformBuilder()
            .Build();
        Save(platform);
        var user = new UserBuilder()
            .Build();
        Save(user);
        var gamer = new GamerBuilder()
            .WithUserId(user.Id)
            .Build();
        Save(gamer); 
        var updateGamerDto = new UpdateGamerDto()
        {
            Avatar = "newAvatar",
            NicKName = "newNickName",
            PlatformId = platform.Id,
            CityId = cityId,
        };

        var expected = async () => await _sut.Update(updateGamerDto, gamer.UserId);
        
        await expected.Should().ThrowExactlyAsync<CityNotFoundException>();
    }
    [Theory]
    [InlineData(-1)]
    public async Task Update_throw_PlatformNotFoundException_when_platform_not_found(int platformId)
    {
       
        var user = new UserBuilder()
            .Build();
        Save(user);
        var gamer = new GamerBuilder()
            .WithUserId(user.Id)
            .Build();
        Save(gamer); 
        var province = new ProvinceBuilder().Build();
        Save(province);
        var city = new CityBuilder()
            .WithProvinceId(province.Id)
            .Build();
        Save(city);
        var updateGamerDto = new UpdateGamerDto()
        {
            Avatar = "newAvatar",
            NicKName = "newNickName",
            PlatformId = platformId,
            CityId = city.Id,
        };

        var expected = async () => await _sut.Update(updateGamerDto, gamer.UserId);
        
        await expected.Should().ThrowExactlyAsync<PlatformNotFoundException>();
    }
}