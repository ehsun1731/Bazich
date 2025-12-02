using System.ComponentModel.DataAnnotations;

namespace BGame.Services.Gamenets.Contracts.DTOs.Request;

public class AddGamenetDto
{
    public required string UserId { get; set; }
    [Required, MaxLength(150)] public string Name { get; set; } = default!;
    [Required, MaxLength(100)] public string Licence { get; set; } = default!;

    [Required, MaxLength(50)] public string LandLinePhone { get; set; } = default!;
}