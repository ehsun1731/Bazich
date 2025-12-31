using BGame.Application.Gamenet.CompleteProfile.Contracts;
using BGame.Application.Gamenet.CompleteProfile.Contracts.Command;
using BGame.RestApi.Config.Api;
using BGame.Services.Common.Interfaces.CurrentUsers;
using BGame.Services.Gamenets.Contracts;
using BGame.Services.Gamenets.GamenetProperties.DTOs;
using BGame.Services.Gamenets.GamenetProperties.Queries;
using BGame.Services.Gamenets.Contracts.DTOs.Request;
using Microsoft.AspNetCore.Mvc;

namespace BGame.RestApi.Controllers.Gamenets;

public class GamenetController(
    CompleteGamenetProfileHandler completeGamenetProfileHandler,
    GamenetService gamenetService,
    CurrentUserService  currentUserService,
    GetGamenetDirectionQuery getGamenetDirectionQuery)
    : BaseApiController
{
    [HttpPatch("basic-info")]
    public async Task CompleteGamenetProfile(CompleteGamenetProfileCommand cmd)
    {
        var userId = currentUserService.UserId;
        await completeGamenetProfileHandler.Handle(userId!, cmd);
    }

    [HttpGet("direction")]
    public async Task<GetGamenetDirectionQueryDto?> GetDirections()
    {
        long gamenetId = (long)currentUserService.GamenetId!;
       return await getGamenetDirectionQuery.Execute(gamenetId);
    }

    [HttpPatch("direction")]
    public async Task UpdateDirection(
        [FromBody] UpdateDirectionDto dto)
    {
        long gamenetId = (long)currentUserService.GamenetId!;
        await gamenetService.UpdateDirection(dto, gamenetId);
    }
}