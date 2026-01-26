using BGame.Infrastructure.DateTimes.Services;
using BGame.Infrastructure.Identity;
using BGame.Persistence.Security.refreshTokens;
using BGame.Persistence.Security.UserDevices;
using BGame.Persistence.UnitOfWorks;
using BGame.Persistence.Users;
using BGame.Services.Common.Interfaces.DateTimes;
using BGame.Services.Common.Interfaces.identity;
using BGame.Services.Security.RefreshTokens;
using BGame.Services.Security.RefreshTokens.Contracts;

namespace BGame.TestTools.Security.RefreshTokens;

public static class RefreshTokenServiceFactory
{
    public static RefreshTokenService Generate(
        EfDataContext context,
        DateTimeService? dateTimeService = null,
        IIdentityService? identityService = null)
    {
        dateTimeService ??= new DateTimeAppService();
        identityService ??= new IdentityService();
        var unitOfWork = new EfUnitOfWork(context);
        var repository = new EfRefreshTokenRepository(context);
        var userDeviceRepository = new EfUserDeviceRepository(context);
        var userRepository = new EfUserRepository(context);
        return new RefreshTokenAppService(
            unitOfWork,
            dateTimeService,
            identityService,
            repository,
            userDeviceRepository,
            userRepository);
    }
}