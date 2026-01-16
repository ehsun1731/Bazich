using System.ComponentModel.DataAnnotations;
using BGame.Entities.Infrastructure.Enums;

namespace BGame.Application.Gamers.AddGamer.Contracts.Commands;

public class AddGamerHandlerCommand
{
    [Required]public required AddUserCommand User { get; set; } 
    [Required]public required AddGamerCommand Gamer { get; set; } 
    [Required] public string DeviceId { get; set; } = default!;
    [Required] public string DeviceName { get; set; } = default!;
    [Required] public string OsVersion { get; set; } = default!;
    [Required] public string AppVersion { get; set; } = default!;
}