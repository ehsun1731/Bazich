using System.ComponentModel.DataAnnotations;

namespace BGame.Application.Gamers.UpdateGamerProfile.Contracts.Commands;

public class UpdateGamerProfileCommand
{
    [Required] public required string UserName { get; set; }
    [Required] public required string FirstName { get; set; }
    [Required] public required string LastName { get; set; }
    [Required] public required string Email { get; set; }
    [Required, MaxLength(150)] public required string NicKName { get; set; }
    public string? Avatar { get; set; }
    [Required] public int CityId { get; set; }
    [Required] public int PlatformId { get; set; }
}