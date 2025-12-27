using BGame.RestApi.Config.Api;
using BGame.Services.Common.Interfaces.CurrentUsers;
using BGame.Services.Gamenets.GamenetPlatformCounts.Contracts.DTOs.Queries;
using BGame.Services.Gamenets.GamenetPlatformCounts.Contracts.Queries;
using Microsoft.AspNetCore.Mvc;

namespace BGame.RestApi.Controllers.Gamenets.GamenetPlatformCounts;

public class GamenetPlatformCountController(
    CurrentUserService currentUser,
    GetGamenetPlatformsCountQuery getGamenetPlatformsCountQuery, 
    GetRemainingGamenetPlatformCountsQuery  getRemainingGamenetPlatformCountsQuery
    ) : BaseApiController
{
    [HttpGet] //gamenet
    public async Task<List<GetGamenetPlatformsCountQueryDto>>
        GetGamenetPlatformsCount()
    {
        long gamenetId = (long)currentUser.GamenetId!;
        return await getGamenetPlatformsCountQuery.Execute(gamenetId);
    }

    [HttpGet("remaining")]
    public async Task<List<GetRemainingGamenetPlatformCountsQueryDto>>
        GetRemainingGamenetPlatformCounts()
    {
        long gamenetId = (long)currentUser.GamenetId!;
      return await getRemainingGamenetPlatformCountsQuery.Execute(gamenetId);
    }
}