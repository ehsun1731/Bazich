namespace BGame.Services.Users.Contracts.DTOs.Request;

public class UpdateUserDto
{
    public string UserName { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string? Email { get; set; }
}