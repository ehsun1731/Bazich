using BGame.Entities.Security.RefreshTokens;
using BGame.Entities.Security.UserSessions;

namespace BGame.Entities.Security.UserDevices;

public class UserDevice
{
    public long Id { get; set; }
    public string UserId { get; set; } = default!;
    public string DeviceId { get; set; } = default!;
    public string DeviceName { get; set; } = default!;
    public string OsVersion { get; set; } = default!;
    public string AppVersion { get; set; } = default!;
    public DateTime FirstLoginAt { get; set; } = DateTime.UtcNow;
    public DateTime LastLoginAt { get; set; } = DateTime.UtcNow;
    public bool IsBlocked { get; set; }
    public ICollection<RefreshToken> RefreshTokens { get; set; } = [];
    public ICollection<UserSession> Sessions { get; set; } = [];
}