
namespace BGame.Application.Gamenet.AddGamenet.Contracts.Commands;

public class AddGamenetHandlerCommand
{
    public required string Username { get; set; }
    public required string Password { get; set; }
    public required string PhoneNumber { get; set; }
    public string? Email { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public required string Name { get; set; } 
    public required string Licence { get; set; } 
    public required string NationalCode { get; set; } 
    public required string Address { get; set; } 
    public string? LandLinePhone { get; set; }
    public int CityId { get; set; }
    public required LocationCommand Location { get; set; }
    public required PlatformCountCommand PlatformCountCommand { get; set; }
}