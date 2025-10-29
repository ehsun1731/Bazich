using BGame.Entities.Users;
using BGame.Persistence.Users.Queries;
using BGame.Services.Users.Contracts.Queries;
using BGame.TestTools.Gamenets;
using BGame.TestTools.Gamers;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;
using BGame.TestTools.Users;
using FluentAssertions;

namespace BGame.Service.Integration.Test.Users.Queries;

public class DoesGamenetNationalCodeExistsQueryTests : BusinessIntegrationTest
{
    private readonly DoesGamenetNationalCodeExistsQuery _sut;

    public DoesGamenetNationalCodeExistsQueryTests()
    {
        _sut = new EfDoesGamenetNationalCodeExistsQuery(SetupContext);
    }
    
    [Theory]
    [InlineData(false ,true)]
    [InlineData(true ,true)]
    [InlineData(true ,false)]
    public async Task
        Execute_return_false_if_NationalCode_not_exists_as_a_gamenet_or_if_exists_it_is_deleted(
            bool isUserDeleted,bool isGamenetDeleted)
    {
        //Arrange
        var nationalCode = "2280123456";
        var deletedGamenetUser = new UserBuilder()
            .WithNationalCode(nationalCode)
            .WithIsDeleted(isUserDeleted)
            .Build();
        Save(deletedGamenetUser);
        var deletedGamenet = new GamenetBuilder()
            .WithUserId(deletedGamenetUser.Id)
            .WithIsDeleted(isGamenetDeleted)
            .Build();
        Save(deletedGamenet);
        var gamerUser = new UserBuilder()
            .WithNationalCode(nationalCode)
            .WithIsDeleted(false)
            .Build();
        Save(gamerUser);
        var gamer = new GamerBuilder()
            .WithUserId(gamerUser.Id)
            .WithIsDeleted(false)
            .Build();
        Save(gamer);
        
        //Act
        var result= await _sut.Execute(nationalCode);

        //Assert
        result.IsExists.Should().BeFalse();
    }

    [Fact]
    public async Task Execute_return_false_if_NationalCode_not_exists()
    {
        //Arrange
        var newNationalCode = "5470123456";
        var existingNationalCode = "2280123456";
        var user = new UserBuilder()
            .WithNationalCode(existingNationalCode)
            .Build();
        Save(user);
        var gamenet = new GamenetBuilder()
            .WithUserId(user.Id)
            .Build();
        Save(gamenet);
        
        //Act
        var result= await _sut.Execute(newNationalCode);

        //Assert
        result.IsExists.Should().BeFalse();
    }

    [Fact]
    public async Task Execute_return_true_if_NationalCode_exists()
    {
        //Arrange
        var nationalCode = "2280123456";
        var user = new UserBuilder()
            .WithNationalCode(nationalCode)
            .Build();
        Save(user);
        var gamenet = new GamenetBuilder()
            .WithUserId(user.Id)
            .Build();
        Save(gamenet);
        
        //Act
        var result= await _sut.Execute(nationalCode);

        //Assert
        result.IsExists.Should().BeTrue();
    }
    
    // will need to create test for condition on RecoveryOpportunity to get false //batman
}