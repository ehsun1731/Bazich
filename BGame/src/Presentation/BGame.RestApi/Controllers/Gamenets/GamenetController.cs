using BGame.Application.Gamenet.CompleteProfile.Contracts;
using BGame.Application.Gamenet.CompleteProfile.Contracts.Command;
using BGame.RestApi.Config.BaseAPI;
using BGame.Services.Common.Interfaces.CurrentUsers;
using BGame.Services.Gamenets.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace BGame.RestApi.Controllers.Gamenets;

public class GamenetController(
    CompleteGamenetProfileHandler completeGamenetProfileHandler,
    GamenetService gamenetService,
    CurrentUserService  currentUserService)
    : BaseApiController
{
    [HttpPatch("basic-info")]
    public async Task CompleteGamenetProfile(CompleteGamenetProfileCommand cmd)
    {
        var userId = currentUserService.UserId;
        await completeGamenetProfileHandler.Handle(userId!, cmd);
    }
    
}