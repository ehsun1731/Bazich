using BGame.Services.Gamenets.GamenetWorkSchedules;
using BGame.Services.Gamenets.GamenetWorkSchedules.Contracts;
using BGame.TestTools.Gamenets.GamenetWorkSchedules;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;

namespace BGame.Service.Integration.Test.Gamenets.GamenetWorkSchedules;

public class GamenetWorkScheduleServiceTests : BusinessIntegrationTest
{
    private readonly GamenetWorkScheduleService _sut;

    public GamenetWorkScheduleServiceTests()
    {
        _sut = GamenetWorkScheduleServiceFactory.Generate(SetupContext);
    }
}