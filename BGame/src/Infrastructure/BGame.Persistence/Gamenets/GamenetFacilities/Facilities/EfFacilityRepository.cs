using BGame.Entities.Gamenets.GamenetFacilities.Facilities;
using BGame.Persistence.DataContext;
using BGame.Services.Gamenets.GamenetFacilities.Facilities.Contracts;
using Microsoft.EntityFrameworkCore;

namespace BGame.Persistence.Gamenets.GamenetFacilities.Facilities;

public class EfFacilityRepository(EfDataContext context) : FacilityRepository
{
    private readonly DbSet<Facility> _facilities = context.Set<Facility>();

    public async Task<int> FindIdByTitle(string facilitytitle)
        => await _facilities.Where(_ => _.Title.Contains(facilitytitle))
            .Select(_ => _.Id).FirstOrDefaultAsync();
}