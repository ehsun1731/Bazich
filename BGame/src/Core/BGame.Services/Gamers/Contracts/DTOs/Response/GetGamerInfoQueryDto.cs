using BGame.Entities.Locations.Cities;

namespace BGame.Services.Gamers.Contracts.DTOs.Response;

public class GetGamerInfoQueryDto
{
    public string FirstName { get; set; }=default!;
    public string LastName { get; set; }=default!;
    public string NickName { get; set; }=default!;
    public string Username { get; set; }=default!;
    public string PhoneNumber { get; set; }=default!;
    public string? Avatar { get; set; }
    public string Email { get; set; } = default!;
    public GetCityDto City { get; set; } = default!;
    public int PlatformId { get; set; }
    
}