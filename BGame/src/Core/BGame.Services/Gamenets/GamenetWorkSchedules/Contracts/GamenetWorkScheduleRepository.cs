using BGame.Contracts;
using BGame.Entities.Gamenets.GamenetWorkSchedules;

namespace BGame.Services.Gamenets.GamenetWorkSchedules.Contracts;

public interface GamenetWorkScheduleRepository : IRepository
{
    Task<GamenetWorkSchedule?> FindById(long id);
    void Delete(GamenetWorkSchedule workSchedule);
    void Add(GamenetWorkSchedule gamenetSchedule);
    Task<bool> IdExists(long id);
}