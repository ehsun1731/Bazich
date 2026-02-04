namespace BGame.Application.Security.Validate.Contracts.Commands;

public class RefreshTokenRequestCommand
{
    public string PlainToken { get; set; } = default!;
    public string DeviceId { get; set; } = default!;
    public string DeviceName { get; set; } = default!;
    public string OsVersion { get; set; } = default!;
    public string AppVersion { get; set; } = default!;
    public string? Reason { get; set; }
    public string? RevokedByIp { get; set; }
}
