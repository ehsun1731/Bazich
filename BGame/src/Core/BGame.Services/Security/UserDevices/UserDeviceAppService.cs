using BGame.Entities.Security.UserDevices;
using BGame.Services.Common.Interfaces.DateTimes;
using BGame.Services.Common.Tools.UpdateExtentions;
using BGame.Services.Security.UserDevices.Contracts;
using BGame.Services.Security.UserDevices.Contracts.DTOs.Request;
using BGame.Services.Security.UserDevices.Exceptions;
using BGame.Services.UnitOfWorks;
using BGame.Services.Users.Contracts;
using BGame.Services.Users.Exceptions;

namespace BGame.Services.Security.UserDevices;

public class UserDeviceAppService(
    UnitOfWork unitOfWork,
    DateTimeService dateTimeService,
    UserDeviceRepository repository,
    UserRepository userRepository)
    : UserDeviceService
{
    public async Task<long> RegisterOrUpdate(string userId,
        RegisterUserDeviceDto dto)
    {
        await StopIfUserNotFound(userId);
        await StopIfUserBlocked(userId);
        var userDevice =
            await repository.FindByDeviceIdAndUserId(dto.DeviceId, userId);

        if (userDevice is null)
        {
            var newUserDevice = CreateUserDevice(userId, dto);
            repository.Add(newUserDevice);
            await unitOfWork.Save();
            return newUserDevice.Id;
        }

        await StopIfUserDeviceBlocked(userDevice.IsBlocked);
        
        UpdateExtensions.SetIfChanged(userDevice.DeviceName,
            dto.DeviceName, v => userDevice.DeviceName = v);
        UpdateExtensions.SetIfChanged(userDevice.OsVersion,
            dto.OsVersion, v => userDevice.OsVersion = v);
        UpdateExtensions.SetIfChanged(userDevice.AppVersion,
            dto.AppVersion, v => userDevice.AppVersion = v);
        userDevice.LastLoginAt = dateTimeService.Now();

        await unitOfWork.Save();
        return userDevice.Id;
    }

    private UserDevice CreateUserDevice(string userId, RegisterUserDeviceDto dto)
    {
        var userDevice = new UserDevice()
        {
            UserId = userId,
            DeviceId = dto.DeviceId,
            DeviceName = dto.DeviceName,
            OsVersion = dto.OsVersion,
            AppVersion = dto.AppVersion,
            FirstLoginAt = dateTimeService.Now(),
            LastLoginAt = dateTimeService.Now(),
        };

        return userDevice;
    }

    private async Task StopIfUserDeviceBlocked(bool isBlocked)
        => _ = isBlocked
            ? throw new DeviceIdBlockedException()
            : true;
    
    private async Task StopIfUserBlocked(string userId)
        => _ = await userRepository.IdBlocked(userId)
            ? throw new UserBlockedException()
            : true;
    
    private async Task StopIfUserNotFound(string userId)
        => _ = !await userRepository.IdExists(userId)
            ? throw new UserNotFoundException()
            : true;
}