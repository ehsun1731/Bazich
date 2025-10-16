using BGame.Entities.Users;

namespace BGame.Entities.ExtendedServices;

public class ExtendedServiceToken
{
    public int Id { get; set; }
    public required string ServiceName { get; set; } 
    public required string AccessToken { get; set; }
    public string? RefreshToken { get; set; }
    public string? TokenType { get; set; }
    public string? Scope { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public DateTime? ExpiresAt { get; set; }
}