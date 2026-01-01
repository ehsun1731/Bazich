using BGame.Services.Gamenets.GamenetWorkSchedules.Contracts;
using BGame.Services.UnitOfWorks;

namespace BGame.Services.Gamenets.GamenetWorkSchedules;

public class GamenetWorkScheduleAppService(
    UnitOfWork unitOfWork,
    GamenetWorkScheduleRepository repository
    ) : GamenetWorkScheduleService
{
    
}