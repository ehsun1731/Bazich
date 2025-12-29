using System.ComponentModel.DataAnnotations;

namespace BGame.Services.Gamenets.GamenetPlatformCounts.Contracts.DTOs.Requests;

public class UpdateGamenetPlatformsSlotCountsDto
{
   [Required] public List<NewPlatformSlotCountsDto> newPlatformSlotCounts { get; set; } = [];
}