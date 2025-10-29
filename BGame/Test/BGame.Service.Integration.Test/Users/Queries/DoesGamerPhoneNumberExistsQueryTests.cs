using BGame.Contracts;
using BGame.Entities.Users;
using BGame.Persistence.Users.Queries;
using BGame.Services.Users.Contracts.Queries;
using BGame.TestTools.Gamenets;
using BGame.TestTools.Gamers;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;
using BGame.TestTools.Users;
using FluentAssertions;

namespace BGame.Service.Integration.Test.Users.Queries;

public class DoesGamerPhoneNumberExistsQueryTests : BusinessIntegrationTest
{
    private readonly DoesGamerPhoneNumberExistsQuery _sut;

    public DoesGamerPhoneNumberExistsQueryTests()
    {
        _sut = new EfDoesGamerPhoneNumberExistsQuery(SetupContext);
    }

    [Theory]
    [InlineData(false, true)]
    [InlineData(true, true)]
    [InlineData(true, false)]
    public async Task
        Execute_return_false_if_PhoneNumber_not_exists_as_a_gamer_or_if_exists_it_is_deleted(
            bool isUserDeleted, bool isGamerDeleted)
    {
        var phoneNumber = "09301231234";
        var deletedGamerUser = new UserBuilder()
            .WithPhoneNumber(phoneNumber)
            .WithIsDeleted(isUserDeleted)
            .Build();
        Save(deletedGamerUser);
        var deletedGamer = new GamerBuilder()
            .WithUserId(deletedGamerUser.Id)
            .WithIsDeleted(isGamerDeleted)
            .Build();
        Save(deletedGamer);
        var gamenetUser = new UserBuilder()
            .WithPhoneNumber(phoneNumber)
            .WithIsDeleted(false)
            .Build();
        Save(gamenetUser);
        var gamenet = new GamenetBuilder()
            .WithUserId(gamenetUser.Id)
            .WithIsDeleted(false)
            .Build();
        Save(gamenet);

        var result = await _sut.Execute(phoneNumber);

        result.IsExists.Should().BeFalse();
    }

    [Fact]
    public async Task Execute_return_false_if_PhoneNumber_not_exists()
    {
        var newPhoneNumber = "09301231234";
        var existingPhoneNumber = "09171231234";
        var user = new UserBuilder()
            .WithPhoneNumber(existingPhoneNumber)
            .Build();
        Save(user);
        var gamer = new GamerBuilder()
            .WithUserId(user.Id)
            .Build();
        Save(gamer);

        var result = await _sut.Execute(newPhoneNumber);

        result.IsExists.Should().BeFalse();
    }

    [Fact]
    public async Task Execute_return_true_if_PhoneNumber_exists()
    {
        var phoneNumber = "09301231234";
        var user = new UserBuilder()
            .WithPhoneNumber(phoneNumber)
            .Build();
        Save(user);
        var gamer = new GamerBuilder()
            .WithUserId(user.Id)
            .Build();
        Save(gamer);

        var result = await _sut.Execute(phoneNumber);

        result.IsExists.Should().BeTrue();
    }
}