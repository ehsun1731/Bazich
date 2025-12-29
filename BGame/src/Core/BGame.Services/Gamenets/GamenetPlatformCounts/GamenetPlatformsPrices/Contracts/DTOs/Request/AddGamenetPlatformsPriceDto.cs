using System.ComponentModel.DataAnnotations;

namespace
    BGame.Services.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices.
    Contracts.DTOs.Request;

public class AddGamenetPlatformsPriceDto
{
    [Required] public int PlatformId { get; set; }
    [MaxLength(200), Required] public string Title { get; set; } = default!;

    [Range(0.01, double.MaxValue), Required] public decimal PricePerHour { get; set; }

    [Required] public bool IsVip { get; set; }
    [Range(0, int.MaxValue), Required] public int Count { get; set; }
}