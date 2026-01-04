using BGame.Contracts;
using BGame.Entities.Gamenets.GamenetWorkSchedules.GamenetDaySchedules;
using BGame.Entities.Infrastructure.Entities.DateTimes;

namespace BGame.Services.Gamenets.GamenetWorkSchedules.GamenetDaySchedules.Contracts;

public interface GamenetDayScheduleRepository : IRepository
{
    Task AddRange(List<GamenetDaySchedule> daySchedules);

    Task<bool> HasOverlapAsync(long gamenetId, List<int> weekdays, TimeRange newRange);
}