using BGame.Persistence.Users.Queries;
using BGame.Services.Users.Contracts.Queries;
using BGame.TestTools.Gamenets;
using BGame.TestTools.Gamers;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;
using BGame.TestTools.Users;
using FluentAssertions;

namespace BGame.Service.Integration.Test.Users.Queries;

public class DoesGamerEmailExistsQueryTest : BusinessIntegrationTest
{
    private readonly DoesGamerEmailExistsQuery _sut;

    public DoesGamerEmailExistsQueryTest()
    {
        _sut = new EfDoesGamerEmailExistsQuery(SetupContext);
    }

    [Theory]
    [InlineData(false, true)]
    [InlineData(true, true)]
    [InlineData(true, false)]
    public async Task Execute_return_false_if_Email_not_exists_as_a_gamer_or_if_exists_it_is_deleted(
        bool isUserDeleted, bool isGamerDeleted)
    {
        var email = "batman@gmail.com";
        var deletedGamerUser = new UserBuilder()
            .WithEmail(email)
            .WithIsDeleted(isUserDeleted)
            .Build();
        Save(deletedGamerUser);
        var deletedGamer = new GamerBuilder()
            .WithUserId(deletedGamerUser.Id)
            .WithIsDeleted(isGamerDeleted)
            .Build();
        Save(deletedGamer);
        var gamenetUser = new UserBuilder()
            .WithEmail(email)
            .WithIsDeleted(false)
            .Build();
        Save(gamenetUser);
        var gamenet = new GamenetBuilder()
            .WithUserId(gamenetUser.Id)
            .WithIsDeleted(false)
            .Build();
        Save(gamenet);

        var result = await _sut.Execute(email);

        result.IsExists.Should().BeFalse();
    }

    [Fact]
    public async Task Execute_return_false_if_Email_not_exists()
    {
        var newEmail = "batman@gmaill.com";
        var existingEmail = "superman@gmail.com";
        var user = new UserBuilder()
            .WithEmail(existingEmail)
            .Build();
        Save(user);
        var gamer = new GamerBuilder()
            .WithUserId(user.Id)
            .Build();
        Save(gamer);

        var result = await _sut.Execute(newEmail);

        result.IsExists.Should().BeFalse();
    }

    [Fact]
    public async Task Execute_return_true_if_Email_exists()
    {
        //Arrange
        var email = "batman@gmail.com";
        var user = new UserBuilder()
            .WithEmail(email)
            .Build();
        Save(user);
        var gamer = new GamerBuilder()
            .WithUserId(user.Id)
            .Build();
        Save(gamer);

        var result = await _sut.Execute(email);

        result.IsExists.Should().BeTrue();
    }
}