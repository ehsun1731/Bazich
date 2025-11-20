using BGame.Infrastructure.DateTimes.Services;
using BGame.Persistence.UnitOfWorks;
using BGame.Persistence.Users;
using BGame.Persistence.Users.Roles;
using BGame.Services.Common.Interfaces.DateTimes;
using BGame.Services.Common.Interfaces.identity;
using BGame.Services.Users;
using BGame.Services.Users.Contracts;

namespace BGame.TestTools.Users;

public static class UserServiceFactory
{
    public static UserService Generate(
        EfDataContext context,
        DateTimeService? dateTimeService = null,
        UserRepository? repository = null)
    {
        repository ??= new EfUserRepository(context);
        dateTimeService ??= new DateTimeAppService();
        var unitOfWork = new EfUnitOfWork(context);
        var roleRepository = new EfRoleRepository(context);
        return new UserAppService(
            unitOfWork,
            dateTimeService,
            repository,
            roleRepository);
    }
}