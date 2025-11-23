namespace BGame.Application.Gamers.UpdateGamerProfile.Contracts.Commands;

public class UpdateGamerProfileCommand
{
    public string UserName { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string? Email { get; set; }
    public string NicKName { get; set; }
    public string? Avatar { get; set; }
    public int CityId { get; set; }
    public int PlatformId { get; set; }
}