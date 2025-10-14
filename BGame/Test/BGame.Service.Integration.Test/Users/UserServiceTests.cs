using System.Runtime.InteropServices.JavaScript;
using BGame.Entities.Users;
using BGame.Services.Users.Contracts;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;
using BGame.TestTools.Users;
using FluentAssertions;
using Microsoft.EntityFrameworkCore.Storage.Json;

namespace BGame.Service.Integration.Test.Users;

public class UserServiceTests : BusinessIntegrationTest
{
    private readonly UserService _sut;

    public UserServiceTests()
    {
        _sut = UserServiceFactory.Generate(SetupContext);
    }

    [Fact]
    public async Task user_phoneNumber_is_exist_true_properly()
    {
        var user1 = new User()
        {
            Username = "ehsan",
            PhoneNumber = "09177393126",
            Password = "password",
            IsDeleted = false,
            CreationAt = DateTime.UtcNow,
        };
        Save(user1);
        var user2 = new User()
        {
            Username = "ehsan2",
            PhoneNumber = "09177393127",
            Password = "password",
            IsDeleted = false,
            CreationAt = DateTime.UtcNow,
        };
        Save(user2);

        var actual = await _sut.IsGamerPhoneNumberExists(user1.PhoneNumber);

        actual.Should().NotBeNull();
        actual.IsExists.Should().BeTrue();
    }

    [Theory]
    [InlineData("09177393127")]
    public async Task user_phoneNumber_is_exist_false_properly(string phoneNumber)
    {
        var user = new User()
        {
            Username = "ehsan",
            PhoneNumber = "09177393126",
            Password = "password",
            IsDeleted = true,
            CreationAt = DateTime.UtcNow,
        };
        Save(user);

        var actual = await _sut.IsGamerPhoneNumberExists(phoneNumber);
        
        actual.Should().NotBeNull();
        actual.IsExists.Should().BeFalse();
    }

    [Fact]
    public async Task user_gamer_email_is_exist_true_properly()
    {
        var user1 = new User()
        {
            Username = "ehsan",
            PhoneNumber = "09177393126",
            Password = "password",
            IsDeleted = false,
            CreationAt = DateTime.UtcNow,
            Email = "ehsan@gmail.com",
        };
        Save(user1);

        var actual = await _sut.DoesGamerEmailExists(user1.Email);

        actual.Should().NotBeNull();
        actual.IsExists.Should().BeTrue();
    }

    [Theory]
    [InlineData("ehsan2@gmail.com")]
    public async Task user_email_is_exist_false_properly(string email)
    {
        var user = new User()
        {
            Username = "ehsan",
            PhoneNumber = "09177393126",
            Password = "password",
            IsDeleted = true,
            CreationAt = DateTime.UtcNow,
            Email = "ehsan@gmail.com",
        };
        Save(user);

        var actual = await _sut.IsGamerPhoneNumberExists(email);

        actual.Should().NotBeNull();
        actual.IsExists.Should().BeFalse();
    }
    [Fact]
    public async Task user_gamer_user_name_is_exist_true_properly()
    {
        var user1 = new User()
        {
            Username = "ehsan",
            PhoneNumber = "09177393126",
            Password = "password",
            IsDeleted = false,
            CreationAt = DateTime.UtcNow,
            Email = "ehsan@gmail.com",
        };
        Save(user1);

        var actual = await _sut.DoesGamerUserNameExists(user1.Username);

        actual.Should().NotBeNull();
        actual.IsExists.Should().BeTrue();
    }
    [Theory]
    [InlineData("test")]
    public async Task user_userName_is_exist_false_properly(string userName)
    {
        var user = new User()
        {
            Username = "ehsan",
            PhoneNumber = "09177393126",
            Password = "password",
            IsDeleted = true,
            CreationAt = DateTime.UtcNow,
            Email = "ehsan@gmail.com",
        };
        Save(user);

        var actual = await _sut.DoesGamerUserNameExists(userName);

        actual.Should().NotBeNull();
        actual.IsExists.Should().BeFalse();
    }
}