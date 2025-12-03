using BGame.Application.Gamers.CompleteProfile.Contracts;
using BGame.Application.Gamers.CompleteProfile.Contracts.Command;
using BGame.Application.Gamers.UpdateGamerProfile.Contracts;
using BGame.Application.Gamers.UpdateGamerProfile.Contracts.Commands;
using BGame.RestApi.Config.BaseAPI;
using BGame.Services.Common.Interfaces.CurrentUsers;
using BGame.Services.Gamers.Contracts.DTOs.Response;
using BGame.Services.Gamers.Contracts.Queries;
using Microsoft.AspNetCore.Mvc;

namespace BGame.RestApi.Controllers.Gamers;

public class GamerController(
    CurrentUserService currentUserService,
    UpdateGamerProfileHandler updateGamerProfileHandler,
    GetGamerInfoQuery getGamerInfoQuery,
    CompleteGamerProfileHandler completeGamerProfileHandler)
    : BaseApiController
{
    [HttpPatch("info")]
    public async Task UpdateGamerProfile([
            FromBody]
        UpdateGamerProfileCommand command)
    {
        var userId = currentUserService.UserId;
        await updateGamerProfileHandler.Handle(userId!, command);
    }

    [HttpPatch("basic-info")]
    public async Task CompleteProfile(
        CompleteGamerProfileHandlerCommand command)
    {
        var userId = currentUserService.UserId;
        await completeGamerProfileHandler.Handle(userId!, command);
    }


    [HttpGet("info")]
    public async Task<GetGamerInfoQueryDto?> GetGamerInfoQuery()
    {
        var userId = currentUserService.UserId!;
        return await getGamerInfoQuery.Execute(userId);
    }
}