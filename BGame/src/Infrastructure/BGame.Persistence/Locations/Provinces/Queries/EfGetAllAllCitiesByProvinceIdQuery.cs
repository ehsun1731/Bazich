using BGame.Entities.Locations.Cities;
using BGame.Persistence.DataContext;
using BGame.Services.Common.DTOs;
using BGame.Services.Locations.Provinces.Contracts.DTOs.Query;
using BGame.Services.Locations.Provinces.Contracts.Queries;
using Microsoft.EntityFrameworkCore;

namespace BGame.Persistence.Locations.Provinces.Queries;

public class EfGetAllAllCitiesByProvinceIdQuery(EfDataContext context) : GetAllCitiesByProvinceIdQuery
{
    public async Task<List<GetAllCitiesByProvinceIdQueryDto>> Execute(int provinceId)
    {
        return await context.Set<City>()
            .Where(c => c.ProvinceId == provinceId)
            .Select(c => new GetAllCitiesByProvinceIdQueryDto()
            {
                Id = c.Id,
                Name = c.Name,
                Coordinate = new CoordinateDto()
                {
                    Lat = c.CenterCoordinate.Latitude,
                    Long = c.CenterCoordinate.Longitude
                }
            }).ToListAsync();
    }
}