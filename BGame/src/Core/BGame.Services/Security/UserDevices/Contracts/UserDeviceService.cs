using BGame.Contracts;
using BGame.Entities.Security.UserDevices;
using BGame.Services.Security.UserDevices.Contracts.DTOs.Request;

namespace BGame.Services.Security.UserDevices.Contracts;

public interface UserDeviceService : IService
{
    Task<long> RegisterOrUpdate(string userId, RegisterUserDeviceDto dto);
}