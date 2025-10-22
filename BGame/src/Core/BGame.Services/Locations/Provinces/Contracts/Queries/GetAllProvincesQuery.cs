using BGame.Contracts;
using BGame.Services.Locations.Provinces.Contracts.DTOs;
using BGame.Services.Locations.Provinces.Contracts.DTOs.Query;

namespace BGame.Services.Locations.Provinces.Contracts;

public interface GetAllProvincesQuery : IQuery
{
    Task<List<GetAllProvincesDto>> Execute();
}