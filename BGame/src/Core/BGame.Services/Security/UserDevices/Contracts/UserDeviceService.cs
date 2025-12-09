using BGame.Contracts;
using BGame.Entities.Security.UserDevices;

namespace BGame.Services.Security.UserDevices.Contracts;

public interface UserDeviceService : IService
{
    Task<UserDevice> RegisterOrUpdateAsync(string deviceId, string deviceName, string osVersion, string appVersion, string userId);
    Task<UserDevice?> GetByIdAsync(long id);
    Task<List<UserDevice>> GetForUserAsync(string userId);
}