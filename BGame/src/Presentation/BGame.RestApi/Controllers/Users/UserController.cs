using BGame.Entities.Users;
using BGame.RestApi.Config.BaseAPI;
using BGame.Services.Users.Contracts;
using BGame.Services.Users.Contracts.DTOs.Query;
using Microsoft.AspNetCore.Mvc;

namespace BGame.RestApi.Controllers.Users;

public class UserController(
    UserService _userService) : BaseApiController
{
    [HttpGet("gamer-phonenumber-exists")]
    public async Task<IsGamerPhoneNumberExistsDto> IsGamerPhoneNumberExists(
        [FromQuery]string phoneNumber)
    {
        return await _userService.IsGamerPhoneNumberExists(phoneNumber);
    }

    [HttpGet("gamer-email-exists")]
    public async Task<DoesGamerEmailExistsDto> DoesGamerEmailExists(
        [FromQuery]string email)
    {
        return await _userService.DoesGamerEmailExists(email);
    }
    [HttpGet("gamer-username-exists")]
    public async Task<DoesGamerUserNameExistsDto> DoesGameruserNameExists(
        [FromQuery]string userName)
    {
        return await _userService.DoesGamerUserNameExists(userName);
    }
}