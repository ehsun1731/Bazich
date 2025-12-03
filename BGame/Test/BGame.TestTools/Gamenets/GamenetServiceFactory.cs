using BGame.Persistence.Gamenets;
using BGame.Persistence.Gamers;
using BGame.Persistence.Games;
using BGame.Persistence.Games.Platforms;
using BGame.Persistence.Locations.Cities;
using BGame.Persistence.UnitOfWorks;
using BGame.Persistence.Users;
using BGame.Services.Gamenets;
using BGame.Services.Gamenets.Contracts;
using BGame.Services.Gamers;
using BGame.Services.Gamers.Contracts;
using BGame.Services.Games.Contracts;
using BGame.Services.Users.Contracts;

namespace BGame.TestTools.Gamenets;

public static class GamenetServiceFactory
{
    public static GamenetService Generate(
        EfDataContext context,
        GamenetRepository? repository = null
    )
    {
        var unitOfWork = new EfUnitOfWork(context);
        repository ??= new EfGamenetRepository(context);
        var userRepository = new EfUserRepository(context);
        var cityRepository = new EfCityRepository(context);
        var PlatformRepository = new EfPlatformRepository(context);
        return new GamenetAppService(
            unitOfWork,
            repository,
            userRepository,
            cityRepository,
            PlatformRepository
        );
    }
}