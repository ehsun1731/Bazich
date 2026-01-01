using BGame.Services.Gamenets.GamenetWorkSchedules.GamenetDaySchedules.Contracts;
using BGame.TestTools.Gamenets.GamenetWorkSchedules.GamenetDaySchedules;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;

namespace BGame.Service.Integration.Test.Gamenets.GamenetWorkSchedules.GamenetDaySchedules;

public class GamenetDayScheduleServiceTests : BusinessIntegrationTest
{
    private readonly GamenetDayScheduleService _sut;

    public GamenetDayScheduleServiceTests()
    {
        _sut = GamenetDayScheduleServiceFactory.Generate(SetupContext);
    }
}