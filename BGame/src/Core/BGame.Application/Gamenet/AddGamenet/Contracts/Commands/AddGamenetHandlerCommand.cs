using System.ComponentModel.DataAnnotations;

namespace BGame.Application.Gamenet.AddGamenet.Contracts.Commands;

public class AddGamenetHandlerCommand
{
    [Required] public AddGamenetUserCommand User { get; set; } = default!;
    [Required] public AddGamenetCommand Gamenet { get; set; } = default!;
}