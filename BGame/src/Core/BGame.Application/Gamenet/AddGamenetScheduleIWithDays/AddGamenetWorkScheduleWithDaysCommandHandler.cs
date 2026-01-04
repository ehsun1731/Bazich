using BGame.Application.Gamenet.AddGamenetScheduleIWithDays.Contracts;
using BGame.Application.Gamenet.AddGamenetScheduleIWithDays.Contracts.Commands;
using BGame.Services.Gamenets.GamenetWorkSchedules.Contracts;
using BGame.Services.Gamenets.GamenetWorkSchedules.GamenetDaySchedules.Contracts;
using BGame.Services.Gamenets.GamenetWorkSchedules.GamenetDaySchedules.Contracts.DTOs.Requests;

namespace BGame.Application.Gamenet.AddGamenetScheduleIWithDays;

public class AddGamenetWorkScheduleWithDaysCommandHandler(
    UnitOfWork unitOfWork,
    GamenetWorkScheduleService gamenetWorkScheduleService,
    GamenetDayScheduleService gamenetDayScheduleService
    ) : AddGamenetWorkScheduleWithDaysHandler
{
    public async Task Handle(AddGamenetWorkScheduleWithDaysCommand command, long gamenetId)
    {
        await unitOfWork.Begin();

        try
        {
         var workScheduleId =  await gamenetWorkScheduleService.Add(gamenetId);

           var addRangeDto = new AddRangeGamenetDaySchedulesDto()
           {
               Weekdays = command.Weekdays,
               Start = command.Start,
               End = command.End,
           };
           await gamenetDayScheduleService.AddRange(
               addRangeDto,
               workScheduleId,
               gamenetId);
           
           await unitOfWork.Commit();
        }
        catch (Exception e)
        {
            await unitOfWork.Rollback();
            throw;
        }
    }
}