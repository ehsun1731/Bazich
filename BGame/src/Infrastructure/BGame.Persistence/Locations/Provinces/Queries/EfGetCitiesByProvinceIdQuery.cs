using BGame.Entities.Locations.Cities;
using BGame.Persistence.DataContext;
using BGame.Services.Locations.Provinces.Contracts.DTOs.Query;
using BGame.Services.Locations.Provinces.Contracts.Queries;
using Microsoft.EntityFrameworkCore;

namespace BGame.Persistence.Locations.Provinces.Queries;

public class EfGetCitiesByProvinceIdQuery(EfDataContext context) : GetCitiesByProvinceIdQuery
{
    public async Task<List<GetCitiesByProvinceIdDto>> Execute(int provinceId)
    {
        return await context.Set<City>()
            .Where(c => c.ProvinceId == provinceId)
            .Select(c => new GetCitiesByProvinceIdDto()
            {
                Id = c.Id,
                Name = c.Name,
            }).ToListAsync();
    }
}