using BGame.Entities.Gamers;
using BGame.Entities.Gamers.GamerProperties;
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

    [Fact]
    public async Task
        Add_create_and_add_new_gamer_with_primary_required_information_properly()
    {
        //Arrange
        var user = new UserBuilder().Build();
        Save(user);
        var dto = new AddGamerDtoBuilder()
            .WithUserId(user.Id)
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
        expected.CityId.Should().BeNull();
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
        expected.Platforms.Should().BeEmpty();
        expected.Games.Should().BeEmpty();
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
        var gamer2 = new GamerBuilder()
            .WithUserId(user2.Id)
            .Build();
        Save(gamer2);
        var platform = new PlatformBuilder()
            .WithForGamer(true)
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
            NicKName = "newNickName",
            PlatformId = platform.Id,
            CityId = city.Id,
        };

        await _sut.Update(gamer.UserId, updateGamerDto);

        var expected = await ReadContext.Set<Gamer>()
            .Include(g => g.Platforms)
            .ToListAsync();
        expected.Should().HaveCount(2);
        expected.Should().ContainEquivalentOf(gamer2);
        expected.Should().Contain(g => g.UserId == gamer.UserId &&
                                             g.Rank == gamer.Rank &&
                                             g.IsActive == gamer.IsActive &&
                                             g.IsDeleted == gamer.IsDeleted &&
                                             g.Gender == gamer.Gender &&
                                             g.BirthDate == gamer.BirthDate &&
                                             g.Experience.Level == gamer.Experience.Level &&
                                             g.Experience.LevelId == gamer.Experience.LevelId &&
                                             g.Experience.Xp == gamer.Experience.Xp &&
                                             g.NickName == updateGamerDto.NicKName &&
                                             g.CityId == updateGamerDto.CityId);
        expected.First(_ => _.Id == gamer.Id).Platforms.Should().HaveCount(1)
            .And.Contain(_ => _.PlatformId == platform.Id);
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
            NicKName = "newNickName",
            PlatformId = platform.Id,
            CityId = city.Id,
        };

        var expected = async () => await _sut.Update(gamerId, updateGamerDto);
        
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
            NicKName = "newNickName",
            PlatformId = platform.Id,
            CityId = cityId,
        };

        var expected = async () =>
            await _sut.Update(gamer.UserId, updateGamerDto);
        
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
            NicKName = "newNickName",
            PlatformId = platformId,
            CityId = city.Id,
        };

        var expected = async () =>
            await _sut.Update(gamer.UserId, updateGamerDto);
        
        await expected.Should().ThrowExactlyAsync<PlatformNotFoundException>();
    }

    [Fact]
    public async Task
        CompleteProfile_update_gamer_platformId_cityId_gameIds_properly()
    {
        var userId= Guid.NewGuid().ToString();
        var gamer = new GamerBuilder()
            .WithUserId(userId)
            .Build();
        Save(gamer);
        var game = new GameBuilder().Build();
        Save(game);
        var platform = new PlatformBuilder().Build();
        Save(platform);
        var province = new ProvinceBuilder().Build();
        Save(province);
        var city = new CityBuilder()
            .WithProvinceId(province.Id)
            .Build();
        Save(city);
        var dto = new CompleteGamerProfileDto()
        {
            CityId = city.Id,
            GameIds = new List<int>() { game.Id, game.Id },
            PlatformIds = new List<int>() { platform.Id, platform.Id }
        };

        await _sut.CompleteProfile(userId, dto);

        var expected = await ReadContext.Set<Gamer>()
            .Include(_ => _.Platforms)
            .Include(_ => _.Games)
            .SingleAsync();
        expected.UserId.Should().Be(userId);
        expected.CityId.Should().Be(dto.CityId);
        expected.Platforms.Should().HaveCount(1);
        expected.Platforms.All(_ =>
            dto.PlatformIds.Contains(_.PlatformId)).Should().BeTrue();
        expected.Games.Should().HaveCount(1);
        expected.Games.All(_=>
            dto.GameIds.Contains(_.GameId)).Should().BeTrue();
    }

    [Theory]
    [InlineData("fakeId")]
    public async Task CompleteProfile_throw_GamerNotFoundException_when_gamer_not_found(
            string userId)
    {
        var dto = new CompleteGamerProfileDto()
        {
            CityId = 1,
        };

        var actual = () => _sut.CompleteProfile(userId, dto);

        await actual.Should().ThrowExactlyAsync<GamerNotFoundException>();
    }

    [Theory]
    [InlineData(-1)]
    public async Task CompleteProfile_throw_CityNotFoundException_when_city_not_found(
        int cityId)
    {
        var userId = Guid.NewGuid().ToString();
        var gamer = new GamerBuilder()
            .WithUserId(userId)
            .Build();
        Save(gamer);
        var dto = new CompleteGamerProfileDto()
        {
            CityId = cityId,
        };

        var actual = () => _sut.CompleteProfile(userId, dto);

        await actual.Should().ThrowExactlyAsync<CityNotFoundException>();
    }

    [Theory]
    [InlineData(-1)]
    public async Task
        CompleteProfile_throw_SomePlatformsNotFoundException_when_one_or_more_platform_not_found(
            int fakePlatformId)
    {
        var userId = Guid.NewGuid().ToString();
        var gamer = new GamerBuilder()
            .WithUserId(userId)
            .Build();
        Save(gamer);
        var province = new ProvinceBuilder().Build();
        Save(province);
        var city = new CityBuilder()
            .WithProvinceId(province.Id)
            .Build();
        Save(city);
        var platform = new PlatformBuilder().Build();
        Save(platform);
        var dto = new CompleteGamerProfileDto()
        {
            CityId = city.Id,
            PlatformIds = new List<int>()
            {
                fakePlatformId,
                platform.Id
            }
        };
    }

    [Fact]
    public async Task CompleteProfile_throw_SomePlatformsNotFoundException_when_one_or_more_platform_is_not_for_gamer()
    {
        var userId = Guid.NewGuid().ToString();
        var gamer = new GamerBuilder()
            .WithUserId(userId)
            .Build();
        Save(gamer);
        var province = new ProvinceBuilder().Build();
        Save(province);
        var city = new CityBuilder()
            .WithProvinceId(province.Id)
            .Build();
        Save(city);
        var platform = new PlatformBuilder()
            .WithForGamer(false)
            .Build();
        Save(platform);
        var dto = new CompleteGamerProfileDto()
        {
            CityId = city.Id,
            PlatformIds = new List<int>()
            {
                platform.Id
            }
        };

        var actual = () => _sut.CompleteProfile(userId, dto);

        await actual.Should().ThrowExactlyAsync<SomePlatformsNotFoundException>();
    }

    [Theory]
    [InlineData(-1)]
    public async Task CompleteProfile_throw_SomeGamesNotFoundException_when_one_or_more_Game_not_found(
        int fakeGameId)
    {
        var userId = Guid.NewGuid().ToString();
        var gamer = new GamerBuilder()
            .WithUserId(userId)
            .Build();
        Save(gamer);
        var province = new ProvinceBuilder().Build();
        Save(province);
        var city = new CityBuilder()
            .WithProvinceId(province.Id)
            .Build();
        Save(city);
        var platform = new PlatformBuilder().Build();
        Save(platform);
        var game = new GameBuilder().Build();
        Save(game);
        var dto = new CompleteGamerProfileDto()
        {
            CityId = city.Id,
            PlatformIds = new List<int>()
            {
                platform.Id
            },
            GameIds = new List<int>()
            {
                fakeGameId,
                game.Id
            }
        };

        var actual = () => _sut.CompleteProfile(userId, dto);

        await actual.Should().ThrowExactlyAsync<SomeGamesNotFoundException>();
    }
}