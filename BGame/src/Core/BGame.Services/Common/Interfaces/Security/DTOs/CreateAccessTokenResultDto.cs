namespace BGame.Services.Common.Interfaces.Security.DTOs;

public class CreateAccessTokenResultDto
{
    public string AccessToken { get; set; } = default!;
    public string Jit { get; set; } = default!;
}