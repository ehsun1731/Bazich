using BGame.Entities.Security.RefreshTokens;
using BGame.Entities.Security.UserDevices;

namespace BGame.Entities.Security.UserSessions;

public class UserSession
{
    public long Id { get; set; }
    public string UserId { get; set; } = default!;
    public long DeviceId { get; set; }
    public UserDevice Device { get; set; } = default!;
    public string AccessTokenJti { get; set; } = default!;
    public DateTime CreatedAt { get; set; }
    public DateTime ExpiresAt { get; set; }
    public bool IsRevoked { get; set; }
    public DateTime? RevokedAt { get; set; }
    public string? RevokedReason { get; set; }
}