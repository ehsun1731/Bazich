using BGame.Entities.Locations.Cities;

namespace BGame.Services.Gamers.Contracts.DTOs.Response;

public class GetGamerInfoDto
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string NickName { get; set; }
    public string Username { get; set; }
    public string PhoneNumber { get; set; }
    public string? Avatar { get; set; }
    public string? Email { get; set; }
    public GetCityDto City { get; set; }
    public int PlatformId { get; set; }
    
}