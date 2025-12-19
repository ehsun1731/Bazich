using BGame.Contracts;
using BGame.Entities.Security.UserSessions;

namespace BGame.Services.Security.UserSessions.Contracts;

public interface UserSessionsRepository : IRepository
{
    void Add(UserSession session);
    Task<UserSession?> FindByJti(string jti);
    Task<UserSession?> FindById(long id);
    Task<List<UserSession>> FindAllActiveSessionsWithDeviceId(long deviceId);
    Task<List<UserSession>> FindExpiredOrRevoked(DateTime now);
    void RemoveRange(List<UserSession> sessions);
}