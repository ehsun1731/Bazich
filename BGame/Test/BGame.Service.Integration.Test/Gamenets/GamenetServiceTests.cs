using System.Reflection.Metadata.Ecma335;
using BGame.Entities.Gamenets;
using BGame.Services.Common.DTOs;
using BGame.Services.Gamenets.Contracts;
using BGame.Services.Gamenets.Contracts.DTOs.Request;
using BGame.Services.Gamenets.Exceptions;
using BGame.Services.Games.Platforms.Exceptions;
using BGame.Services.Locations.Cities.Exceptions;
using BGame.Services.Users.Exceptions;
using BGame.TestTools.Gamenets;
using BGame.TestTools.Gamenets.DTOs;
using BGame.TestTools.Games.Platforms;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;
using BGame.TestTools.Locations.Cities;
using BGame.TestTools.Locations.Provinces;
using BGame.TestTools.Users;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace BGame.Service.Integration.Test.Gamenets;

public class GamenetServiceTests : BusinessIntegrationTest
{
    private readonly GamenetService _sut;

    public GamenetServiceTests()
    {
        _sut = GamenetServiceFactory.Generate(SetupContext);
    }

    [Fact]
    public async Task Add_should_add_gamenet_with_primary_required_information_properly()
    {
        var user = new UserBuilder().Build();
        Save(user);
        var dto = new AddGamenetDtoBuilder()
            .WithUserId(user.Id)
            .Build();

        await _sut.Add(dto);

        var expected = await ReadContext.Set<Gamenet>().SingleAsync();
        expected.UserId.Should().Be(user.Id);
        expected.Name.Should().Be(dto.Name);
        expected.Licence.Should().Be(dto.Licence);
        expected.LandLinePhone.Should().Be(dto.LandLinePhone);
        expected.Description.Should().BeNull();
        expected.Rank.Should().Be(0);
        expected.Xp.Should().Be(0);
        expected.IsDeleted.Should().Be(false);
        expected.IsValid.Should().Be(false);
        expected.BigPoster.Should().BeNull();
        expected.Description.Should().BeNull();
    }

    [Theory]
    [InlineData("invalid-userId")]
    public async Task Add_should_throw_UserNotFoundException_if_userId_does_not_exist(string userId)
    {
        var dto = new AddGamenetDtoBuilder()
            .WithUserId(userId)
            .Build();

        var result = async () => await _sut.Add(dto);

        await result.Should()
            .ThrowExactlyAsync<UserNotFoundException>();
    }


    [Theory]
    [InlineData("invalid-licence")]
    [InlineData("12 34")]
    [InlineData("ABC123")]
    [InlineData("۱۲۳۴۵۶۷۸۹A")]
    public async Task Add_should_throw_InvalidLicenceException_if_licence_is__not_invalid(string invalidLicence)
    {
        var user = new UserBuilder().Build();
        Save(user);
        var dto = new AddGamenetDtoBuilder()
            .WithUserId(user.Id)
            .WithLicence(invalidLicence)
            .Build();

        var result = async () => await _sut.Add(dto);

        await result.Should()
            .ThrowExactlyAsync<InvalidLicenceException>();
    }

    [Theory]
    [InlineData("123123")]
    public async Task Add_should_throw_LicenceIsAlreadyExistsException_if_licence_is_already_exists(string licence)
    {
        var user = new UserBuilder().Build();
        Save(user);
        var gamenet = new GamenetBuilder()
            .WithUserId(user.Id)
            .WithLicence(licence)
            .Build();
        Save(gamenet);
        var dto = new AddGamenetDtoBuilder()
            .WithUserId(user.Id)
            .WithLicence(licence)
            .Build();
        
        var result = async () => await _sut.Add(dto);
        
        await result.Should()
            .ThrowExactlyAsync<LicenceIsAlreadyExistsException>();
    }

    [Theory]
    [InlineData("")]
    [InlineData("123")]
    [InlineData("12345678901")]
    [InlineData("abcd567890")]
    [InlineData("12-3456789")]
    [InlineData("1111111111")]
    [InlineData("1234567890")]
    public async Task Add_should_throw_InvalidLandLinePhoneException_if_phone_is_not_valid(string phone)
    {
        var user = new UserBuilder().Build();
        Save(user);
        var dto = new AddGamenetDtoBuilder()
            .WithUserId(user.Id)
            .WithLandLinePhone(phone)
            .Build();
        
        var result = async () => await _sut.Add(dto);
        
        await result.Should()
            .ThrowExactlyAsync<InvalidLandLinePhoneException>();
        
    }

