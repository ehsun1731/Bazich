using System.ComponentModel.DataAnnotations;
using BGame.Services.Gamenets.Contracts.DTOs.Request;

namespace BGame.Application.Gamenet.CompleteProfile.Contracts.Command;

public class CompleteGamenetProfileHandlerCommand
{
    [Required, MaxLength(255)] public required string Address { get; set; }
    [Required] public required int CityId { get; set; }
    [Required] public required CompleteGamenetProfileCoordinateDto Coordinate { get; set; }
    [Required ,MinLength(1)] public required List<CompleteGamenetProfilePlatformsCountDto> PlatformsCount { get; set; } = [];
}