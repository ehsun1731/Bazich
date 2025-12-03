using System.ComponentModel.DataAnnotations;

namespace BGame.Application.Gamenet.CompleteProfile.Contracts.Command;

public class CompleteGamenetProfilePlatformsCountCommand
{
    [Required] public int PlatformId { get; set; }
    [Required] public int Count { get; set; }
}