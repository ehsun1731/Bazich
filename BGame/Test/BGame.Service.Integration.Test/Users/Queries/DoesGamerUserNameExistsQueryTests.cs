using BGame.Entities.Users;
using BGame.Persistence.Users.Queries;
using BGame.Services.Users.Contracts.Queries;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;
using FluentAssertions;

namespace BGame.Service.Integration.Test.Users.Queries;

public class DoesGamerUserNameExistsQueryTests : BusinessIntegrationTest
{
    private readonly DoesGamerUserNameExistsQuery _sut;

    public DoesGamerUserNameExistsQueryTests()
    {
        _sut = new EfDoesGamerUserNameExistsQuery(SetupContext);
    }

    [Fact]
    public async Task user_gamer_user_name_is_exist_true_properly()
    {
        var user1 = new User()
        {
            Username = "ehsan",
            PhoneNumber = "09177393126",
            Password = "password",
            IsDeleted = false,
            CreatedAt = DateTime.UtcNow,
            Email = "ehsan@gmail.com",
        };
        Save(user1);

        var actual = await _sut.Execute(user1.Username);

        actual.Should().NotBeNull();
        actual.IsExists.Should().BeTrue();
    }
    [Theory]
    [InlineData("test")]
    public async Task user_userName_is_exist_false_properly(string userName)
    {
        var user = new User()
        {
            Username = "ehsan",
            PhoneNumber = "09177393126",
            Password = "password",
            IsDeleted = true,
            CreatedAt = DateTime.UtcNow,
            Email = "ehsan@gmail.com",
        };
        Save(user);

        var actual = await _sut.Execute(userName);

        actual.Should().NotBeNull();
        actual.IsExists.Should().BeFalse();
    }
    
}