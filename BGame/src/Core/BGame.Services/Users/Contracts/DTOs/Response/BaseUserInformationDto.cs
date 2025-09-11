namespace BGame.Services.Users.Contracts.DTOs.Response;

public class BaseUserInformationDto
{
    public required string Id { get; set; }
    public string Username { get; set; }
    public required string PhoneNumber { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Email { get; set; }
    public List<string> Roles { get; set; } = [];
}