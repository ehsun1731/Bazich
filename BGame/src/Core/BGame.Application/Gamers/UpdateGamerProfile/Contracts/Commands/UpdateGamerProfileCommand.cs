using System.ComponentModel.DataAnnotations;

namespace BGame.Application.Gamers.UpdateGamerProfile.Contracts.Commands;

public class UpdateGamerProfileCommand
{
    [Required, MaxLength(255)] public required string UserName { get; set; }
    [Required, MaxLength(100)] public required string FirstName { get; set; }
    [Required, MaxLength(100)] public required string LastName { get; set; }
    [Required, MaxLength(255)] public required string Email { get; set; }
    [Required, MaxLength(150)] public required string NicKName { get; set; }
    [MaxLength(36)] public string? Avatar { get; set; }
    [Required] public int CityId { get; set; }
    [Required] public int PlatformId { get; set; }
}