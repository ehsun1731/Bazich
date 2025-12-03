using System.ComponentModel.DataAnnotations;
using BGame.Entities.Gamenets;
using BGame.Entities.Infrastructure.Entities.Coordinates;

namespace BGame.Services.Gamenets.Contracts.DTOs.Request;

public class CompleteGamenetProfileDto
{
    [Required, MaxLength(255)] 
    public string Address { get; set; } = default!;
    [Required] 
    public  int CityId { get; set; }

    [Required]
    public CompleteGamenetProfileCoordinateDto Coordinate { get; set; } = default!;
    [Required ,MinLength(1)]
    public List<CompleteGamenetProfilePlatformsCountDto> PlatformsCount { get; set; } = [];
 
}