namespace BGame.Application.Gamers.AddGamer.Contracts.Commands;

public class AddGamerResultCommand
{
    
    public string AccessToken { get; set; } = default!;
    public string RefreshToken { get; set; } = default!;
}