    [Fact]
    public async Task CompleteProfile_should_update_gamenet_profile_properly()
    {
        var userId = Guid.NewGuid().ToString();
        var platform = new PlatformBuilder().Build();
        Save(platform);
        var province = new ProvinceBuilder().Build();
        Save(province);
        var city = new CityBuilder()
            .WithProvinceId(province.Id)
            .Build();
        Save(city);
        var gamenet = new GamenetBuilder()
            .WithUserId(userId)
            .Build();
        Save(gamenet);
        var dto = new CompleteGamenetProfileDtoBuilder()
            .WithCityId(city.Id)
            .WithPlatformsAndCounts(new List<int>()
            {
                platform.Id
            })
            .Build();
        
        await _sut.CompleteProfile(userId, dto);
        
        var expected = await ReadContext.Set<Gamenet>()
            .Include(_=>_.Platforms)
            .SingleAsync();
        expected.Id.Should().Be(gamenet.Id);
        expected.UserId.Should().Be(userId);
        expected.Name.Should().Be(gamenet.Name);
        expected.Licence.Should().Be(gamenet.Licence);
        expected.Xp.Should().Be(gamenet.Xp);
        expected.Rank.Should().Be(gamenet.Rank);
        expected.Description.Should().Be(gamenet.Description);
        expected.LandLinePhone.Should().Be(gamenet.LandLinePhone);
        expected.BigPoster.Should().Be(gamenet.BigPoster);
        expected.IsValid.Should().Be(gamenet.IsValid);
        expected.IsDeleted.Should().Be(gamenet.IsDeleted);
        expected.Direction.Address.Should().Be(dto.Address);
        expected.Direction.CityId.Should().Be(dto.CityId);
        expected.Platforms.Should().HaveCount(1);
        var expectedPlatform = expected.Platforms.Single();
        expectedPlatform.PlatformId.Should().Be(dto.PlatformsCount[0].PlatformId);
        expectedPlatform.SlotCount.Should().Be(dto.PlatformsCount[0].Count);
        expectedPlatform.GamenetId.Should().Be(gamenet.Id);
   }

    [Fact]
    public async Task
        CompleteProfile_throw_PlatformCountHasConflictingException_when_list_has_tow_same_platform_id()
    {
        var dto = new CompleteGamenetProfileDtoBuilder()
            .WithPlatformsAndCounts(new List<int>() { 1, 1 })
            .Build();
        
        var actual = () =>  _sut.CompleteProfile("userId", dto);

        await actual.Should().ThrowExactlyAsync<PlatformCountHasConflictingException>();
    }

    [Theory]
    [InlineData(90.1,180)]
    [InlineData(90,180.1)]
    [InlineData(-90.1,-180)]
    [InlineData(-90,-180.1)]
    public async Task
        CompleteProfile_throw_InvalidCoordinateException_when_coordinate_lat_or_long_is_invalid(
            double lat, double lng)
    {
        var dto = new CompleteGamenetProfileDtoBuilder()
            .WithCoordinate(lat,lng)
            .Build();
        
        var actual = () =>  _sut.CompleteProfile("userId", dto);

        await actual.Should().ThrowExactlyAsync<InvalidCoordinateException>();
    }
    
    [Theory]
    [InlineData("fakeId")]
    public async Task CompleteProfile_throw_GamenetNotFoundException_when_gamenet_not_found(
        string userId)
    {
        var dto = new CompleteGamenetProfileDtoBuilder().Build();

        var actual = () =>  _sut.CompleteProfile(userId, dto);

        await actual.Should().ThrowExactlyAsync<GamenetNotFoundException>();
    }
    [Theory]
    [InlineData(-1)]
    public async Task CompleteProfile_throw_CityNotFoundException_when_city_not_found(
        int cityId)
    {
        var userId = Guid.NewGuid().ToString();
        var gamenet = new GamenetBuilder()
            .WithUserId(userId)
            .Build();
        Save(gamenet);
        var dto = new CompleteGamenetProfileDtoBuilder()
            .WithCityId(cityId)
            .Build();

        var actual = () => _sut.CompleteProfile(userId, dto);

        await actual.Should().ThrowExactlyAsync<CityNotFoundException>();
    }

