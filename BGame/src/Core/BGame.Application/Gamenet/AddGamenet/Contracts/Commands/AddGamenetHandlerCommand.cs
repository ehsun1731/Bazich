using System.ComponentModel.DataAnnotations;

namespace BGame.Application.Gamenet.AddGamenet.Contracts.Commands;

public class AddGamenetHandlerCommand
{
    [Required] public required AddGamenetUserCommand User { get; set; }
    [Required] public required AddGamenetCommand Gamenet { get; set; }
}