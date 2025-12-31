using BGame.Entities.Gamenets;
using BGame.Persistence.DataContext;
using BGame.Services.Common.DTOs;
using BGame.Services.Gamenets.Contracts;
using BGame.Services.Gamenets.GamenetProperties.DTOs;
using BGame.Services.Gamenets.GamenetProperties.Queries;
using Microsoft.EntityFrameworkCore;

namespace BGame.Persistence.Gamenets.GamenetProperties.Queries;

public class EfGetGamenetDirectionQuery(
    EfDataContext context
) : GetGamenetDirectionQuery
{
    public async Task<GetGamenetDirectionQueryDto?> Execute(long gamenetId)
    {
        var query = await context.Set<Gamenet>()
            .Where(gamenet => gamenet.Id == gamenetId)//ehsan:q:chera dare kar mikone?testesh dare pass mishe !
            // .Include(gamenet=> gamenet.Direction)
            // .ThenInclude(direction=>direction.Coordinate)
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