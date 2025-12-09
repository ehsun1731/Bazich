using BGame.Contracts;
using BGame.Entities.Security.UserSessions;

namespace BGame.Services.Security.UserSessions.Contracts;

public interface UserSessionService : IService
{
    Task<UserSession> CreateSessionAsync(string userId, long deviceId, string accessTokenJti, DateTime expiresAt);
    Task RevokeSessionAsync(long sessionId, string reason);
    Task RevokeAllSessionsForDeviceAsync(long deviceId, string reason);
}