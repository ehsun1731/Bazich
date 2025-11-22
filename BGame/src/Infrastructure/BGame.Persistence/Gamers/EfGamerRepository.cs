using BGame.Entities.Gamers;
using BGame.Persistence.DataContext;
using BGame.Services.Gamers.Contracts;
using Microsoft.EntityFrameworkCore;

namespace BGame.Persistence.Gamers;

public class EfGamerRepository (
    EfDataContext context)
    : GamerRepository
{
    private readonly DbSet<Gamer> _gamers = context.Set<Gamer>();

    public void Add(Gamer gamer)
        => _gamers.Add(gamer);

    public async Task<Gamer?> FindByUserId(string userId)
        => await _gamers.FirstOrDefaultAsync(gamer => gamer.UserId == userId);

    public async Task<bool> ExistsById(long gamerId)
    => await _gamers.AnyAsync(gamer => gamer.Id == gamerId);
}