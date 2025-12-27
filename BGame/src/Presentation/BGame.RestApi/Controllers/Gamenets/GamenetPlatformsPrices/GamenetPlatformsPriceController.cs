using BGame.Application.Gamenet.GamenetPlatformsPrices.XXs;
using BGame.Application.Gamenet.GamenetPlatformsPrices.XXs.Contracts;
using BGame.RestApi.Config.Api;
using BGame.Services.Common.Interfaces.CurrentUsers;
using BGame.Services.Gamenets.GamenetPlatformsPrices.Contracts.DTOs;
using BGame.Services.Gamenets.GamenetPlatformsPrices.Contracts.DTOs.Queries;
using BGame.Services.Gamenets.GamenetPlatformsPrices.Contracts.Queries;
using Microsoft.AspNetCore.Mvc;

namespace BGame.RestApi.Controllers.Gamenets.GamenetPlatformsPrices;

public class GamenetPlatformsPriceController(
    CurrentUserService currentUser,
    GetPlatformsPriceQuery getPlatformsPriceQuery,
    XXHandler xxHandler) 
    : BaseApiController

{
    [HttpGet] //gamenet
    public async Task<List<GetPlatformsPriceQueryDto>> GetPlatformsPrice()
    {
        long gamenetId = (long)currentUser.GamenetId!;
        return await getPlatformsPriceQuery.Execute(gamenetId!);
    }

    [HttpPost]
    public async Task XX([FromBody] XXCommand command)
    {
        long gamenetId = (long)currentUser.GamenetId!;
        await xxHandler.Handle(command, gamenetId!);
    }
}