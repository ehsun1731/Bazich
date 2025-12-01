using BGame.Entities.Games;
using BGame.Entities.Infrastructure.Enums;

namespace BGame.Services.Gamers.Contracts.DTOs.Request;

public class AddGamerDto
{
    public required string UserId { get; set; }
    public required string NickName { get; set; }
    public Gender Gender { get; set; }
    public DateOnly BirthDate { get; set; }
}