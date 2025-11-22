namespace BGame.Services.Gamers.Contracts.DTOs.Request;

public class UpdateGamerDto
{
    public string NicKName { get; set; }
    public string? Avatar { get; set; }
    public int CityId { get; set; }
    public int PlatformId { get; set; }
}