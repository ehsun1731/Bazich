using BGame.Contracts;
using BGame.Entities.Security.UserDevices;

namespace BGame.Services.Security.UserDevices.Contracts;

public interface UserDeviceRepository : IRepository
{
    Task<UserDevice?> FindByDeviceIdAndUserId(string deviceId, string userId);
    Task<UserDevice?> FindById(long id);
    void Add(UserDevice device);
    Task<List<UserDevice>> FindAllUserDevices(string userId);
    Task<bool> ActiveIdExists(long id);
    Task<bool> IdBlocked(long id);
    Task<bool> UserBlockedById(long id);
    Task<long> GetIdByDeviceId(string deviceId);
}