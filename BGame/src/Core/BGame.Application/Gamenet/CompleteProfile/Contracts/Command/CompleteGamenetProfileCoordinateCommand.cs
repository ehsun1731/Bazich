using System.ComponentModel.DataAnnotations;

namespace BGame.Application.Gamenet.CompleteProfile.Contracts.Command;

public class CompleteGamenetProfileCoordinateCommand
{
    [Required] public double Lat { get; set; }
    [Required] public double Long { get; set; }
}