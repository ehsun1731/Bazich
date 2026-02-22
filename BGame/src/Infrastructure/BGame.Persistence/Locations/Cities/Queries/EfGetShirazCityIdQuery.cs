using BGame.Persistence.DataContext;
using BGame.Services.Locations.Cities.Contracts.DTOs;
using BGame.Services.Locations.Cities.Contracts.Queries;

namespace BGame.Persistence.Locations.Cities.Queries;

public class EfGetShirazCityIdQuery
    (EfDataContext context
        ): GetShirazCityIdQuery
{
    public async Task<GetShirazCityIdQueryDto> Execute()
    {
        return new GetShirazCityIdQueryDto()
        {
            ShirazCityId = 63
        };
    }
}