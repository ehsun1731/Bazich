using BGame.Entities.Gamenets.GamenetWorkSchedules.GamenetDaySchedules;
using BGame.Entities.Infrastructure.Entities.DateTimes;
using BGame.Persistence.DataContext;
using BGame.Services.Gamenets.GamenetWorkSchedules.GamenetDaySchedules.
    Contracts;
using Microsoft.EntityFrameworkCore;

namespace BGame.Persistence.Gamenets.GamenetWorkSchedules.GamenetDaySchedules;

public class EfGamenetDayScheduleRepository(
    EfDataContext context
) : GamenetDayScheduleRepository
{
    private DbSet<GamenetDaySchedule> _days = context.Set<GamenetDaySchedule>();
    public Task AddRange(List<GamenetDaySchedule> daySchedules)
    => context.AddRangeAsync(daySchedules);

    public async Task<bool> HasOverlapAsync(long gamenetId, List<int> weekdays, TimeRange newRange)
    => await _days
        .Where(d => d.WorkSchedule.GamenetId == gamenetId &&
                    weekdays.Contains((int)d.WeekDays) &&
                    d.Day.Start < newRange.End &&
                    newRange.Start < d.Day.End)
        .AnyAsync();
}