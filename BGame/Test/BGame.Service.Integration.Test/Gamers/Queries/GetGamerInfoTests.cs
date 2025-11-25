using BGame.Entities.Locations.Cities;
using BGame.Persistence.Gamers.Queries;
using BGame.Services.Gamers.Contracts.DTOs.Response;
using BGame.Services.Gamers.Contracts.Queries;
using BGame.TestTools.Gamers;
using BGame.TestTools.Games.Platforms;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;
using BGame.TestTools.Locations.Cities;
using BGame.TestTools.Locations.Provinces;
using BGame.TestTools.Users;
using FluentAssertions;

namespace BGame.Service.Integration.Test.Gamers.Queries;

public class GetGamerInfoTests : BusinessIntegrationTest
{
    private readonly GetGamerInfoQuery _sut;

    public GetGamerInfoTests()
    {
        _sut = new EfGetGamerInfoQuery(SetupContext);
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData("notNull", "notNull")]
    public async Task
        GetGamerInfoQuery_should_return_gamer_profile_info_properly(
            string? avatar, string? email)
    {
        var user = new UserBuilder()
            .WithEmail(email)
            .Build();
        Save(user);
        var province = new ProvinceBuilder()
            .Build();
        Save(province);
        var city = new CityBuilder()
            .WithProvinceId(province.Id)
            .Build();
        Save(city);
        var platform = new PlatformBuilder()
            .Build();
        Save(platform);
        var gamer = new GamerBuilder()
            .WithUserId(user.Id)
            .WithCityId(city.Id)
            .WithPlatformId(platform.Id)
            .WithAvatar(avatar)
            .WithIsActive(true)
            .Build();
        Save(gamer);

        var result = await _sut.Execute(user.Id);

        result.City.Id.Should().Be(city.Id);
        result.City.Title.Should().Be(city.Name);
        result.Avatar.Should().Be(gamer.Avatar);
        result.NickName.Should().Be(gamer.NickName);
        result.FirstName.Should().Be(user.FirstName);
        result.LastName.Should().Be(user.LastName);
        result.Email.Should().Be(user.Email);
        result.Username.Should().Be(user.Username);
        result.PlatformId.Should().Be(gamer.Platforms.First().PlatformId);
    }

    [Fact]
    public async Task Execute_returns_null_when_no_gamer_info_exist()
    {
        var user = new UserBuilder()
            .Build();
        Save(user);

        var result = await _sut.Execute(user.Id);

        Assert.Null(result);
    }
}