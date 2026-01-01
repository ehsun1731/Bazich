using BGame.Entities.Gamenets.GamenetWorkSchedules;
using BGame.Services.Gamenets.GamenetWorkSchedules.Contracts;
using BGame.Services.Gamenets.GamenetWorkSchedules.Exceptions;
using BGame.Services.UnitOfWorks;

namespace BGame.Services.Gamenets.GamenetWorkSchedules;

public class GamenetWorkScheduleAppService(
    UnitOfWork unitOfWork,
    GamenetWorkScheduleRepository repository
    ) : GamenetWorkScheduleService
{
    public async Task Delete(long id)
    {
        var workSchedule = await repository.FindById(id);
        StopIfWorkScheduleNotFound(workSchedule);
        
       repository.Delete(workSchedule!);
       await unitOfWork.Save();
    }

    private void StopIfWorkScheduleNotFound(GamenetWorkSchedule? workSchedule)
        => _ = workSchedule??
           throw new GamenetWorkScheduleNotFoundException();

}