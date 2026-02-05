using System.ComponentModel.DataAnnotations;

namespace BGame.Application.Gamenet.AddGamenet.Contracts.Commands;

public class AddGamenetRequestHandlerCommand
{
    [Required] public AddGamenetUserCommand User { get; set; } = default!;
    [Required] public AddGamenetCommand Gamenet { get; set; } = default!;

    [Required]
   public RegisterGamenetDeviceCommand UserDevice { get; set; } = default!;
}