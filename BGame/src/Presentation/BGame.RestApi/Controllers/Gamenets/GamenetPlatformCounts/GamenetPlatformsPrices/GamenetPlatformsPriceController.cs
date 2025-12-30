using BGame.Application.Gamenet.GamenetPlatformsPrices.AddGamenetPlatformPriceWithVipHandling.Contracts;
using BGame.Application.Gamenet.GamenetPlatformsPrices.AddGamenetPlatformPriceWithVipHandling.Contracts.Commands;
using BGame.Application.Gamenet.GamenetPlatformsPrices.UpdateGamenetPlatformPriceWithVipHandling.Contracts;
using BGame.Application.Gamenet.GamenetPlatformsPrices.UpdateGamenetPlatformPriceWithVipHandling.Contracts.Commands;
using BGame.RestApi.Config.Api;
using BGame.Services.Common.Interfaces.CurrentUsers;
using BGame.Services.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices.Contracts;
using BGame.Services.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices.Contracts.DTOs.Queries;
using BGame.Services.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices.Contracts.Queries;
using Microsoft.AspNetCore.Mvc;

namespace BGame.RestApi.Controllers.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices;

public class GamenetPlatformsPriceController(
    CurrentUserService
        currentUser,
    GamenetPlatformsPriceService 
        service ,
    GetPlatformsPriceQuery 
        getPlatformsPriceQuery,
    GetGamenetPlatformPriceQuery 
        getGamenetPlatformPriceQuery,
    AddGamenetPlatformPriceWithVipHandlingHandler
        addGamenetPlatformPriceWithVipHandlingHandler,
    UpdateGamenetPlatformPriceWithVipHandlingHandler
        UpdateGamenetPlatformPriceWithVipHandlingHandler) 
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

    [HttpPatch("{id}")]
    public async Task Update(
        [FromBody] UpdateGamenetPlatformPriceWithVipHandlingCommand command,
        [FromRoute] long id)
    {
        long gamenetId = (long)currentUser.GamenetId!;
        await UpdateGamenetPlatformPriceWithVipHandlingHandler.Handle(
            command,
            gamenetId, 
            id);
    }
}