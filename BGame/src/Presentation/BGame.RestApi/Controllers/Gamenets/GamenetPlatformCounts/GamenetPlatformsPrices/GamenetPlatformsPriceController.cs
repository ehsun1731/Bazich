using BGame.Application.Gamenet.GamenetPlatformsPrices.AddGamenetPlatformPriceWithVipHandling.Contracts;
using BGame.Application.Gamenet.GamenetPlatformsPrices.AddGamenetPlatformPriceWithVipHandling.Contracts.Commands;
using BGame.RestApi.Config.Api;
using BGame.Services.Common.Interfaces.CurrentUsers;
using BGame.Services.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices.Contracts;
using BGame.Services.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices.Contracts.DTOs.Queries;
using BGame.Services.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices.Contracts.Queries;
using Microsoft.AspNetCore.Mvc;

namespace BGame.RestApi.Controllers.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices;

public class GamenetPlatformsPriceController(
    CurrentUserService currentUser,
    GetPlatformsPriceQuery getPlatformsPriceQuery,
    AddGamenetPlatformPriceWithVipHandlingHandler addGamenetPlatformPriceWithVipHandlingHandler,
    GamenetPlatformsPriceService service ,
    GetGamenetPlatformPriceQuery getGamenetPlatformPriceQuery) 
    : BaseApiController

{
    [HttpGet] //gamenet
    public async Task<List<GetPlatformsPriceQueryDto>> GetPlatformsPrice()
    {
        long gamenetId = (long)currentUser.GamenetId!;
        return await getPlatformsPriceQuery.Execute(gamenetId!);
    }

    [HttpPost]
    public async Task AddGamenetPlatformPriceWithVipHandling(
        [FromBody] AddGamenetPlatformPriceWithVipHandlingCommand command)
    {
        long gamenetId = (long)currentUser.GamenetId!;
        await addGamenetPlatformPriceWithVipHandlingHandler.Handle(
            command, gamenetId!);
    }

    [HttpDelete("{id}")]
    public async Task Delete([FromRoute]long id)
    {
        await service.Delete(id);
    }

    [HttpGet("{id}")]
    public async Task<GetGamenetPlatformPriceQueryDto?> GetPlatformsPriceById(long id)
    {
      return  await getGamenetPlatformPriceQuery.Execute(id);
    }
}