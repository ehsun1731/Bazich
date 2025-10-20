using BGame.Entities.Locations.Cities;
using BGame.Entities.Locations.Provinces;
using BGame.Persistence.DataContext;
using BGame.Services.Locations.Provinces.Contracts;
using BGame.Services.Locations.Provinces.Contracts.DTOs;
using BGame.Services.Locations.Provinces.Contracts.DTOs.Query;
using Microsoft.EntityFrameworkCore;

namespace BGame.Persistence.Locations.Provinces;

public class EfProvinceQuery(EfDataContext _context) : ProvinceQuery
{
    public async Task<List<GetProvincesDto>> GetAll()
    {
        return await _context.Set<Province>()
            .Select(p => new GetProvincesDto()
            {
                Id = p.Id,
                Name = p.Name,
            }).ToListAsync();
    }
}