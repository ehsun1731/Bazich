using System.ComponentModel.DataAnnotations;

namespace BGame.Services.Games.Contracts.DTOs.Request;

public class AddGameDto
{
    [MaxLength(100)] public required string Title { get; set; }
    [MaxLength(250)] public string? Description { get; set; }
    [MaxLength(36)] public required string Media { get; set; }
    [MinLength(1)] public List<int> PlatformIds { get; set; } = [];
    [MinLength(1)] public List<int> CategoryIds { get; set; } = [];
}