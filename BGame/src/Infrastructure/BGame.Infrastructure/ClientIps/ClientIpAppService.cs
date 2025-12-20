using BGame.Services.Common.Interfaces.ClientIps;
using BGame.Services.Common.Interfaces.ClientIps.Exceptions;
using Microsoft.AspNetCore.Http;

namespace BGame.Infrastructure.ClientIps;

public class ClientIpAppService(
    IHttpContextAccessor accessor) : ClientIpService
{
    public string GetClientIp()
        => accessor.HttpContext!.Connection.RemoteIpAddress!.ToString()
        ??throw new CannotGetClientIpException();
}