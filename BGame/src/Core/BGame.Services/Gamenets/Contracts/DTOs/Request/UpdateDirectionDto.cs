using System.ComponentModel.DataAnnotations;
using BGame.Services.Common.DTOs;

namespace BGame.Services.Gamenets.Contracts.DTOs.Request;

public class UpdateDirectionDto
{
    [Required, MaxLength(255)] public string Address { get; set; } = default!;
    [Required] public int CityId { get; set; }
    [Required] public CoordinateDto Coordinate { get; set; } = default!;
}