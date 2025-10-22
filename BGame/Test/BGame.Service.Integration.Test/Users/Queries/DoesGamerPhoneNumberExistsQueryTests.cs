using BGame.Contracts;
using BGame.Entities.Users;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;

namespace BGame.Service.Integration.Test.Users.Queries;

public class DoesGamerPhoneNumberExistsQueryTests : BusinessIntegrationTest
{
    private readonly DoesGamerPhoneNumberExistsQuery _sut;

    public DoesGamerPhoneNumberExistsQueryTests()
    {
        _sut = new EfDoesGamerPhoneNumberExistsQuery(SetupContext);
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
            CreatedAt = DateTime.UtcNow,
        };
        Save(user1);
        var user2 = new User()
        {
            Username = "ehsan2",
            PhoneNumber = "09177393127",
            Password = "password",
            IsDeleted = false,
            CreatedAt = DateTime.UtcNow,
        };
        Save(user2);

        var actual = await _sut.Execite(user1.PhoneNumber);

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
            CreatedAt = DateTime.UtcNow,
        };
        Save(user);

        var actual = await _sut.Execite(phoneNumber);
        
        actual.Should().NotBeNull();
        actual.IsExists.Should().BeFalse();
    }
}

internal interface DoesGamerPhoneNumberExistsQuery : IQuery
{
}

public class EfDoesGamerPhoneNumberExistsQuery
{
}