using BGame.Entities.Security.UserDevices;

namespace BGame.Entities.Security.RefreshTokens;

public class RefreshToken
{
    public long Id { get; set; }
    public string UserId { get; set; } = default!;
    public long DeviceId { get; set; }
    public UserDevice Device { get; set; } = default!;
    public string TokenHashed { get; set; } = default!;
    public DateTime ExpiresAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedByIp { get; set; } = default!;
    public DateTime? RevokedAt { get; set; }
    public string? RevokedByIp { get; set; }
    public string? RevokedReason { get; set; }
}