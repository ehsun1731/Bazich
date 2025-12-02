using System.ComponentModel.DataAnnotations;

namespace BGame.Services.Users.Contracts.DTOs.Request;

public class AddGamenetUserDto
{
    [Required, MaxLength(255)] public string Username { get; set; } = default!;
    [Required, MaxLength(128)] public string Password { get; set; } = default!;

    [Required, MaxLength(20)] public string PhoneNumber { get; set; } = default!;

    [Required, MaxLength(10)] public string NationalCode { get; set; } = default!;

    [Required, MaxLength(255)] public string Email { get; set; } = default!;

    [Required, MaxLength(100)] public string FirstName { get; set; } = default!;

    [Required, MaxLength(100)] public string LastName { get; set; } = default!;
}