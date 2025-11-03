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
}