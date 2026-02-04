namespace BGame.Application.Security.Validate.Contracts.Commands;

public class RefreshTokenResultCommand
{
    public required string Id { get; set; }
    public string Username { get; set; } = default!;
    public required string PhoneNumber { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Email { get; set; }
    public List<string> Roles { get; set; } = [];
    public string AccessToken { get; set; } = default!;
    public string RefreshToken { get; set; } = default!;
 }