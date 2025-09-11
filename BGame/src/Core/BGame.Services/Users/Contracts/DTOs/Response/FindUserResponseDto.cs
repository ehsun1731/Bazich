namespace BGame.Services.Users.Contracts.DTOs.Response;

public class FindUserResponseDto
{
    public string? UserId { get; set; }
    public string? PhoneNumber { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public List<string> Roles { get; set; } = [];
    public string? Password { get; set; }
    public bool IsExist { get; set; }
}