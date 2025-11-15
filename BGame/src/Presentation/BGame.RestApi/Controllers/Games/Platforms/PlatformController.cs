using BGame.RestApi.Config.BaseAPI;
using BGame.Services.Games.Platforms.Contracts;
using BGame.Services.Games.Platforms.Contracts.DTOs.Query;
using BGame.Services.Games.Platforms.Contracts.DTOs.Request;
using BGame.Services.Games.Platforms.Contracts.Queries;
using Microsoft.AspNetCore.Mvc;

namespace BGame.RestApi.Controllers.Games.Platforms;

public class PlatformController (
    PlatformService  service,
    GetGamerPlatformsQuery
        getGamerPlatformsQuery,
    GetGamenetPlatformsQuery
        getGamenetPlatformsQuery)
    : BaseApiController
{
    [HttpPost]
    public async Task Add([FromBody] AddPlatformDto dto)
    {
        await service.Add(dto);
    }
    
    
    [HttpGet("gamer-platforms")]
    public async Task<List<GetGamerPlatformsQueryDto>> GetGamerPlatforms()
    {
        return await getGamerPlatformsQuery.Execute();
    }

    [HttpGet("gamenet-platforms")]
    public async Task<List<GetGameNetPlatformsQueryDto>> GetGamenetPlatforms()
    {
        return await getGamenetPlatformsQuery.Execute();
    }

}