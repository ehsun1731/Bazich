using BGame.Application.Gamenet.AddGamenet.Contracts;
using BGame.Application.Gamenet.AddGamenet.Contracts.Commands;
using BGame.Application.Gamers.AddGamer.Contracts;
using BGame.Application.Gamers.AddGamer.Contracts.DTOs;
using BGame.RestApi.Config.BaseAPI;
using BGame.RestApi.Config.BaseAPI.Attributes;
using BGame.RestApi.Config.Versioning;
using BGame.Services.Common.Interfaces.identity;
using BGame.Services.Common.Interfaces.Security;
using BGame.Services.Users.Contracts;
using BGame.Services.Users.Contracts.DTOs.Request;
using BGame.Services.Users.Contracts.DTOs.Response;
using Microsoft.AspNetCore.Mvc;

namespace BGame.RestApi.Controllers.Authentications;

[AddRouteSuffix(false)]
public class AuthenticationController(
    UserService service,
    IdentityService passwordHasher,
    TokenService tokenService,
    AddGamerHandler addGamerHandler,
    AddGamenetHandler addGamenetHandler) : BaseApiController
{
    [HttpPost("register-gamer")]
    public async Task<IActionResult> RegisterGamer([FromBody] AddGamerHandlerCommand cmd)
    {
        var response = await addGamerHandler.Handle(cmd);
        
        var jwt = tokenService.GenerateToken(response);
        return Ok(jwt);
    }
    
    [HttpPost("register-gameenet")]
    public async Task<IActionResult> RegisterGamenet([FromBody] AddGamenetHandlerCommand cmd)
    {
        var response = await addGamenetHandler.Handle(cmd);
        
        var jwt = tokenService.GenerateToken(response);
        return Ok(jwt);
    }
    
    [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequestDto dto)
        {
            var user = await service.FindByUsername(dto.Username);
            if (user.IsExist && passwordHasher.VerifyPassword(user.Password!,
                    dto.Password))
            {
                return Ok(tokenService.GenerateToken(new BaseUserInformationDto
                {
                    Username = dto.Username,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    PhoneNumber = user.PhoneNumber!,
                    Roles = user.Roles,
                    Id = user.UserId!
                }));
            }
            else
            {
                return Unauthorized();
            }
        }
}