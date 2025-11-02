using BGame.Persistence.Games;
using BGame.Persistence.UnitOfWorks;
using BGame.Services.Games;
using BGame.Services.Games.Contracts;
using BGame.Services.Games.Platforms;

namespace BGame.TestTools.Games;

public static class GameServiceFactory
{
    public static GameService Generate(
        EfDataContext context,
        GameRepository? repository = null)
    {
        repository ??= new EfGameRepository(context);
        var unitOfWork = new EfUnitOfWork(context);
        return new GameAppService(unitOfWork, repository);
    }
}