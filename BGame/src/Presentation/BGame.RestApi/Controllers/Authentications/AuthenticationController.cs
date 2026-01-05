using BGame.Application.Auth.LoginGamenet.Contracts;
using BGame.Application.Auth.LoginGamenet.Contracts.Commands;
using BGame.Application.Auth.LoginGamer.Contracts;
using BGame.Application.Auth.LoginGamer.Contracts.Commands;
using BGame.RestApi.Config.Api;
using BGame.RestApi.Config.Api.Attributes;
using BGame.Services.Common.Interfaces.ClientIps;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BGame.RestApi.Controllers.Authentications;

[NoRouteSuffix]
public class AuthenticationController(
    ClientIpService  clientIpService,
    LoginGamerHandler loginGamerHandler,
    LoginGamenetHandler loginGamenetHandler
    ) : BaseApiController
{
    [AllowAnonymous]
    [HttpPost("login-gamer")]
    public async Task<IActionResult> LoginGamer(
        [FromBody]GamerLoginRequestCommand dto)
    {
        try
        {
            var ip = clientIpService.GetClientIp();
            var result = await loginGamerHandler.Handle(dto, ip);
            return Ok(result);
        }
        catch (Exception e)
        {
            return Unauthorized(new { error = e.GetType().Name });
        }
    }

    [AllowAnonymous]
    [HttpPost("login-gameenet")]
    public async Task<IActionResult> LoginGamenet(
        [FromBody] GamenetLoginRequestCommand dto)
    {
        try
        {
            var ip = clientIpService.GetClientIp();
            var result = await loginGamenetHandler.Handle(dto, ip);
            return Ok(result);
        }
        catch (Exception e)
        {
            return Unauthorized(new { error = e.GetType().Name });
        }
    }
}