using BGame.Entities.Gamenets.GamenetWorkSchedules;
using BGame.Services.Gamenets.Contracts;
using BGame.Services.Gamenets.Exceptions;
using BGame.Services.Gamenets.GamenetWorkSchedules.Contracts;
using BGame.Services.Gamenets.GamenetWorkSchedules.Exceptions;
using BGame.Services.UnitOfWorks;

namespace BGame.Services.Gamenets.GamenetWorkSchedules;

public class GamenetWorkScheduleAppService(
    UnitOfWork unitOfWork,
    GamenetWorkScheduleRepository repository,
        GamenetRepository gamenetRepository
    ) : GamenetWorkScheduleService
{
    public async Task Delete(long id)
    {
        var workSchedule = await repository.FindById(id);
        StopIfWorkScheduleNotFound(workSchedule);
        
       repository.Delete(workSchedule!);
       await unitOfWork.Save();
    }

    public async Task<long> Add(long gamenetId)
    {
       await StopIfGamenetIdNotExists(gamenetId);

       var gamenetSchedule = new GamenetWorkSchedule()
       {
           GamenetId = gamenetId,
       };
       
       repository.Add(gamenetSchedule);
       await unitOfWork.Save();
       return gamenetSchedule.Id;
    }
    private async Task StopIfGamenetIdNotExists(long gamenetId)
        => _ = !await gamenetRepository.IdExists(gamenetId)
            ? throw new GamenetNotFoundException()
            : true;

    private void StopIfWorkScheduleNotFound(GamenetWorkSchedule? workSchedule)
        => _ = workSchedule??
           throw new GamenetWorkScheduleNotFoundException();

}