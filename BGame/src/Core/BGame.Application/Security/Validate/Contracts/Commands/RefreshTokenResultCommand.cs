namespace BGame.Application.Security.Validate.Contracts.Commands;

public class RefreshTokenResultCommand
{
    
    public string AccessToken { get; set; } = default!;
    public string RefreshToken { get; set; } = default!;
 }