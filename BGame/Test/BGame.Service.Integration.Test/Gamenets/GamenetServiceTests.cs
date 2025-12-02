using BGame.Entities.Gamenets;
using BGame.Services.Gamenets;
using BGame.Services.Gamenets.Contracts;
using BGame.Services.Gamenets.Exceptions;
using BGame.Services.Users.Exceptions;
using BGame.TestTools.Gamenets;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;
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
    public async Task Add_should_throw_LandLicencePhoneIsNotValidException_if_phone_is_not_valid(string phone)
    {
        var user = new UserBuilder().Build();
        Save(user);
        var dto = new AddGamenetDtoBuilder()
            .WithUserId(user.Id)
            .WithLandLinePhone(phone)
            .Build();
        
        var result = async () => await _sut.Add(dto);
        
        await result.Should()
            .ThrowExactlyAsync<LandLinePhoneIsNotValidException>();
        
    }
}