using BGame.Entities.Gamenets;
using BGame.Persistence.DataContext;
using BGame.Services.Common.DTOs;
using BGame.Services.Gamenets.Contracts.DTOs.Queries;
using BGame.Services.Gamenets.Contracts.Queries;
using Microsoft.EntityFrameworkCore;

namespace BGame.Persistence.Gamenets.Queries;

public class EfGetGamenetDirectionQuery(
    EfDataContext context
) : GetGamenetDirectionQuery
{
    public async Task<GetGamenetDirectionQueryDto?> Execute(long gamenetId)
    {
        var query = await context.Set<Gamenet>()
            .Where(gamenet => gamenet.Id == gamenetId)
            .Select(gamenet => new GetGamenetDirectionQueryDto()
                {
                    Address = gamenet.Direction.Address,
                    CityId = gamenet.Direction.CityId,
                    Coordinate = new CoordinateDto()
                    {
                        Lat = gamenet.Direction.Coordinate.Latitude,
                        Long = gamenet.Direction.Coordinate.Longitude,
                    }
                }
            ).FirstOrDefaultAsync();
        return query;
    }
}