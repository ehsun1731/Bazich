namespace BGame.Services.Gamenets.GamenetPlatformsPrices.Contracts.DTOs.Request;

public class AddGamenetPlatformsPriceDto
{
    public int PlatformId { get; set; }
    public string Title { get; set; }
    public decimal PricePerHour { get; set; }
    public bool  IsVip { get; set; }
    public int Count { get; set; }
}