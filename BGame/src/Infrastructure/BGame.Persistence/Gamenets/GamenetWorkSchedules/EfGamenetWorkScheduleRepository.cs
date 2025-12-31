using BGame.Persistence.DataContext;
using BGame.Services.Gamenets.GamenetWorkSchedules.Contracts;

namespace BGame.Persistence.Gamenets.GamenetWorkSchedules;

public class EfGamenetWorkScheduleRepository(
    EfDataContext context
) : GamenetWorkScheduleRepository
{
}