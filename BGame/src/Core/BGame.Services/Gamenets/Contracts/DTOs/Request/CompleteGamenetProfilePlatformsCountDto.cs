using System.ComponentModel.DataAnnotations;

namespace BGame.Services.Gamenets.Contracts.DTOs.Request;

public class CompleteGamenetProfilePlatformsCountDto
{
    [Required] public int PlatformId { get; set; }
    [Required] public int Count { get; set; }
}