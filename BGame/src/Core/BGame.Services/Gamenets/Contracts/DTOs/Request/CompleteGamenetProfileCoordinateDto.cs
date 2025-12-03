using System.ComponentModel.DataAnnotations;
using BGame.Entities.Gamenets;

namespace BGame.Services.Gamenets.Contracts.DTOs.Request;

public class CompleteGamenetProfileCoordinateDto
{
    [Required] public double Lat { get; set; }
    [Required] public double Long { get; set; }
}