namespace BGame.Services.Security.RefreshTokens.Contracts.DTOs.Response;

public class GetValidateRefreshTokenDataDto
{
    public long RefreshTokenId { get; set; }
    public DateTime ExpiresAt { get; set; }
    public DateTime? RevokeAt { get; set; }
    public long DeviceId { get; set; }
    public string UserId { get; set; } = default!;
    
}