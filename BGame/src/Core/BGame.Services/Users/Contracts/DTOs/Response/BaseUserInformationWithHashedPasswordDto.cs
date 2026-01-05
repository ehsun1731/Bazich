namespace BGame.Services.Users.Contracts.DTOs.Response;

public class BaseUserInformationWithHashedPasswordDto
{
    public required string Id { get; set; }
    public string Username { get; set; } = default!;
    public required string PhoneNumber { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Email { get; set; }
    public string HashedPassword { get; set; } = default!;
    public List<string> Roles { get; set; } = [];
}