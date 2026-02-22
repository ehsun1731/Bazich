using BGame.Contracts;
using BGame.Services.Locations.Cities.Contracts.DTOs;

namespace BGame.Services.Locations.Cities.Contracts.Queries;

public interface  GetShirazCityIdQuery : IQuery
{
    Task<GetShirazCityIdQueryDto> Execute();
}