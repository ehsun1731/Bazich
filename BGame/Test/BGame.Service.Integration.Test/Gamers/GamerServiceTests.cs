using BGame.Services.Gamers.Contracts;
using BGame.TestTools.Gamers;
using LoanManagement.TestTools.Infrastructure.DataBaseConfig.Integration;

namespace BGame.Service.Integration.Test.Gamers;

public class GamerServiceTests : BusinessIntegrationTest
{
    private readonly GamerService _sut;

    public GamerServiceTests()
    {
        _sut = GamerServiceFactory.Generate(SetupContext);
    }
}