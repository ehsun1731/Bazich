using System.ComponentModel.DataAnnotations;

namespace BGame.Services.Common.DTOs;

public class CoordinateDto
{
    [Required,Range(-90, 90)]public double Lat { get; set; }
    [Required,Range(-90, 90)] public double Long { get; set; }
}