namespace BGame.Services.Gamenets.GamenetPlatformCounts.Contracts.DTOs.Responses;

public class GetIdAndRemainingCountDto
{
    public long PlatformCountId { get; set; }
    public int RemainingCount { get; set; }
}