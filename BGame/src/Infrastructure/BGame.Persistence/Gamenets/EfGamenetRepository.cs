using BGame.Entities.Gamenets;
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

}