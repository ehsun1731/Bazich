using System.ComponentModel.DataAnnotations;
using BGame.Entities.Infrastructure.Enums;

namespace BGame.Application.Gamers.AddGamer.Contracts.Commands;

public class AddGamerHandlerCommand
{
    [MaxLength(255)] public required string Username { get; set; }
    [MaxLength(128),MinLength(8)] public required string Password { get; set; }
    [MaxLength(20)] public required string PhoneNumber { get; set; }
   [MaxLength(150)] public required string NickName { get; set; }
   [MaxLength(255)] public string? Email { get; set; }
   [MaxLength(100)] public string? FirstName { get; set; }
   [MaxLength(100)] public string? LastName { get; set; }
    public int CityId { get; set; }
    public int PlatformId { get; set; }
    public Gender Gender{ get; set; }
    public DateOnly BirthDate{ get; set; }
    public List<int> GameIds { get; set; } = [];
}