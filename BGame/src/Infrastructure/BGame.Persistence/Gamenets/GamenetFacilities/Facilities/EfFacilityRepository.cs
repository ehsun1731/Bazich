using BGame.Entities.Gamenets.GamenetFacilities.Facilities;
using BGame.Persistence.DataContext;
using BGame.Services.Gamenets.GamenetFacilities.Facilities.Contracts;
using Microsoft.EntityFrameworkCore;

namespace BGame.Persistence.Gamenets.GamenetFacilities.Facilities;

public class EfFacilityRepository(EfDataContext context) : FacilityRepository
{
    private readonly DbSet<Facility> _facilities = context.Set<Facility>();

    public async Task<int> FindIdByTitle(string facilityTitle)
        => await _facilities.Where(_ => _.Title.Contains(facilityTitle))
            .Select(_ => _.Id).FirstOrDefaultAsync();

    public async Task<bool> AllIdsExists(List<int> facilityIds)
        => _ = await _facilities.Where( g =>
            facilityIds.Contains(g.Id)).CountAsync() == facilityIds.Count();

   
}