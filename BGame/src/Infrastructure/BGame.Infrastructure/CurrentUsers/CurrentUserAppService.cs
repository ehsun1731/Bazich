using System.Security.Claims;
using BGame.Services.Common.Interfaces.CurrentUsers;
using Microsoft.AspNetCore.Http;

namespace BGame.Infrastructure.CurrentUsers;

public class CurrentUserAppService(
    IHttpContextAccessor accessor)
    : CurrentUserService
{
    public string? UserId => GetUserIdFromJwtToken();
    public long? GamenetId => GetGamenetIdFromJwtToken();
    public List<string> Roles => GetRolesFromJwtToken();

    private string? GetUserIdFromJwtToken()
        => accessor.HttpContext?.User?.Claims
            .FirstOrDefault(_ => _.Type == "userid")?.Value;
    
    private long? GetGamenetIdFromJwtToken()
    {
        var value = accessor.HttpContext?.User?.Claims
            .FirstOrDefault(_ => _.Type == "gamenetid")?.Value;
        if (value is null) return null;
        return long.Parse(value);
    }

    private List<string> GetRolesFromJwtToken()
        => accessor.HttpContext?.User?.Claims
            .Where(_ => _.Type == ClaimTypes.Role)
            .Select(_ => _.Value)
            .ToList() ?? new List<string>();
}