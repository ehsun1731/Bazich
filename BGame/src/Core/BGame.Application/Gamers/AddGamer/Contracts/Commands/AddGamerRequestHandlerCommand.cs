using System.ComponentModel.DataAnnotations;
using BGame.Entities.Infrastructure.Enums;

namespace BGame.Application.Gamers.AddGamer.Contracts.Commands;

public class AddGamerRequestHandlerCommand
{
    [Required]public required AddUserCommand User { get; set; } 
    [Required]public required AddGamerCommand Gamer { get; set; } 
    [Required]
    public RegisterUserDeviceCommand UserDevice { get; set; } = default!;
    
}