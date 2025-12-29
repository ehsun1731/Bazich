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

    public void Add(GamenetFacility gamenetFacility)
        => _gamenetFacilities.AddAsync(gamenetFacility);

    public async Task<bool> UsedByGamenet(
        int vipFacilityId,
        long gamenetId)
        => await _gamenetFacilities.AnyAsync(_ =>
            _.GamenetId == gamenetId &&
            _.FacilityId == vipFacilityId);

}