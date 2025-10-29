using BGame.Persistence.Users.Queries;
using BGame.Services.Users.Contracts.Queries;
using BGame.TestTools.Gamenets;
using BGame.TestTools.Gamers;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;
using BGame.TestTools.Users;
using FluentAssertions;

namespace BGame.Service.Integration.Test.Users.Queries;

public class DoesGamenetUsernameExistsQueryTests : BusinessIntegrationTest
{
      private readonly DoesGamenetUsernameExistsQuery _sut;

    public DoesGamenetUsernameExistsQueryTests()
    {
        _sut = new EfDoesGamenetUsernameExistsQuery(SetupContext);
    }

    [Theory]
    [InlineData(false, true)]
    [InlineData(true, true)]
    [InlineData(true, false)]
    public async Task
        Execute_return_false_if_Username_not_exists_as_a_gamenet_or_if_exists_it_is_deleted(
            bool isUserDeleted, bool isGamenetDeleted)
    {
        //Arrange
        var username = "batman";
        var deletedGamenetUser = new UserBuilder()
            .WithUsername(username)
            .WithIsDeleted(isUserDeleted)
            .Build();
        Save(deletedGamenetUser);
        var deletedGamenet = new GamenetBuilder()
            .WithUserId(deletedGamenetUser.Id)
            .WithIsDeleted(isGamenetDeleted)
            .Build();
        Save(deletedGamenet);
        var gamerUser = new UserBuilder()
            .WithUsername(username)
            .WithIsDeleted(false)
            .Build();
        Save(gamerUser);
        var gamer = new GamerBuilder()
            .WithUserId(gamerUser.Id)
            .WithIsDeleted(false)
            .Build();
        Save(gamer);

        //Act
        var result = await _sut.Execute(username);

        //Assert
        result.IsExists.Should().BeFalse();
    }

    [Fact]
    public async Task Execute_return_false_if_Username_not_exists()
    {
        //Arrange
        var newUsername = "batman";
        var existingUsername = "superman";
        var user = new UserBuilder()
            .WithUsername(existingUsername)
            .Build();
        Save(user);
        var gamenet = new GamenetBuilder()
            .WithUserId(user.Id)
            .Build();
        Save(gamenet);

        //Act
        var result = await _sut.Execute(newUsername);

        //Assert
        result.IsExists.Should().BeFalse();
    }

    [Fact]
    public async Task Execute_return_true_if_Username_exists()
    {
        //Arrange
        var username = "batman";
        var user = new UserBuilder()
            .WithUsername(username)
            .Build();
        Save(user);
        var gamenet = new GamenetBuilder()
            .WithUserId(user.Id)
            .Build();
        Save(gamenet);

        //Act
        var result = await _sut.Execute(username);

        //Assert
        result.IsExists.Should().BeTrue();
    }

    // will need to create test for condition on RecoveryOpportunity to get false //batman
}