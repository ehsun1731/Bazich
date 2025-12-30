using BGame.Entities.Locations.Cities;
using BGame.Persistence.DataContext;
using BGame.Services.Locations.Cities.Contracts;
using Microsoft.EntityFrameworkCore;

namespace BGame.Persistence.Locations.Cities;

public class EfCityRepository(
    EfDataContext context)
    : CityRepository
{
    private readonly DbSet<City> _cities = context.Set<City>();

    public async Task<bool> ExistsById(int? cityId)
        => await _cities.AnyAsync(_ => _.Id == cityId);
}