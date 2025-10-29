using BGame.RestApi.Config.BaseAPI;
using BGame.Services.Games.Platforms.Contracts;
using BGame.Services.Games.Platforms.Contracts.Dtos.Request;
using Microsoft.AspNetCore.Mvc;

namespace BGame.RestApi.Controllers.Games.Platforms;

public class PlatformController (
    PlatformService  service)
    : BaseApiController
{
    [HttpPost]
    public async Task Add([FromBody] AddPlatformDto dto)
    {
        await service.Add(dto);
    }
    
}