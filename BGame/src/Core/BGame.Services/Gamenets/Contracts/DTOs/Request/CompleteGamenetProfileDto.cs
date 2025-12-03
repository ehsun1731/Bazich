using System.ComponentModel.DataAnnotations;
using BGame.Entities.Gamenets;
using BGame.Entities.Infrastructure.Entities.Coordinates;

namespace BGame.Services.Gamenets.Contracts.DTOs.Request;

public class CompleteGamenetProfileDto
{
    [Required, MaxLength(255)] public required string Address { get; set; }
    [Required] public required int CityId { get; set; }
    [Required] public required CompleteGamenetProfileCoordinateDto Coordinate { get; set; }
    [Required ,MinLength(1)] public required List<CompleteGamenetProfilePlatformsCountDto> PlatformsCount { get; set; } = [];
 
}