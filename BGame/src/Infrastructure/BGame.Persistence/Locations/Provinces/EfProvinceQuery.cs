using BGame.Entities.Locations.Cities;
using BGame.Entities.Locations.Provinces;
using BGame.Persistence.DataContext;
using BGame.Services.Provinces.Contracts;
using BGame.Services.Provinces.Contracts.DTOs;
using Microsoft.EntityFrameworkCore;

namespace BGame.Persistence.Locations.Provinces;

public class EfProvinceQuery(EfDataContext _context) : ProvinceQuery
{
    public async Task<List<GetProvincesDto>> GetAll()
    {
      return await _context.Set<Province>()
            .Select(p => new GetProvincesDto()
            {
                Id =p.Id,
                Name = p.Name,
            }).ToListAsync();
    }

    public async Task<List<GetCitiesByProvinceIdDto>> GetCities(int provinceId)
    {
        return await _context.Set<City>()
            .Where(c => c.Id == provinceId)
            .Select(c => new GetCitiesByProvinceIdDto()
            {
                Id = c.Id,
                Name = c.Name,
            }).ToListAsync();
    }
}