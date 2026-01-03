using BGame.Entities.Gamenets;
using BGame.Entities.Gamenets.GamenetWorkSchedules;
using BGame.Persistence.DataContext;
using BGame.Services.Common.Tools.DateTimes;
using BGame.Services.Gamenets.GamenetWorkSchedules.Contracts.DTOs.Queries;
using BGame.Services.Gamenets.GamenetWorkSchedules.Contracts.Queries;
using Microsoft.EntityFrameworkCore;

namespace BGame.Persistence.Gamenets.GamenetWorkSchedules.Queries;

public class EfGetGamenetWorkSchedulesQuery(
    EfDataContext context
) : GetGamenetWorkSchedulesQuery
{
    public async Task<List<GetGamenetWorkSchedulesQueryDto?>> Execute(long gamenetId)
    {
        var query = await context.Set<Gamenet>()
            .Where(g => g.Id == gamenetId)
            .Select(g => g.GamenetWorkSchedules
                .Select(ws => new GetGamenetWorkSchedulesQueryDto
                {
                    Id = ws.Id,

                    WeekDays = ws.Days
                        .Select(d => (int)d.WeekDays)
                        .ToList(),

                    Start = ws.Days.FirstOrDefault().Day.Start.ToDateTime(),

                    End = ws.Days.FirstOrDefault().Day.End.ToDateTime()
                })
                .ToList()
            )
            .FirstOrDefaultAsync();

        return query?? new List<GetGamenetWorkSchedulesQueryDto?>();

    }
}