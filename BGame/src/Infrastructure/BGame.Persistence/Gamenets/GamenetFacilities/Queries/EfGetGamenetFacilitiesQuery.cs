using BGame.Entities.Gamenets.GamenetFacilities;
using BGame.Entities.Gamenets.GamenetFacilities.Facilities;
using BGame.Entities.Users;
using BGame.Persistence.DataContext;
using BGame.Services.Gamenets.GamenetFacilities.Contracts.DTOs;
using BGame.Services.Gamenets.GamenetFacilities.Contracts.DTOs.Queries;
using BGame.Services.Gamenets.GamenetFacilities.Contracts.Queries;
using BGame.Services.Games.Platforms.Contracts.DTOs.Query;
using Microsoft.EntityFrameworkCore;

namespace BGame.Persistence.Gamenets.GamenetFacilities.Queries;

public class EfGetGamenetFacilitiesQuery(
    EfDataContext context)
    : GetGamenetFacilitiesQuery
{
    public Task<List<GetGamenetFacilitiesQueryDto>> Execute(
        long gameneId)
    {
        var query = (
            from facility in context.Set<Facility>()
            join gFacility in context.Set<GamenetFacility>()
                    .Where(_ => _.Gamenet.Id == gameneId)
                on facility.Id equals gFacility.FacilityId
                into gamenetFacilities
            from gamenetFacility in gamenetFacilities.DefaultIfEmpty()
            select new GetGamenetFacilitiesQueryDto
            {
                Id = facility.Id,
                Title = facility.Title,
                IsActive = gamenetFacility != null,
            }
        ).ToListAsync();
        return query;
    }
}