using BGame.RestApi.Config.BaseAPI;
using BGame.Services.Locations.Provinces.Contracts;
using BGame.Services.Locations.Provinces.Contracts.DTOs;
using BGame.Services.Locations.Provinces.Contracts.DTOs.Query;
using BGame.Services.Locations.Provinces.Contracts.Queries;
using Microsoft.AspNetCore.Mvc;

namespace BGame.RestApi.Controllers.Locations.Provinces;

public class ProvinceController(
    GetAllProvincesQuery
        getAllProvincesQuery,
    GetAllCitiesByProvinceIdQuery
        getAllCitiesByProvinceIdQuery
    ) 
    : BaseApiController
{
    [HttpGet]
    public async Task<List<GetAllProvincesQueryDto>?> GetAll()
    {
        return await getAllProvincesQuery.Execute();
    }

    [HttpGet("{Id}/cities")]
    public async Task<List<GetAllCitiesByProvinceIdQueryDto>> GetCitiesByProvinceId(
        [FromRoute] int Id)
    {
        return await getAllCitiesByProvinceIdQuery.Execute(Id);
    }
}