namespace BGame.Services.Security.RefreshTokens.Contracts.DTOs.Request;

public class AddRefreshTokenDto
{
    public string Token { get; set; } = default!;
    public DateTime ExpiresAt { get; set; }
    public string CreatedByIp { get; set; } = default!;
}