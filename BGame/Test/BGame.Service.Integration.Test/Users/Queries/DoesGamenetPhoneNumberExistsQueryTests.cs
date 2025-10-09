using BGame.Entities.Users;
using BGame.Persistence.Users.Queries;
using BGame.Services.Users.Contracts.Queries;
using LoanManagement.TestTools.Infrastructure.DataBaseConfig.Integration;

namespace BGame.Service.Integration.Test.Users.Queries;

public class DoesGamenetPhoneNumberExistsQueryTests : BusinessIntegrationTest
{
    private readonly DoesGamenetPhoneNumberExistsQuery _sut;

    public DoesGamenetPhoneNumberExistsQueryTests()
    {
        _sut = new EfDoesGamenetPhoneNumberExistsQuery(SetupContext);
    }
    
    [Fact]
    public async Task
        Execute_return_true_if_phoneNumber_exists_as_a_gamenet_properly()
    {
        //Arrange
        var isDeleted = false;
        var firstPhoneNumber = "09175306648";
        var secondPhoneNumber = "0917000000";
        var user = CreateUser(isDeleted, firstPhoneNumber);
        Save(user);
        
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
            CreationAt = DateTime.UtcNow
        };
    }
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