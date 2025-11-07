using BGame.Entities.Games;
using BGame.Entities.Infrastructure.Enums;

namespace BGame.Services.Gamers.Contracts.DTOs.Request;

public class AddGamerDto
{
    public required string NickName { get; set; }
    public required string UserId { get; set; }
    public int PlatformId { get; set; }
    public int CityId { get; set; }
    public string? Avatar { get; set; }
    public Gender Gender { get; set; }
    public DateOnly BirthDate { get; set; }
    public List<int> GameIds { get; set; } = [];
}