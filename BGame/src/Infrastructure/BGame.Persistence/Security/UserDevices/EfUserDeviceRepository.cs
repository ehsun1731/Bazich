using System.Runtime.InteropServices.JavaScript;
using BGame.Entities.Security.UserDevices;
using BGame.Entities.Users;
using BGame.Persistence.DataContext;
using BGame.Services.Security.UserDevices;
using BGame.Services.Security.UserDevices.Contracts;
using Microsoft.EntityFrameworkCore;

namespace BGame.Persistence.Security.UserDevices;

public class EfUserDeviceRepository (
    EfDataContext context) 
    : UserDeviceRepository
{
    private readonly DbSet<UserDevice> _userDevice = context.Set<UserDevice>();

    public async Task<UserDevice?> FindByDeviceIdAndUserId(string deviceId,
        string userId)
        => await _userDevice.FirstOrDefaultAsync(x =>
            x.DeviceId == deviceId && x.UserId == userId);

    public async Task<UserDevice?> FindById(long id)
    =>await _userDevice.FirstOrDefaultAsync(x => x.Id == id);

    public void Add(UserDevice device)
        => _userDevice.Add(device);

    public async Task<List<UserDevice>> FindAllUserDevices(string userId)
        => await _userDevice.Where(x => x.UserId == userId).ToListAsync();

    public async Task<bool> ActiveIdExists(long id)
        => await _userDevice.AnyAsync(x => x.Id == id && !x.IsBlocked);

    public async Task<bool> IdBlocked(long id)
    => await _userDevice.AnyAsync(x => x.Id == id && x.IsBlocked);

    public async Task<long> GetIdByDeviceId(string deviceId)
    => await _userDevice.Where(_=>_.DeviceId == deviceId).Select(_=>_.Id).FirstOrDefaultAsync();
    public async Task<bool> UserBlockedById(long id)
    {
       var userDevice = await _userDevice.FirstOrDefaultAsync(_=>_.Id == id);
       return await context.Set<User>().AnyAsync(_=>_.Id == userDevice!.UserId && _.IsBlocked);
    }

    
}