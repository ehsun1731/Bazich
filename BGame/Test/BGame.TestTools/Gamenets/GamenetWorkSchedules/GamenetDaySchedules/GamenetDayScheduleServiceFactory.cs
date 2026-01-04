using BGame.Persistence.Gamenets;
using BGame.Persistence.Gamenets.GamenetWorkSchedules;
using BGame.Persistence.Gamenets.GamenetWorkSchedules.GamenetDaySchedules;
using BGame.Persistence.UnitOfWorks;
using BGame.Services.Gamenets.GamenetWorkSchedules.GamenetDaySchedules;
using BGame.Services.Gamenets.GamenetWorkSchedules.GamenetDaySchedules.Contracts;

namespace BGame.TestTools.Gamenets.GamenetWorkSchedules.GamenetDaySchedules;

public static class GamenetDayScheduleServiceFactory
{
    public static GamenetDayScheduleService Generate(EfDataContext context)
    {
        var unitOfWork = new EfUnitOfWork(context);
        var repository = new EfGamenetDayScheduleRepository(context);
        var gamenetWorkScheduleRepository = new EfGamenetWorkScheduleRepository(context);
        var gamenetRepository = new EfGamenetRepository(context);
        return new GamenetDayScheduleAppService(
            unitOfWork,
            repository,
            gamenetWorkScheduleRepository,
            gamenetRepository);
    }
}