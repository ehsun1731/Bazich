using BGame.Persistence.Gamenets;
using BGame.Persistence.Gamenets.GamenetWorkSchedules;
using BGame.Persistence.UnitOfWorks;
using BGame.Services.Gamenets.GamenetWorkSchedules;
using BGame.Services.Gamenets.GamenetWorkSchedules.Contracts;

namespace BGame.TestTools.Gamenets.GamenetWorkSchedules;

public static class GamenetWorkScheduleServiceFactory
{
    public static GamenetWorkScheduleService Generate(EfDataContext context)
    {
        var unitOfWork = new EfUnitOfWork(context);
        var repository = new EfGamenetWorkScheduleRepository(context);
        var gamenetRepository = new EfGamenetRepository(context);
        return new GamenetWorkScheduleAppService(
            unitOfWork,
            repository,
            gamenetRepository);
    }
}