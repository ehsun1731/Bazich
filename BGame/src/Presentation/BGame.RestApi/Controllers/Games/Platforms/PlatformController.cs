using BGame.RestApi.Config.Api;
using BGame.Services.Games.Platforms.Contracts;
using BGame.Services.Games.Platforms.Contracts.DTOs.Query;
using BGame.Services.Games.Platforms.Contracts.DTOs.Request;
using BGame.Services.Games.Platforms.Contracts.Queries;
using Microsoft.AspNetCore.Authorization;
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
    [AllowAnonymous]
    [HttpPost]
    public async Task Add([FromBody] AddPlatformDto dto)
    {
        await service.Add(dto);
    }
    
    
    [HttpGet("for-gamer")]
    public async Task<List<GetGamerPlatformsQueryDto>> GetGamerPlatforms()
    {
        return await getGamerPlatformsQuery.Execute();
    }

    [HttpGet("for-gamenet")]
    public async Task<List<GetGameNetPlatformsQueryDto>> GetGamenetPlatforms()
    {
        return await getGamenetPlatformsQuery.Execute();
    }

}