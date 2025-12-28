using BGame.Entities.Gamenets;
using BGame.Entities.Gamenets.GamenetFacilities;
using BGame.Entities.Users;
using BGame.Persistence.DataContext;
using BGame.Services.Gamenets.Contracts;
using Microsoft.EntityFrameworkCore;

namespace BGame.Persistence.Gamenets;

public class EfGamenetRepository(
    EfDataContext context) : GamenetRepository
{
    private readonly DbSet<Gamenet> _gamenets = context.Set<Gamenet>();

    public  void Add(Gamenet gamenet)
        => _gamenets.Add(gamenet);

    public Task<bool> LicenceExists(string licence)
        => _gamenets.AnyAsync(gamenet =>
            !gamenet.IsDeleted && 
            gamenet.Licence == licence);

    public async Task<Gamenet?> FindByUserId(string userId)
    => await _gamenets.FirstOrDefaultAsync(_ =>
        _.UserId == userId && !_.IsDeleted);

    public async Task<Gamenet?> FindWithFacilitiesById(
        long id)
        => await _gamenets
            .Include(_ => _.Facilities)
            .FirstOrDefaultAsync(gamenet => gamenet.Id == id);

    public async Task<bool> VipPlatformsPriceExists(long id)
        => await _gamenets.AnyAsync(_ =>
            _.Id == id &&
            _.Platforms.Any(_ =>
                _.PlatformsPrices.Any(_ =>
                    _.IsVip)));

    public async Task<Gamenet?> FindWithPlatformsWithPlatformPricesById(long gamenetId)
        => await _gamenets
            .Include(gamenet => gamenet.Platforms)
            .ThenInclude(p => p.PlatformsPrices) 
            .FirstOrDefaultAsync(gamenet => gamenet.Id == gamenetId);
}