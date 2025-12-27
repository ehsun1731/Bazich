using BGame.Entities.Gamenets.GamenetFacilities;
using BGame.Entities.Users;
using BGame.Persistence.DataContext;
using BGame.Services.Gamenets.GamenetFacilities.Contracts;
using Microsoft.EntityFrameworkCore;

namespace BGame.Persistence.Gamenets.GamenetFacilities;

public class EfGamenetFacilityRepository (
    EfDataContext context) 
    : GamenetFacilityRepository
{
    private readonly DbSet<GamenetFacility> _gamenetFacilities= context.Set<GamenetFacility>();
    public async Task Add(GamenetFacility gamenetFacility)
    => await _gamenetFacilities.AddAsync(gamenetFacility);

    public async Task<bool> VipFacilityExists(
        int vipFacilityId,
        long gamenetId)
        => await _gamenetFacilities
            .Where(g =>
                g.GamenetId == gamenetId)
            .AnyAsync(_ => _.FacilityId == vipFacilityId);
    
}