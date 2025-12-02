using System.ComponentModel.DataAnnotations;

namespace BGame.Application.Gamers.CompleteProfile.Contracts.Command;

public class CompleteGamerProfileHandlerCommand
{
    [Required] public int CityId { get; set; }
    [Required] public int PlatformId { get; set; }
    [MinLength(1)] public List<int> GameIds { get; set; } = [];
}