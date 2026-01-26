namespace BGame.Services.Security.RefreshTokens.Contracts.DTOs.Response;

public class ValidateRefreshTokenResultDto
{
    public required string UserId { get; set; }
    public string Username { get; set; } = default!;
    public string? GamenetId { get; set; } /// <summary>
                                           /// ehsan:ino chikaresh konam?
                                           /// </summary>
    public required string PhoneNumber { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Email { get; set; }
    public List<string> Roles { get; set; } = [];
    public long RefreshTokenId { get; set; } = default!;
}