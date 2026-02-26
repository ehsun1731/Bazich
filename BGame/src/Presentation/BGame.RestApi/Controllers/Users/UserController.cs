
using BGame.Application.Gamenet.AddGamenet.Contracts;
using BGame.Application.Gamenet.AddGamenet.Contracts.Commands;
using BGame.Application.Gamers.AddGamer.Contracts;
using BGame.Application.Gamers.AddGamer.Contracts.Commands;
using BGame.RestApi.Config.Api;
using BGame.Services.Common.Interfaces.ClientIps;
using BGame.Services.Common.Interfaces.CurrentUsers;
using BGame.Services.Users.Contracts;
using BGame.Services.Users.Contracts.DTOs.Query;
using BGame.Services.Users.Contracts.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BGame.RestApi.Controllers.Users;

public class UserController(
    UserService service,
    AddGamerHandler addGamerHandler,
    DoesGamenetNationalCodeExistsQuery 
        doesGamenetNationalCodeExistsQuery,
    DoesGamenetPhoneNumberExistsQuery
        doesGamenetPhoneNumberExistsQuery,
    DoesGamenetEmailExistsQuery
        doesGamenetEmailExistsQuery,
    DoesGamenetUsernameExistsQuery
        doesGamenetUsernameExistsQuery,
    DoesGamerPhoneNumberExistsQuery
        doesGamerPhoneNumberExistsQuery,
    DoesGamerEmailExistsQuery 
        doesGamerEmailExistsQuery,
    DoesGamerUserNameExistsQuery 
        doesGamerUserNameExistsQuery,
    AddGamenetHandler
        addGamenetHandler,
    CurrentUserService
        currentUserService,
    GetUserProfileCompletedQuery 
        getUserProfileCompletedQuery,
    ClientIpService  
        clientIpService)
    : BaseApiController
{
    [AllowAnonymous]
    [HttpPost("gamer")]
    public async Task<IActionResult> RegisterGamer([FromBody] AddGamerRequestHandlerCommand cmd)
    {
        var ip = clientIpService.GetClientIp();
        var jwt = await addGamerHandler.Handle(cmd,ip);
        return Ok(jwt);
    }

    [AllowAnonymous]
    [HttpPost("gamenet")]
    public async Task<IActionResult> AddGamenet(
        [FromBody] AddGamenetRequestHandlerCommand cmd)
    {
        var ip = clientIpService.GetClientIp();
        var jwt = await addGamenetHandler.Handle(cmd,ip);
        return Ok(jwt);
    }
    [AllowAnonymous]
    [HttpGet("gamenet-nationalcode-exists")]
    public async Task<DoesGamenetNationalCodeExistsQueryDto>
        DoesGamenetNationalCodeExists([FromQuery] string nationalCode)
    {
        return await doesGamenetNationalCodeExistsQuery.Execute(nationalCode);
    }

    [AllowAnonymous]
    [HttpGet("gamenet-phonenumber-exists")]
    public async Task<DoesGamenetPhoneNumberExistsQueryDto>
        DoesGamenetPhoneNumberExists([FromQuery] string phoneNumber)
    {
        return await doesGamenetPhoneNumberExistsQuery.Execute(phoneNumber);
    }
    [AllowAnonymous]
    [HttpGet("gamenet-email-exists")]
    public async Task<DoesGamenetEmailExistsQueryDto>
        DoesGamenetEmailExists([FromQuery] string email)
    {
        return await doesGamenetEmailExistsQuery.Execute(email);
    }
    [AllowAnonymous]
    [HttpGet("gamenet-usernamme-exists")]
    public async Task<DoesGamenetUsernameExistsQueryDto>
        DoesGamenetUsernameExists([FromQuery] string username)
    {
        return await doesGamenetUsernameExistsQuery.Execute(username);
    }
    [AllowAnonymous]
    [HttpGet("gamer-phonenumber-exists")]
    public async Task<DoesGamerPhoneNumberExistsQueryDto> DoesGamerPhoneNumberExists(
        [FromQuery] string phoneNumber)
    {
        return await doesGamerPhoneNumberExistsQuery.Execute(phoneNumber);
    }
    [AllowAnonymous]
    [HttpGet("gamer-email-exists")]
    public async Task<DoesGamerEmailExistsQueryDto> DoesGamerEmailExists(
        [FromQuery] string email)
    {
        return await doesGamerEmailExistsQuery.Execute(email);
    }
    [AllowAnonymous]
    [HttpGet("gamer-username-exists")]
    public async Task<DoesGamerUserNameExistsQueryDto> DoesGamerUserNameExists(
        [FromQuery] string userName)
    {
        return await doesGamerUserNameExistsQuery.Execute(userName);
    }

    [HttpGet("profile-completed")]
    public async Task<GetUserProfileCompletedQueryDto> GetProfileCompleted()
    {
        var userId = currentUserService.UserId;
        return await getUserProfileCompletedQuery.Execute(userId!);
    }
}