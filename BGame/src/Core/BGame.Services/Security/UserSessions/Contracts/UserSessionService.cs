using BGame.Contracts;
using BGame.Entities.Security.UserSessions;
using BGame.Services.Security.UserSessions.Contracts.DTOs.Request;

namespace BGame.Services.Security.UserSessions.Contracts;

public interface UserSessionService : IService
{
    Task Add(long userDeviceId, AddUserSessionDto dto);
    Task Revoke(long id, string? reason);
    Task RevokeAllWithDeviceId(long userDeviceId, string? reason);
}