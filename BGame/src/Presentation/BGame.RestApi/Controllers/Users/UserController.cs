using BGame.RestApi.Config.BaseAPI;
using BGame.Services.Users.Contracts;
using BGame.Services.Users.Contracts.DTOs.Query;
using BGame.Services.Users.Contracts.Queries;
using Microsoft.AspNetCore.Mvc;

namespace BGame.RestApi.Controllers.Users;

public class UserController(
    UserService service,
    DoesGamenetNationalCodeExistsQuery 
        doesGamenetNationalCodeExistsQuery,
    DoesGamenetPhoneNumberExistsQuery
        doesGamenetPhoneNumberExistsQuery)
    : BaseApiController
{
    [HttpGet("gamenet-nationalcode-exists")]
    public async Task<DoesGamenetNationalCodeExistsQueryDto>
        DoesGamenetNationalCodeExists([FromQuery] string phoneNumber)
    {
        return await doesGamenetNationalCodeExistsQuery.Execute(phoneNumber);
    }
    
    [HttpGet("gamenet-phonenumber-exists")]
    public async Task<DoesGamenetPhoneNumberExistsQueryDto>
        DoesGamenetPhoneNumberExists([FromQuery] string phoneNumber)
    {
        return await doesGamenetPhoneNumberExistsQuery.Execute(phoneNumber);
    }
}