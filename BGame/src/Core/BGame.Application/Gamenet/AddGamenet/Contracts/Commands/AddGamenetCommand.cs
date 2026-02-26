using System.ComponentModel.DataAnnotations;

namespace BGame.Application.Gamenet.AddGamenet.Contracts.Commands;

public class AddGamenetCommand
{
    [Required, MaxLength(150)] public required string Name { get; set; }
    [Required, MaxLength(100)] public required string License { get; set; }

    [MaxLength(50)] public string? LandLinePhone { get; set; } 
    
}