using BGame.RestApi.Config.BaseAPI;
using BGame.Services.Locations.Provinces.Contracts;
using BGame.Services.Locations.Provinces.Contracts.DTOs;
using BGame.Services.Locations.Provinces.Contracts.DTOs.Query;
using Microsoft.AspNetCore.Mvc;

namespace BGame.RestApi.Controllers.Provinces;

public class ProvinceController(
    ProvinceQuery provinceQuery) 
    : BaseApiController
{
    [HttpGet]
    public async Task <List<GetProvincesDto>> GetAll()
    {
        return await provinceQuery.GetAll();
    }

    [HttpGet("{Id}/cities")]
    public async Task<List<GetCitiesByProvinceIdDto>> getCitiesByProvinceId(
        [FromRoute] int Id)
    {
        return await provinceQuery.GetCities(Id);
    }
}