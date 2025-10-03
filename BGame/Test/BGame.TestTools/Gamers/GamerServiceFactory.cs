using BGame.Persistence.Gamers;
using BGame.Persistence.Games;
using BGame.Persistence.UnitOfWorks;
using BGame.Services.Gamers;
using BGame.Services.Gamers.Contracts;
using BGame.Services.Games.Contracts;

namespace BGame.TestTools.Gamers;

public static class GamerServiceFactory
{
    public static GamerService Generate(
        EfDataContext context,
        GamerRepository? repository = null,
        GameRepository? gameRepository = null)
    {
        repository ??= new EfGamerRepository(context);
        gameRepository ??= new EfGameRepository(context);
        var unitOfWork = new EfUnitOfWork(context);
        return new GamerAppService(
            unitOfWork,
            repository,
            gameRepository);
    }
}