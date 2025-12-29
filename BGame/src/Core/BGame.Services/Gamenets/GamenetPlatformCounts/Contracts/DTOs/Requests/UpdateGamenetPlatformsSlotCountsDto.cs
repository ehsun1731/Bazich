using System.ComponentModel.DataAnnotations;

namespace BGame.Services.Gamenets.GamenetPlatformCounts.Contracts.DTOs.Requests;

public class UpdateGamenetPlatformsSlotCountsDto
{
   [Required] public List<newPlatformSlotCountsDto> newPlatformSlotCounts { get; set; } = [];
}