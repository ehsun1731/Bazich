using BGame.Persistence.DataContext;
using BGame.Services.Gamenets.GamenetWorkSchedules.GamenetDaySchedules.
    Contracts;

namespace BGame.Persistence.Gamenets.GamenetWorkSchedules.GamenetDaySchedules;

public class EfGamenetDayScheduleRepository(
    EfDataContext context
) : GamenetDayScheduleRepository
{
}