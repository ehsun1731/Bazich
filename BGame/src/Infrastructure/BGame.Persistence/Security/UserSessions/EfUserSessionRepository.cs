using BGame.Entities.Security.UserSessions;
using BGame.Persistence.DataContext;
using BGame.Services.Security.UserSessions;
using BGame.Services.Security.UserSessions.Contracts;
using Microsoft.EntityFrameworkCore;

namespace BGame.Persistence.Security.UserSessions;

public class EfUserSessionRepository (
    EfDataContext context)
    : UserSessionsRepository
{
    private readonly DbSet<UserSession> _userSessions =
        context.Set<UserSession>();

    public void Add(UserSession session)
        => _userSessions.Add(session);

    public async Task<UserSession?> FindByJti(string jti)
        => await _userSessions.FirstOrDefaultAsync(
            x => x.AccessTokenJti == jti);

    public async Task<UserSession?> FindById(long id)
        => await _userSessions.FirstOrDefaultAsync(_ => _.Id == id);

    public async Task<List<UserSession>> FindAllActiveSessionsWithDeviceId(
        long deviceId)
        => await _userSessions.Where(x =>
                x.DeviceId == deviceId &&
                !x.IsRevoked)
            .ToListAsync();

    public async Task<List<UserSession>> FindExpiredOrRevoked(DateTime now)
        => await _userSessions
            .Where(x =>
                x.ExpiresAt <= now ||
                (x.IsRevoked && x.RevokedAt <= now.AddDays(-7)))
            .ToListAsync();
    
    public void RemoveRange(List<UserSession> sessions)
        => _userSessions.RemoveRange(sessions);
}