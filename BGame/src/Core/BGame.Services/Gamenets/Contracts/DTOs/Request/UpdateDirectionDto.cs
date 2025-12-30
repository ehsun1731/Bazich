using System.ComponentModel.DataAnnotations;
using BGame.Services.Common.DTOs;

namespace BGame.Services.Gamenets.Contracts.DTOs.Request;

public class UpdateDirectionDto
{
   [MaxLength(255)] public string? Address { get; set; }
    public int? CityId { get; set; }
   [Required] public  CoordinateDto Coordinate { get; set; } = default!;
}