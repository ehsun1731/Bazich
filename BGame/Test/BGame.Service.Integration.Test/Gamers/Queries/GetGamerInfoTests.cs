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

    [Fact]
    public async Task GetGamerInfoQuery_should_return_gamer_profile_info_properly()
    {
        var user = new UserBuilder()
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
            .Build();
        Save(gamer);

        var expected = await _sut.Execute(user.Id);

        expected.City.Id.Should().Be(city.Id);
        expected.City.Title.Should().Be(city.Name);
        expected.Avatar.Should().Be(gamer.Avatar);
        expected.NickName.Should().Be(gamer.NickName);
        expected.FirstName.Should().Be(user.FirstName);
        expected.LastName.Should().Be(user.LastName);
        expected.Email.Should().Be(user.Email);
        expected.Username.Should().Be(user.Username);
        expected.PlatformId.Should().Be(gamer.Platforms.First().PlatformId);
    }
    [Fact]
    public async Task Execute_returns_null_when_no_gamer_info_exist()
    {
        var user = new UserBuilder().Build();
        Save(user);

        var result = await _sut.Execute(user.Id);

        Assert.Null(result);
    }
}