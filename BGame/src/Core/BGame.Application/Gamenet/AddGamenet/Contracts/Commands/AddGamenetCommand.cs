using System.ComponentModel.DataAnnotations;

namespace BGame.Application.Gamenet.AddGamenet.Contracts.Commands;

public class AddGamenetCommand
{
    [Required,MaxLength(150)] public required string Name { get; set; }
    [Required,MaxLength(100)] public required string Licence { get; set; }

    [Required,MaxLength(50)] public required string LandLinePhone { get; set; }
}