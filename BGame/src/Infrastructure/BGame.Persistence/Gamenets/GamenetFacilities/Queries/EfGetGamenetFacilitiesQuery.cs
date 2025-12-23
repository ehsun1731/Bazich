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
            from facility in context.Set<Facility>()
            join gamenetFacility in context.Set<GamenetFacility>()
                on facility.Id equals gamenetFacility.FacilityId
                into gamenetFacilities
            from gamenetFacility in gamenetFacilities.DefaultIfEmpty()
            where gamenetFacility == null || gamenetFacility.Gamenet.UserId == gamenetUserId
            select new GetGamenetFacilitiesQueryDto
            {
                Id = facility.Id,
                Title = facility.Title,
                IsActive = gamenetFacility != null ? true : false,
            }
        ).ToListAsync();
        return query;
    }
}