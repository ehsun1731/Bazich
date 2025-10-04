using BGame.Entities.Games;
using BGame.Entities.Games.Platforms;
using BGame.Entities.Infrastructure.Enums;

namespace BGame.Application.Gamers.AddGamer.Contracts.DTOs;

public class AddGamerHandlerCommand
{
    public required string Username { get; set; }
    public required string Password { get; set; }
    public required string PhoneNumber { get; set; }
    public required string NickName { get; set; }
    public string? Email { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public int CityId { get; set; }
    public GamePlatform GamePlatform { get; set; }
    public Gender Gender{ get; set; }
    public DateOnly BirthDate{ get; set; }
    public List<int> GameIds { get; set; } = [];
}