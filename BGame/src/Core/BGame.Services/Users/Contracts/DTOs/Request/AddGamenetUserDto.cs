using System.ComponentModel.DataAnnotations;

namespace BGame.Services.Users.Contracts.DTOs.Request;

public class AddGamenetUserDto
{
    [MaxLength(255)] public required string Username { get; set; }
    [MaxLength(128)] public required string Password { get; set; }
    [MaxLength(20)] public required string PhoneNumber { get; set; }
    [MaxLength(10)] public required string NationalCode { get; set; }
    [MaxLength(255)] public required string Email { get; set; }
    [MaxLength(100)] public required string FirstName { get; set; }
    [MaxLength(100)] public required string LastName { get; set; }
}