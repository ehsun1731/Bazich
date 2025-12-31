using System.ComponentModel.DataAnnotations;

namespace BGame.Services.Common.DTOs;

public class CoordinateDto
{
    [Required,Range(-90, 90)]public double Lat { get; set; }
    [Required,Range(-180, 180)] public double Long { get; set; }
}