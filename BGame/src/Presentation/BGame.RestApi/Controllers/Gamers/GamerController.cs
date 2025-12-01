using BGame.Application.Gamers.UpdateGamerProfile.Contracts;
using BGame.Application.Gamers.UpdateGamerProfile.Contracts.Commands;
using BGame.RestApi.Config.BaseAPI;
using BGame.Services.Gamers.Contracts.DTOs.Response;
using BGame.Services.Gamers.Contracts.Queries;
using Microsoft.AspNetCore.Mvc;

namespace BGame.RestApi.Controllers.Gamers;

public class GamerController(
    UpdateGamerProfileHandler updateGamerProfileHandler,
    GetGamerInfoQuery getGamerInfoQuery,
    GetGamerProfileQuery getGamerProfileQuery) 
    : BaseApiController
{
    [HttpPatch("info")]
    public async Task UpdateGamerProfile(
        string userId,
        UpdateGamerProfileCommand command)
        => await updateGamerProfileHandler.Handle(userId, command);

    [HttpGet]
    public async Task<GetGamerInfoQueryDto?> GetGamerInfoQuery(string gamerId)
        => await getGamerInfoQuery.Execute(gamerId);
    [HttpGet]
    public async Task <GetGamerProfileQueryDto?> GetGamerProfileQuery(string gamerId)
    => await getGamerProfileQuery.Execute(gamerId);

}