using BGame.RestApi.Config.Api;
using BGame.Services.Gamenets.GamenetPlatformsPrices.Contracts.DTOs;
using BGame.Services.Gamenets.GamenetPlatformsPrices.Contracts.Queries;
using Microsoft.AspNetCore.Mvc;

namespace BGame.RestApi.Controllers.Gamenets.GamenetPlatformsPrices;

public class GamenetPlatformsPriceController(
    GetPlatformsPriceQuery getPlatformsPriceQuery) 
    : BaseApiController

{
    [HttpGet("platforms-price")]//gamenet
    public async Task<List<GetPlatformsPriceQueryDto>> GetPlatformsPrice( long gamenetId )
    {
     
        return await getPlatformsPriceQuery.Execute(gamenetId!);
    }
}