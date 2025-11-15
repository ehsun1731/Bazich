using System.ComponentModel.DataAnnotations;

namespace BGame.Services.Games.Platforms.Contracts.DTOs.Request;

public class AddPlatformDto
{
    [MaxLength(100)]
    public required string Title { get; set; }
    [MaxLength(250)]
    public string? Description { get; set; }
    [MaxLength(36)]
    public required string Media { get; set; }
    public required bool ForGamer { get; set; }
    public required bool ForGamenet { get; set; }
}