using BGame.Entities.Users;
using BGame.Persistence.Users.Queries;
using BGame.Services.Users.Contracts.Queries;
using BGame.TestTools.Gamenets;
using BGame.TestTools.Gamers;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;
using BGame.TestTools.Users;
using FluentAssertions;

namespace BGame.Service.Integration.Test.Users.Queries;

public class DoesGamerUserNameExistsQueryTests : BusinessIntegrationTest
{
    private readonly DoesGamerUserNameExistsQuery _sut;

    public DoesGamerUserNameExistsQueryTests()
    {
        _sut = new EfDoesGamerUserNameExistsQuery(SetupContext);
    }

    [Theory]
    [InlineData(false, true)]
    [InlineData(true, true)]
    [InlineData(true, false)]
    public async Task Execute_return_false_if_Username_not_exists_as_a_gamer_or_if_exists_it_is_deleted(
        bool isUserDeleted, bool isGamerDeleted)
    {
        var username = "superman";
        var deletedUserName = "batman";
        var deletedGamerUser = new UserBuilder()
            .WithUsername(deletedUserName)
            .WithIsDeleted(isUserDeleted)
            .Build();
        Save(deletedGamerUser);
        var deletedGamer = new GamerBuilder()
            .WithUserId(deletedGamerUser.Id)
            .WithIsDeleted(isGamerDeleted)
            .Build();
        Save(deletedGamer);
        var gamenetUser = new UserBuilder()
            .WithUsername(username)
            .WithIsDeleted(false)
            .Build();
        Save(gamenetUser);
        var gamenet = new GamenetBuilder()
            .WithUserId(gamenetUser.Id)
            .WithIsDeleted(false)
            .Build();
        Save(gamenet);

        var result = await _sut.Execute(username);

        result.IsExists.Should().BeFalse();
    }

    [Fact]
    public async Task Execute_return_false_if_Username_not_exists()
    {
        var newUsername = "batman";
        var existingUsername = "superman";
        var user = new UserBuilder()
            .WithUsername(existingUsername)
            .Build();
        Save(user);
        var gamer = new GamerBuilder()
            .WithUserId(user.Id)
            .Build();
        Save(gamer);

        var result = await _sut.Execute(newUsername);

        result.IsExists.Should().BeFalse();
    }

    [Fact]
    public async Task Execute_return_true_if_Username_exists()
    {
        var username = "batman";
        var user = new UserBuilder()
            .WithUsername(username)
            .Build();
        Save(user);
        var gamer = new GamerBuilder()
            .WithUserId(user.Id)
            .Build();
        Save(gamer);

        var result = await _sut.Execute(username);

        result.IsExists.Should().BeTrue();
    }
}