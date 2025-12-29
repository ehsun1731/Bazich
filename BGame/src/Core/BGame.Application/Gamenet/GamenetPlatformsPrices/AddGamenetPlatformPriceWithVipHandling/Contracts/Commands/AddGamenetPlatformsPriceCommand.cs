using System.ComponentModel.DataAnnotations;

namespace BGame.Application.Gamenet.GamenetPlatformsPrices.AddGamenetPlatformPriceWithVipHandling.Contracts.Commands;

public class AddGamenetPlatformsPriceCommand
{
    [Required] public int PlatformId { get; set; }
    [MaxLength(200), Required] public string Title { get; set; } = default!;

    [Range(0.01, double.MaxValue), Required] public decimal PricePerHour { get; set; }

    [Required] public bool IsVip { get; set; }
    [Range(0, int.MaxValue), Required] public int Count { get; set; }
}