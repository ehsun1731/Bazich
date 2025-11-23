using BGame.Application.Gamers.UpdateGamerProfile.Contracts;
using BGame.Application.Gamers.UpdateGamerProfile.Contracts.Commands;
using BGame.RestApi.Config.BaseAPI;
using Microsoft.AspNetCore.Mvc;

namespace BGame.RestApi.Controllers.Gamers;

public class GamerController(
    UpdateGamerProfileHandler updateGamerProfileHandler
    ): BaseApiController
{
    [HttpPatch("info")]
    public async Task UpdateGamerProfile(
        UpdateGamerProfileCommand command,
        string userId)
    {
        updateGamerProfileHandler.Handle(command , userId);
    }
    
}