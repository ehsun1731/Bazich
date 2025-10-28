using BGame.Entities.Locations.Provinces;
using BGame.Persistence.DataContext;
using BGame.Services.Locations.Provinces.Contracts;
using BGame.Services.Locations.Provinces.Contracts.DTOs;
using BGame.Services.Locations.Provinces.Contracts.DTOs.Query;
using BGame.Services.Locations.Provinces.Contracts.Queries;
using Microsoft.EntityFrameworkCore;

namespace BGame.Persistence.Locations.Provinces.Queries;

public class EfGetAllProvincesQuery(EfDataContext _context) : GetAllProvincesQuery
{
    public async Task<List<GetAllProvincesDto>> Execute()
    {
        return await _context.Set<Province>()
            .Select(p => new GetAllProvincesDto()
            {
                Id = p.Id,
                Name = p.Name,
            }).ToListAsync();
    }
}