using BGame.RestApi.Config.Api;
using BGame.Services.Gamenets.GamenetPlatformCounts.Contracts.DTOs.Queries;
using BGame.Services.Gamenets.GamenetPlatformCounts.Contracts.Queries;
using Microsoft.AspNetCore.Mvc;

namespace BGame.RestApi.Controllers.Gamenets.GamenetPlatformCounts;

public class GamenetPlatformCountController(
    GetGamenetPlatformsCountQuery getGamenetPlatformsCountQuery 
    ) : BaseApiController
{
    

    [HttpGet("platforms-count")]//gamenet
    public async Task<List<GetGamenetPlatformsCountQueryDto>>
        GetGamenetPlatformsCount( long gamenetId )
    {
        
        return await getGamenetPlatformsCountQuery.Execute(gamenetId!);
    }
}