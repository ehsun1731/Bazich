namespace BGame.Application.Auth.LoginGamenet.Contracts.Commands;

public class GamenetLoginRequestCommand
{
    public string Username { get; set; } = default!;
    public string Password { get; set; } = default!;
    public string DeviceId { get; set; } = default!;
    public string DeviceName { get; set; } = default!;
    public string OsVersion { get; set; } = default!;
    public string AppVersion { get; set; } = default!;
}