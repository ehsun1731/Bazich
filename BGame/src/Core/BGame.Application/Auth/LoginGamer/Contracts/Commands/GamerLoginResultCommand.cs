namespace BGame.Application.Auth.LoginGamer.Contracts.Commands;

public class GamerLoginResultCommand
{
    public string AccessToken { get; set; } = default!;
    public string RefreshToken { get; set; } = default!;
}