using BGame.RestApi.Config.Api;
using BGame.Services.Gamenets.GamenetFacilities.Contracts.DTOs;
using BGame.Services.Gamenets.GamenetFacilities.Contracts.Queries;
using Microsoft.AspNetCore.Mvc;

namespace BGame.RestApi.Controllers.Gamenets.GamenetFacilities;

public class GamenetFacilityController(
    GetGamenetFacilitiesQuery getGamenetFacilitiesQuery
    ) : BaseApiController
{
    [HttpGet("facilities")]//gamenet
    public async Task<List<GetGamenetFacilitiesQueryDto>>
        GetGamenetFacilities( long gamenetId )
    {
        
        return await getGamenetFacilitiesQuery.Execute(gamenetId!);
    }
}