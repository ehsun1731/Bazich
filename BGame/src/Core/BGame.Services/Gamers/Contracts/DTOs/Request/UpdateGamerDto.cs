using System.ComponentModel.DataAnnotations;

namespace BGame.Services.Gamers.Contracts.DTOs.Request;

public class UpdateGamerDto
{
    [Required, MaxLength(150)] public required string NicKName { get; set; }
    public required int CityId { get; set; }
    public required int PlatformId { get; set; }
}