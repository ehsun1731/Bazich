namespace BGame.Services.Security.UserDevices.Contracts.DTOs.Request;

public class RegisterUserDeviceDto
{
    public string DeviceId { get; set; } = default!;
    public string DeviceName { get; set; } = default!;
    public string OsVersion { get; set; } = default!;
    public string AppVersion { get; set; } = default!;
}