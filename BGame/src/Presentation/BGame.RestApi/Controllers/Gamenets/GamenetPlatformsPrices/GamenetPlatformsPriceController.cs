using BGame.RestApi.Config.Api;
using BGame.Services.Common.Interfaces.CurrentUsers;
using BGame.Services.Gamenets.GamenetPlatformsPrices.Contracts.DTOs;
using BGame.Services.Gamenets.GamenetPlatformsPrices.Contracts.DTOs.Queries;
using BGame.Services.Gamenets.GamenetPlatformsPrices.Contracts.Queries;
using Microsoft.AspNetCore.Mvc;

namespace BGame.RestApi.Controllers.Gamenets.GamenetPlatformsPrices;

public class GamenetPlatformsPriceController(
    CurrentUserService currentUser,
    GetPlatformsPriceQuery getPlatformsPriceQuery) 
    : BaseApiController

{
    [HttpGet] //gamenet
    public async Task<List<GetPlatformsPriceQueryDto>> GetPlatformsPrice()
    {
        long gamenetId = (long)currentUser.GamenetId!;
        return await getPlatformsPriceQuery.Execute(gamenetId!);
    }
}