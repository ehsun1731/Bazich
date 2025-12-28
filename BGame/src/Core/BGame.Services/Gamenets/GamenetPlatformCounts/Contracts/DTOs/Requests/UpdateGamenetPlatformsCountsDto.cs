using System.ComponentModel.DataAnnotations;

namespace BGame.Services.Gamenets.GamenetPlatformCounts.Contracts.DTOs.Requests;

public class UpdateGamenetPlatformsCountsDto
{
   [Required] public List<UpdateGamenetPlatformsCounts> Items { get; set; } = [];
}

public class UpdateGamenetPlatformsCounts
{
   public int PlatformId { get; set; }
   public int Count { get; set; }
}