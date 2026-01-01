using BGame.Contracts;

namespace BGame.Services.Gamenets.GamenetWorkSchedules.Contracts;

public interface GamenetWorkScheduleService : IService
{
    Task Delete(long id);
}