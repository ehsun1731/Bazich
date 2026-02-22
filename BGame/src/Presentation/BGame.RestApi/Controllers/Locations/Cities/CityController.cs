using BGame.RestApi.Config.Api;
using BGame.Services.Locations.Cities.Contracts.DTOs;
using BGame.Services.Locations.Cities.Contracts.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BGame.RestApi.Controllers.Locations.Cities;

public class CityController(
    GetShirazCityIdQuery getShirazCityIdQuery
    ) : BaseApiController
{
    [AllowAnonymous]
    [HttpGet("shiraz-city-id")]
    public async Task<GetShirazCityIdQueryDto> GetShirazCityIdQuery()
    {
        return await getShirazCityIdQuery.Execute();
    }
    
}