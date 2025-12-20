namespace BGame.Application.Auth.LoginGamenet.Contracts.Commands;

public class GamenetLoginResultCommand
{
    public string AccessToken { get; set; } = default!;
    public string RefreshToken { get; set; } = default!;
}