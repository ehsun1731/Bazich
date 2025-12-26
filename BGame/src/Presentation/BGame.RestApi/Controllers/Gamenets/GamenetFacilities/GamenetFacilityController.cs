using BGame.RestApi.Config.Api;
using BGame.Services.Common.Interfaces.CurrentUsers;
using BGame.Services.Gamenets.GamenetFacilities.Contracts;
using BGame.Services.Gamenets.GamenetFacilities.Contracts.DTOs;
using BGame.Services.Gamenets.GamenetFacilities.Contracts.DTOs.Queries;
using BGame.Services.Gamenets.GamenetFacilities.Contracts.DTOs.Requests;
using BGame.Services.Gamenets.GamenetFacilities.Contracts.Queries;
using Microsoft.AspNetCore.Mvc;

namespace BGame.RestApi.Controllers.Gamenets.GamenetFacilities;

public class GamenetFacilityController(
    CurrentUserService currentUser,
    GetGamenetFacilitiesQuery getGamenetFacilitiesQuery,
    GamenetFacilityService gamenetFacilityService
    ) : BaseApiController
{
    [HttpGet]//gamenet
    public async Task<List<GetGamenetFacilitiesQueryDto>>
        GetGamenetFacilities()
    {
        long gamenetId = (long)currentUser.GamenetId!;
        return await getGamenetFacilitiesQuery.Execute(gamenetId);
    }

    [HttpPatch]
    public async Task UpdateGamenetFacilities(
        [FromBody] UpdateGamenetFacilityDto dto)
    {
        long gamenetId = (long)currentUser.GamenetId!;
        await gamenetFacilityService.Update(dto,gamenetId);
    }
}