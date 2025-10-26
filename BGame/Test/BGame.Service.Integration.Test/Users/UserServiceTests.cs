using BGame.Services.Users.Contracts;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;
using BGame.TestTools.Users;

namespace BGame.Service.Integration.Test.Users;

public class UserServiceTests : BusinessIntegrationTest
{
    private readonly UserService _sut;

    public UserServiceTests()
    {
        _sut=UserServiceFactory.Generate(SetupContext);
    }
}