    [Theory]
    [InlineData(-1)]
    public async Task CompleteProfile_throw_SomePlatformsNotFoundException_when_one_or_more_platform_not_found(
        int fakePlatformId)
    {
        var userId = Guid.NewGuid().ToString();
        var gamenet = new GamenetBuilder()
            .WithUserId(userId)
            .Build();
        Save(gamenet);
        var platform = new PlatformBuilder().Build();
        Save(platform);
        var province = new ProvinceBuilder().Build();
        Save(province);
        var city = new CityBuilder()
            .WithProvinceId(province.Id)
            .Build();
        Save(city);
        var dto = new CompleteGamenetProfileDtoBuilder()
            .WithCityId(city.Id)
            .WithPlatformsAndCounts(new List<int>()
            {
                fakePlatformId,
                platform.Id
            })
            .Build();
         
        var result = () => _sut.CompleteProfile(userId, dto);

        await result.Should().ThrowExactlyAsync<SomePlatformsNotFoundException>();


    }
    [Fact]
    public async Task 
        CompleteProfile_throw_SomePlatformsNotFoundException_when_one_or_more_platform_is_not_for_gamenet()
    {
        var userId = Guid.NewGuid().ToString();
        var gamenet = new GamenetBuilder()
            .WithUserId(userId)
            .Build();
        Save(gamenet);
        var platform = new PlatformBuilder()
            .WithForGamer(true)
            .WithForGamenet(false)
            .Build();
        Save(platform);
        var province = new ProvinceBuilder().Build();
        Save(province);
        var city = new CityBuilder()
            .WithProvinceId(province.Id)
            .Build();
        Save(city);
        var dto = new CompleteGamenetProfileDtoBuilder()
            .WithCityId(city.Id)
            .WithPlatformsAndCounts(new List<int>()
            {
                platform.Id
            })
            .Build();
         
        var result = () => _sut.CompleteProfile(userId, dto);

        await result.Should().ThrowExactlyAsync<SomePlatformsNotFoundException>();


    }

    [Fact]
    public async Task UpdateDirection_should_update_direction_properly()
    {
        var gamenet = new GamenetBuilder().Build();
        Save(gamenet);
        var province = new ProvinceBuilder().Build();
        Save(province);
        var city = new CityBuilder()
            .WithProvinceId(province.Id)
            .Build();
        Save(city);
        var dto = new UpdateDirectionDto()
        {
            CityId = city.Id,
            Address = "dto address",
            Coordinate = new CoordinateDto()
            {
                Lat = 90.1,
                Long = 90.1
            }
        };

        await _sut.UpdateDirection(dto, gamenet.Id);

        var result = ReadContext.Set<Gamenet>()
            .FirstOrDefault(_ => _.Id == gamenet.Id);
        result!.UserId.Should().Be(gamenet.UserId);
        result.Name.Should().Be(gamenet.Name);
        result.Licence.Should().Be(gamenet.Licence);
        result.Xp.Should().Be(gamenet.Xp);
        result.Rank.Should().Be(gamenet.Rank);
        result.Description.Should().Be(gamenet.Description);
        result.LandLinePhone.Should().Be(gamenet.LandLinePhone);
        result.BigPoster.Should().Be(gamenet.BigPoster);
        result.IsValid.Should().Be(gamenet.IsValid);
        result.IsDeleted.Should().Be(gamenet.IsDeleted);
        result.Direction.CityId.Should().Be(dto.CityId);
        result.Direction.Address.Should().Be(dto.Address);
        result.Direction.Coordinate.Latitude.Should().Be(dto.Coordinate.Lat);
        result.Direction.Coordinate.Longitude.Should().Be(dto.Coordinate.Long);
    }

    [Fact]
    public async Task
        UpdateDirection_should_throw_GamenetNotFoundException_when_gamenet_not_found_properly()
    {
        long gamenetId = -1;
        var province=new ProvinceBuilder().Build();
        Save(province);
        var city = new CityBuilder()
            .WithProvinceId(province.Id)
            .Build();
        Save(city);
        var dto = new UpdateDirectionDto()
        {
            CityId = city.Id,
            Address = "dto address",
            Coordinate = new CoordinateDto()
            {
                Lat = 90.1,
                Long = 90.1
            }
        };

        var result = async () => await _sut.UpdateDirection(dto, gamenetId);

        await result.Should()
            .ThrowAsync<GamenetNotFoundException>();
    }

    [Fact]
    public async Task UpdateDirection_should_throw_CityNotFoundException_when_cityId_not_found_properly()
    {
        var gamenet = new GamenetBuilder().Build();
        Save(gamenet);
        var dto = new UpdateDirectionDto()
        {
            CityId = 1,
            Address = "dto address",
            Coordinate = new CoordinateDto()
            {
                Lat = 90.1,
                Long = 90.1
            }
        };
        
        var result = async () => await _sut.UpdateDirection(dto,gamenet.Id);

        await result.Should()
            .ThrowAsync<CityNotFoundException>();
    }
}

