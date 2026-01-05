namespace BGame.Services.Security.UserSessions.Contracts.DTOs.Request;

public class AddUserSessionDto
{
    public string Jit { get; set; } = default!;
    public DateTime ExpiresAt { get; set; }
}