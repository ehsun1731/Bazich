using System.ComponentModel.DataAnnotations;

namespace BGame.Application.Gamenet.AddGamenet.Contracts.Commands;

public class RegisterGamenetDeviceCommand
{
    [Required] public string DeviceId { get; set; } = default!;
    [Required] public string DeviceName { get; set; } = default!;
    [Required] public string OsVersion { get; set; } = default!;
    [Required] public string AppVersion { get; set; } = default!;

}