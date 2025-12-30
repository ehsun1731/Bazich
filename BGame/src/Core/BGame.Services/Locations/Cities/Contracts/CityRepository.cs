using BGame.Contracts;

namespace BGame.Services.Locations.Cities.Contracts;

public interface CityRepository : IRepository
{
    Task<bool> ExistsById(int? cityId);
}