using BGame.Contracts;
using BGame.Services.Locations.Provinces.Contracts.DTOs.Query;

namespace BGame.Services.Locations.Provinces.Contracts.Queries;

public interface GetAllProvincesQuery : IQuery
{
    Task<List<GetAllProvincesQueryDto>?> Execute();
}