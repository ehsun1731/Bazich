using BGame.Infrastructure.DateTimes.Services;
using BGame.Persistence.Security.UserDevices;
using BGame.Persistence.UnitOfWorks;
using BGame.Persistence.Users;
using BGame.Services.Common.Interfaces.DateTimes;
using BGame.Services.Security.UserDevices;
using BGame.Services.Security.UserDevices.Contracts;

namespace BGame.TestTools.Security.UserDevices;

public static class UserDeviceServiceFactory
{
    public static UserDeviceService Generate(
        EfDataContext context,
        DateTimeService? dateTimeService = null,
        UserDeviceRepository? repository = null)
    {
        repository ??= new EfUserDeviceRepository(context);
        dateTimeService ??= new DateTimeAppService();
        var userRepository = new EfUserRepository(context);
        var unitOfWork = new EfUnitOfWork(context);
        return new UserDeviceAppService(
            unitOfWork,
            dateTimeService,
            repository,
            userRepository);
    }
}