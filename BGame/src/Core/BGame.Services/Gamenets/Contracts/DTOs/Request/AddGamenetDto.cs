using System.ComponentModel.DataAnnotations;

namespace BGame.Services.Gamenets.Contracts.DTOs.Request;

public class AddGamenetDto
{
     public required string UserId { get; set; }
     [MaxLength(150)] public required string Name { get; set; } 
     [MaxLength(100)] public required string Licence { get; set; } 
     [MaxLength(50)] public required string LandLinePhone { get; set; }
}