using BGame.Services.Gamenets.GamenetWorkSchedules.GamenetDaySchedules.Contracts;
using BGame.Services.UnitOfWorks;

namespace BGame.Services.Gamenets.GamenetWorkSchedules.GamenetDaySchedules;

public class GamenetDayScheduleAppService(
    UnitOfWork unitOfWork,
    GamenetDayScheduleRepository repository
    ) : GamenetDayScheduleService
{
    
}