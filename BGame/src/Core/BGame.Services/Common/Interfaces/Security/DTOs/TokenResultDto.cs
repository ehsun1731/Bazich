namespace BGame.Services.Common.Interfaces.Security.DTOs;

public class TokenResultDto
{
    public string AccessToken { get; set; } = default!;
    public string RefreshToken { get; set; } = default!;
    public DateTime AccessTokenExpiresAt { get; set; }
}