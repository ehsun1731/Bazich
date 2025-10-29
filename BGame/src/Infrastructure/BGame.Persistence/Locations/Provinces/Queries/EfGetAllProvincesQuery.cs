using BGame.Entities.Locations.Provinces;
using BGame.Persistence.DataContext;
using BGame.Services.Locations.Provinces.Contracts;
using BGame.Services.Locations.Provinces.Contracts.DTOs;
using BGame.Services.Locations.Provinces.Contracts.DTOs.Query;
using BGame.Services.Locations.Provinces.Contracts.Queries;
using Microsoft.EntityFrameworkCore;

namespace BGame.Persistence.Locations.Provinces.Queries;

public class EfGetAllProvincesQuery(EfDataContext context) : GetAllProvincesQuery
{
    public async Task<List<GetAllProvincesQueryDto>?> Execute()
    {
        return await context.Set<Province>()
            .Select(p => new GetAllProvincesQueryDto()
            {
                Id = p.Id,
                Name = p.Name,
            }).ToListAsync();
    }
}