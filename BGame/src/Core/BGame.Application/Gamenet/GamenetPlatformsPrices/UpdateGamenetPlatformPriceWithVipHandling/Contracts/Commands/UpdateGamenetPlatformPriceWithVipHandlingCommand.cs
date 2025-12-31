using System.ComponentModel.DataAnnotations;

namespace
    BGame.Application.Gamenet.GamenetPlatformsPrices.
    UpdateGamenetPlatformPriceWithVipHandling.Contracts.Commands;

public class UpdateGamenetPlatformPriceWithVipHandlingCommand
{
    [Required] public bool IsVip { get; set; }
    [MaxLength(200), Required] public string Title { get; set; } = default!;

    [Range(0.01, double.MaxValue), Required]
    public decimal PricePerHour { get; set; }

    [Range(0, int.MaxValue), Required] public int Count { get; set; }
}