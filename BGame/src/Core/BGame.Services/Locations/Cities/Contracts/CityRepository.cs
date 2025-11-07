namespace BGame.Services.Locations.Cities.Contracts;

public interface CityRepository
{
    Task<bool> ExistsById(int cityId);
}