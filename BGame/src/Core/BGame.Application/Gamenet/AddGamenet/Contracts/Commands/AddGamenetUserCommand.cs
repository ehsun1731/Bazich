using System.ComponentModel.DataAnnotations;

namespace BGame.Application.Gamenet.AddGamenet.Contracts.Commands;

public class AddGamenetUserCommand
{
    [Required,MaxLength(255)] public required string Username { get; set; }
    [Required, MaxLength(128), MinLength(8)]
    public required string Password { get; set; }
    [Required,MaxLength(20)] public required string PhoneNumber { get; set; }
    [Required,MaxLength(10)] public required string NationalCode { get; set; }
    [Required,MaxLength(255)] public required string Email { get; set; }
    [Required,MaxLength(100)] public required string FirstName { get; set; }
    [Required,MaxLength(100)] public required string LastName { get; set; }
}