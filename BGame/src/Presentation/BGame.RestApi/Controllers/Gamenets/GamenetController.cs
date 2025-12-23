using BGame.Application.Gamenet.CompleteProfile.Contracts;
using BGame.Application.Gamenet.CompleteProfile.Contracts.Command;
using BGame.RestApi.Config.Api;
using BGame.Services.Common.Interfaces.CurrentUsers;
using BGame.Services.Gamenets.Contracts;
using BGame.Services.Gamenets.GamenetPlatformsPrices.Contracts.DTOs;
using BGame.Services.Gamenets.GamenetPlatformsPrices.Contracts.Queries;
using Microsoft.AspNetCore.Mvc;

namespace BGame.RestApi.Controllers.Gamenets;

public class GamenetController(
    CompleteGamenetProfileHandler completeGamenetProfileHandler,
    GamenetService gamenetService,
    GetPlatformsPriceQuery getPlatformsPriceQuery,
    CurrentUserService  currentUserService)
    : BaseApiController
{
    [HttpPatch("basic-info")]
    public async Task CompleteGamenetProfile(CompleteGamenetProfileCommand cmd)
    {
        var userId = currentUserService.UserId;
        await completeGamenetProfileHandler.Handle(userId!, cmd);
    }

    [HttpGet("platforms-price")]
    public async Task<List<GetPlatformsPriceQueryDto>> GetPlatformsPrice()
    {
        var gamenetUserId = currentUserService.UserId;
        return await getPlatformsPriceQuery.Execute(gamenetUserId!);
    }
    
}