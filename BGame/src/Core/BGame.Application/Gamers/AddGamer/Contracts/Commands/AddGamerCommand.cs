using System.ComponentModel.DataAnnotations;
using BGame.Entities.Infrastructure.Enums;

namespace BGame.Application.Gamers.AddGamer.Contracts.Commands;

public class AddGamerCommand
{
    [Required, MaxLength(150)] public required string NickName { get; set; }
    [Required] public Gender Gender { get; set; }
    [Required] public DateOnly BirthDate { get; set; }
}