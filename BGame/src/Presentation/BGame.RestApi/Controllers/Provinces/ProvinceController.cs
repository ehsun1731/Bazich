using BGame.RestApi.Config.BaseAPI;
using BGame.Services.Provinces.Contracts;
using BGame.Services.Provinces.Contracts.DTOs;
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
        [FromRoute] int provinceId)
    {
        return await provinceQuery.GetCities(provinceId);
    }
}