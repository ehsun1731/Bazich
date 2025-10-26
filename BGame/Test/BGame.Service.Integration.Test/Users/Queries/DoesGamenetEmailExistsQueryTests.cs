using BGame.Persistence.Users.Queries;
using BGame.Services.Users.Contracts.Queries;
using BGame.TestTools.Gamenets;
using BGame.TestTools.Gamers;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;
using BGame.TestTools.Users;
using FluentAssertions;

namespace BGame.Service.Integration.Test.Users.Queries;

public class DoesGamenetEmailExistsQueryTests : BusinessIntegrationTest
{
       private readonly DoesGamenetEmailExistsQuery _sut;

    public DoesGamenetEmailExistsQueryTests()
    {
        _sut = new EfDoesGamenetEmailExistsQuery(SetupContext);
    }
    
    [Theory]
    [InlineData(false ,true)]
    [InlineData(true ,true)]
    [InlineData(true ,false)]
    public async Task
        Execute_return_false_if_Email_not_exists_as_a_gamenet_or_if_exists_it_is_deleted(
            bool isUserDeleted,bool isGamenetDeleted)
    {
        //Arrange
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
        
        //Act
        var result= await _sut.Execute(email);

        //Assert
        result.Exists.Should().BeFalse();
    }

    [Fact]
    public async Task Execute_return_false_if_Email_not_exists()
    {
        //Arrange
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
        
        //Act
        var result= await _sut.Execute(newEmail);

        //Assert
        result.Exists.Should().BeFalse();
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
        var gamenet = new GamenetBuilder()
            .WithUserId(user.Id)
            .Build();
        Save(gamenet);
        
        //Act
        var result= await _sut.Execute(email);

        //Assert
        result.Exists.Should().BeTrue();
    }
    
    // will need to create test for condition on RecoveryOpportunity to get false //batman
}