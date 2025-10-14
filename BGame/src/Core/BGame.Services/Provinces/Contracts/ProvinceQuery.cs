using BGame.Contracts;
using BGame.Services.Provinces.Contracts.DTOs;

namespace BGame.Services.Provinces.Contracts;

public interface ProvinceQuery : IQuery
{
    Task<List<GetProvincesDto>> GetAll();
    Task<List<GetCitiesByProvinceIdDto>> GetCities(int provinceId);
}