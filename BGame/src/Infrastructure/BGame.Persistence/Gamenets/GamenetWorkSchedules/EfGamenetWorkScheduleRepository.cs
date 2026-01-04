using BGame.Entities.Gamenets.GamenetWorkSchedules;
using BGame.Persistence.DataContext;
using BGame.Services.Gamenets.GamenetWorkSchedules.Contracts;
using Microsoft.EntityFrameworkCore;

namespace BGame.Persistence.Gamenets.GamenetWorkSchedules;

public class EfGamenetWorkScheduleRepository(
    EfDataContext context
) : GamenetWorkScheduleRepository
{
    private readonly DbSet<GamenetWorkSchedule> _workSchedules = context.Set<GamenetWorkSchedule>();
    public async Task<GamenetWorkSchedule?> FindById(long id)
    => await _workSchedules.FirstOrDefaultAsync(x => x.Id == id);

    public void Delete(GamenetWorkSchedule workSchedule)
    => _workSchedules.Remove(workSchedule);

    public void Add(GamenetWorkSchedule gamenetSchedule)
    => _workSchedules.Add(gamenetSchedule);

    public Task<bool> IdExists(long id)
    => _workSchedules.AnyAsync(x => x.Id == id);
}