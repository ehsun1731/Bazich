using BGame.Persistence.Users.Queries;
using BGame.Services.Users.Contracts.Queries;
using BGame.TestTools.Gamenets;
using BGame.TestTools.Gamers;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;
using BGame.TestTools.Users;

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
    public async Task
        Execute_return_false_if_Email_not_exists_as_a_gamenet_or_if_exists_it_is_deleted(
            bool isUserDeleted, bool isGamenetDeleted)
    {
        var email = "batman@gmail.com";
        var deletedGamenetUser = new UserBuilder()
            .WithEmail(email)
            .WithIsDeleted(isUserDeleted)
            .Build();
        Save(deletedGamenetUser);
        var deletedGamenet = new GamenetBuilder()
            .WithUserId(deletedGamenetUser.Id)
            .WithIsDeleted(isGamenetDeleted)
            .Build();
        Save(deletedGamenet);
        var gamerUser = new UserBuilder()
            .WithEmail(email)
            .WithIsDeleted(false)
            .Build();
        Save(gamerUser);
        var gamer = new GamerBuilder()
            .WithUserId(gamerUser.Id)
            .WithIsDeleted(false)
            .Build();
        Save(gamer);

        var result = await _sut.Execute(email);

        result.Exists.Should().BeFalse();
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
        var gamenet = new GamenetBuilder()
            .WithUserId(user.Id)
            .Build();
        Save(gamenet);

        var result = await _sut.Execute(newEmail);

        result.Exists.Should().BeFalse();
    }

    [Fact]
    public async Task Execute_return_true_if_Email_exists()
    {
        var email = "batman@gmail.com";
        var user = new UserBuilder()
            .WithEmail(email)
            .Build();
        Save(user);
        var gamenet = new GamenetBuilder()
            .WithUserId(user.Id)
            .Build();
        Save(gamenet);

        var result = await _sut.Execute(email);

        result.Exists.Should().BeTrue();
    }
}