namespace BGame.Services.Security.RefreshTokens.Contracts.DTOs.Request;

public class RevokeRefreshTokenDto
{
    public string? Reason { get; set; }
    public string RevokedByIp { get; set; } = default!;
}