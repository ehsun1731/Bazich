using System.ComponentModel.DataAnnotations;

namespace BGame.Application.Gamenet.CompleteProfile.Contracts.Command;

public class CompleteGamenetProfileCommand
{
    [Required, MaxLength(255)]
    public string Address { get; set; } = default!;
    [Required]
    public  int CityId { get; set; }

    [Required]
    public CompleteGamenetProfileCoordinateCommand Coordinate { get; set; } = default!;
    [Required ,MinLength(1)] 
    public  List<CompleteGamenetProfilePlatformsCountCommand> PlatformsCount { get; set; } = [];
}