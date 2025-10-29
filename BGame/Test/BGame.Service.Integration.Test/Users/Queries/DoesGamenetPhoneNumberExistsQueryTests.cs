using BGame.Entities.Users;
using BGame.Persistence.Users.Queries;
using BGame.Services.Users.Contracts.Queries;
using BGame.TestTools.Gamenets;
using BGame.TestTools.Gamers;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;
using BGame.TestTools.Users;
using FluentAssertions;


namespace BGame.Service.Integration.Test.Users.Queries;

public class DoesGamenetPhoneNumberExistsQueryTests : BusinessIntegrationTest
{
    private readonly DoesGamenetPhoneNumberExistsQuery _sut;

    public DoesGamenetPhoneNumberExistsQueryTests()
    {
        _sut = new EfDoesGamenetPhoneNumberExistsQuery(SetupContext);
    }
    
    [Theory]
    [InlineData(false ,true)]
    [InlineData(true ,true)]
    [InlineData(true ,false)]
    public async Task
        Execute_return_false_if_PhoneNumber_not_exists_as_a_gamenet_or_if_exists_it_is_deleted(
            bool isUserDeleted,bool isGamenetDeleted)
    {
        //Arrange
        var phoneNumber = "09301231234";
        var deletedGamenetUser = new UserBuilder()
            .WithPhoneNumber(phoneNumber)
            .WithIsDeleted(isUserDeleted)
            .Build();
        Save(deletedGamenetUser);
        var deletedGamenet = new GamenetBuilder()
            .WithUserId(deletedGamenetUser.Id)
            .WithIsDeleted(isGamenetDeleted)
            .Build();
        Save(deletedGamenet);
        var gamerUser = new UserBuilder()
            .WithPhoneNumber(phoneNumber)
            .WithIsDeleted(false)
            .Build();
        Save(gamerUser);
        var gamer = new GamerBuilder()
            .WithUserId(gamerUser.Id)
            .WithIsDeleted(false)
            .Build();
        Save(gamer);
        
        //Act
        var result= await _sut.Execute(phoneNumber);

        //Assert
        result.IsExists.Should().BeFalse();
    }

    [Fact]
    public async Task Execute_return_false_if_PhoneNumber_not_exists()
    {
        //Arrange
        var newPhoneNumber = "09301231234";
        var existingPhoneNumber = "09171231234";
        var user = new UserBuilder()
            .WithPhoneNumber(existingPhoneNumber)
            .Build();
        Save(user);
        var gamenet = new GamenetBuilder()
            .WithUserId(user.Id)
            .Build();
        Save(gamenet);
        
        //Act
        var result= await _sut.Execute(newPhoneNumber);

        //Assert
        result.IsExists.Should().BeFalse();
    }

    [Fact]
    public async Task Execute_return_true_if_PhoneNumber_exists()
    {
        //Arrange
        var phoneNumber = "09301231234";
        var user = new UserBuilder()
            .WithPhoneNumber(phoneNumber)
            .Build();
        Save(user);
        var gamenet = new GamenetBuilder()
            .WithUserId(user.Id)
            .Build();
        Save(gamenet);

        //Act
        var result = await _sut.Execute(phoneNumber);

        //Assert
        result.IsExists.Should().BeTrue();
    }

    private User CreateUser(bool isDeleted, string phoneNumber)
    {
        return new User()
        {
            Id = Guid.NewGuid().ToString(),
            PhoneNumber = phoneNumber,
            IsDeleted = isDeleted,
            Username = "ehsanPP",
            Password = "dummy-password",
            CreatedAt = DateTime.UtcNow
        };
    }
    
    // will need to create test for condition on RecoveryOpportunity to get false //batman
    //
    // private Gamenet CreateGamenet(string userId)
    // {
    //     return new Gamenet()
    //     {
    //         UserId = userId,
    //         
    //     }
    // }
}