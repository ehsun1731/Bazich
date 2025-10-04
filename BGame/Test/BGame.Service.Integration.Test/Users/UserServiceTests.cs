using BGame.Services.Users.Contracts;
using BGame.TestTools.Users;
using LoanManagement.TestTools.Infrastructure.DataBaseConfig.Integration;

namespace BGame.Service.Integration.Test.Users;

public class UserServiceTests : BusinessIntegrationTest
{
    private readonly UserService _sut;

    public UserServiceTests()
    {
        _sut=UserServiceFactory.Generate(SetupContext);
    }
}