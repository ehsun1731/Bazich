using BGame.Persistence.Games;
using BGame.Persistence.Games.Categories;
using BGame.Persistence.Games.Platforms;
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
        var platformRepository = new EfPlatformRepository(context);
        var categoryRepository = new EfCategoryRepository(context);
        return new GameAppService(
            unitOfWork,
            repository,
            platformRepository,
            categoryRepository);
    }
}