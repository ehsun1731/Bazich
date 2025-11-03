using BGame.Persistence.Gamers;
using BGame.Persistence.Games;
using BGame.Persistence.Games.Platforms;
using BGame.Persistence.Locations.Cities;
using BGame.Persistence.UnitOfWorks;
using BGame.Persistence.Users;
using BGame.Persistence.Users.Roles;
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
        var userRepository = new EfUserRepository(context);
        var platformRepository = new EfPlatformRepository(context);
        var cityRepository = new EfCityRepository(context);
        return new GamerAppService(
            unitOfWork,
            repository,
            gameRepository,
            userRepository,
            platformRepository,
            cityRepository);
    }
}