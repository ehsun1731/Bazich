using BGame.Entities.Security.UserSessions;
using BGame.Services.Common.Interfaces.DateTimes;

namespace BGame.Service.Integration.Test.Security.UserSessions;

public class UserSessionBuilder
{
    private readonly UserSession _userSession;

    public UserSessionBuilder(long userDeviceId)
    {
        _userSession = new UserSession()
        {
            DeviceId = userDeviceId,
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddMinutes(15),
            IsRevoked = false,
            AccessTokenJti = Guid.NewGuid().ToString()
        };
    }

    public UserSessionBuilder WithAccessTokenJti(string jti)
    {
        _userSession.AccessTokenJti = jti;
        return this;
    }

    public UserSessionBuilder WithCreatedAt(DateTime createdAt)
    {
        _userSession.CreatedAt = createdAt;
        return this;
    }

    public UserSessionBuilder WithExpiresAt(DateTime expiresAt)
    {
        _userSession.ExpiresAt = expiresAt;
        return this;
    }

    public UserSessionBuilder WithIsRevoked(bool isRevoked)
    {
        _userSession.IsRevoked = isRevoked;
        return this;
    }

    public UserSessionBuilder WithRevokedAt(DateTime? revokedAt = null)
    {
        _userSession.RevokedAt = revokedAt ??= DateTime.UtcNow;
        return this;
    }

    public UserSessionBuilder WithRevokedReason(string? reason = null)
    {
        _userSession.RevokedReason = reason ??= "delom khast...";
        return this;
    }

    public UserSession Build()
    {
        return _userSession;
    }
}