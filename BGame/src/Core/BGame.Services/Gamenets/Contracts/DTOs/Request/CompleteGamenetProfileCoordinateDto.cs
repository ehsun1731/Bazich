using BGame.Entities.Gamenets;

namespace BGame.Services.Gamenets.Contracts.DTOs.Request;

public class CompleteGamenetProfileCoordinateDto
{
    public required double Lat { get; set; }
    public required double Long { get; set; }
}