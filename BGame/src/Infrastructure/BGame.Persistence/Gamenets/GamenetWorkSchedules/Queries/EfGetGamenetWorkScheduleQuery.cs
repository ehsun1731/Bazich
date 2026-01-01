using BGame.Entities.Gamenets.GamenetWorkSchedules;
using BGame.Persistence.DataContext;
using BGame.Services.Common.Tools.DateTimes;
using BGame.Services.Gamenets.GamenetWorkSchedules.Contracts.DTOs.Queries;
using BGame.Services.Gamenets.GamenetWorkSchedules.Contracts.Queries;
using Microsoft.EntityFrameworkCore;

namespace BGame.Persistence.Gamenets.GamenetWorkSchedules.Queries;

public class EfGetGamenetWorkScheduleQuery(
    EfDataContext context
) : GetGamenetWorkScheduleQuery
{
    public Task<GetGamenetWorkScheduleQueryDto?> Execute(long id)
    {
        var query = context.Set<GamenetWorkSchedule>()
            .Where(workSchedule => workSchedule.Id == id)
            .Select(workSchedule => new GetGamenetWorkScheduleQueryDto
            {
                WeekDays = workSchedule.Days.Select(day => (int)day.WeekDays)
                    .ToList(),
                Start = workSchedule.Days.First().Day.Start.ToDateTime(),
                End = workSchedule.Days.First().Day.End.ToDateTime()
            })
            .FirstOrDefaultAsync();
        return query;
    }
}