using BGame.Infrastructure.DateTimes.Services;
using BGame.Persistence.Security.UserDevices;
using BGame.Persistence.Security.UserSessions;
using BGame.Persistence.UnitOfWorks;
using BGame.Services.Common.Interfaces.DateTimes;
using BGame.Services.Security.UserSessions;
using BGame.Services.Security.UserSessions.Contracts;

namespace BGame.TestTools.Security.UserSessions;

public static class UserSessionServiceFactory
{
    public static UserSessionService Generate(
        EfDataContext context,
        DateTimeService? dateTimeService = null)
    {
        dateTimeService ??= new DateTimeAppService();
        var repository = new EfUserSessionRepository(context);
        var userDeviceRepository = new EfUserDeviceRepository(context);
        var unitOfWork = new EfUnitOfWork(context);
        return new UserSessionAppService(
            unitOfWork,
            dateTimeService,
            repository,
            userDeviceRepository);
    }
}