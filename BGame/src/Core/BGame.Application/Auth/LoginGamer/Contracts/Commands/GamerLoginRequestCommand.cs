namespace BGame.Application.Auth.LoginGamer.Contracts.Commands;

public class GamerLoginRequestCommand
{
    public string Username { get; set; } = default!;
    public string Password { get; set; } = default!;
    public string DeviceId { get; set; } = default!;
    public string DeviceName { get; set; } = default!;
    public string OsVersion { get; set; } = default!;
    public string AppVersion { get; set; } = default!;
}