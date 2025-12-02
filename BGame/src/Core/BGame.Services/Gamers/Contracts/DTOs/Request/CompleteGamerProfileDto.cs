using System.ComponentModel.DataAnnotations;

namespace BGame.Services.Gamers.Contracts.DTOs.Request;

public class CompleteGamerProfileDto
{
    [Required] public int CityId { get; set; }
    [MinLength(1)] public List<int> PlatformIds { get; set; } = [];
    [MinLength(1)] public List<int> GameIds { get; set; } = [];
}