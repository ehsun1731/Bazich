using BGame.Contracts;
using BGame.Services.Locations.Provinces.Contracts.DTOs.Query;

namespace BGame.Services.Locations.Provinces.Contracts.Queries;

public interface GetAllCitiesByProvinceIdQuery : IQuery
{
    public Task<List<GetAllCitiesByProvinceIdQueryDto>> Execute(int provinceId);
}