using BGame.Contracts;
using BGame.Services.Locations.Provinces.Contracts.DTOs.Query;

namespace BGame.Services.Locations.Provinces.Contracts.Queries;

public interface GetCitiesByProvinceIdQuery : IQuery
{
    public Task<List<GetCitiesByProvinceIdDto>> Execute(int provinceId);
}