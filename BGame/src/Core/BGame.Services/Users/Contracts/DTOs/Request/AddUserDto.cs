namespace BGame.Services.Users.Contracts.DTOs.Request;

public class AddUserDto
{
    public required string Username { get; set; }
    public required string Password { get; set; }
    public required string PhoneNumber { get; set; }
    public string? NationalCode { get; set; } 
    public string? Email { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
}