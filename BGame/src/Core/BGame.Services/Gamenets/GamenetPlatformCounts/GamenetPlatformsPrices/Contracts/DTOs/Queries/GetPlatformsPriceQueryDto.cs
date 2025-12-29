namespace BGame.Services.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices.Contracts.DTOs.Queries;

public class GetPlatformsPriceQueryDto
{
    public long Id { get; set; }
    public string Title { get; set; } = default!;
    public string Media { get; set; } = default!;
    public decimal PricePerHour { get; set; }
    public bool IsVip { get; set; }
}