using System.ComponentModel.DataAnnotations;

namespace BGame.Services.Users.Contracts.DTOs.Request;

public class UpdateGamerUserDto
{
    [Required, MaxLength(255)] public required string Username { get; set; }
    [Required, MaxLength(100)] public required string FirstName { get; set; }
    [Required, MaxLength(100)] public required string LastName { get; set; }
    [Required, MaxLength(255)] public required string Email { get; set; }
    [MaxLength(36)] public string? Avatar { get; set; }
}