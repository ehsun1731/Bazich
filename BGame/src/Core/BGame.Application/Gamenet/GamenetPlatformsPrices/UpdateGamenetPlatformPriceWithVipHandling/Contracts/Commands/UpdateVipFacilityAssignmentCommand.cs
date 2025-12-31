using System.ComponentModel.DataAnnotations;

namespace BGame.Application.Gamenet.GamenetPlatformsPrices.UpdateGamenetPlatformPriceWithVipHandling.Contracts.Commands;

public class UpdateVipFacilityAssignmentCommand
{
   [Required] public bool IsVip { get; set; }
}