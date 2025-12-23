using BGame.Entities.Gamenets.GamenetFacilities;
using BGame.Entities.Gamenets.GamenetFacilities.Facilities;
using BGame.Persistence.DataContext;
using BGame.Services.Gamenets.GamenetFacilities.Contracts.DTOs;
using BGame.Services.Gamenets.GamenetFacilities.Contracts.Queries;
using BGame.Services.Games.Platforms.Contracts.DTOs.Query;
using Microsoft.EntityFrameworkCore;

namespace BGame.Persistence.Gamenets.GamenetFacilities.Queries;

public class EfGetGamenetFacilitiesQuery(
    EfDataContext context)
    : GetGamenetFacilitiesQuery
{
    public Task<List<GetGamenetFacilitiesQueryDto>> Execute(
        string gamenetUserId)
    {
        var query = (
            from gamenetFacility in context.Set<GamenetFacility>()
            where gamenetFacility.Gamenet.UserId == gamenetUserId
            join facility in context.Set<Facility>()
                on gamenetFacility.FacilityId equals facility.Id
                into facilityGroup
            from facility in facilityGroup.DefaultIfEmpty()
            select new GetGamenetFacilitiesQueryDto
            {
                Id = gamenetFacility.Id,
                Title = facility?.Title ?? string.Empty,
                IsActive = facility != null
            }
            ).ToListAsync();
        return query;
    }
}