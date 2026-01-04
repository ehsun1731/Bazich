using BGame.Entities.Gamenets.GamenetWorkSchedules.GamenetDaySchedules;
using BGame.Entities.Infrastructure.Entities.DateTimes;
using BGame.Entities.Infrastructure.Enums;
using BGame.Services.Common.Tools.DateTimes;
using BGame.Services.Gamenets.Contracts;
using BGame.Services.Gamenets.Exceptions;
using BGame.Services.Gamenets.GamenetWorkSchedules.Contracts;
using BGame.Services.Gamenets.GamenetWorkSchedules.Exceptions;
using BGame.Services.Gamenets.GamenetWorkSchedules.GamenetDaySchedules.
    Contracts;
using BGame.Services.Gamenets.GamenetWorkSchedules.GamenetDaySchedules.
    Contracts.DTOs.Requests;
using BGame.Services.Gamenets.GamenetWorkSchedules.GamenetDaySchedules.
    Exceptions;
using BGame.Services.UnitOfWorks;
using Microsoft.VisualBasic;

namespace BGame.Services.Gamenets.GamenetWorkSchedules.GamenetDaySchedules;

public class GamenetDayScheduleAppService(
    UnitOfWork unitOfWork,
    GamenetDayScheduleRepository repository,
    GamenetWorkScheduleRepository gamenetWorkScheduleRepository,
    GamenetRepository gamenetRepository
) : GamenetDayScheduleService
{
    public async Task AddRange(
        AddRangeGamenetDaySchedulesDto dto,
        long workScheduleId,
        long gamenetId)
    {
        await StopIfGamenetNotFound(gamenetId);
        await StopIfWorkScheduleIdNotExists(workScheduleId);
        StopIfStartIsBiggerThanEnd(dto.Start, dto.End);
        var newRange = new TimeRange(
            dto.Start.ToTimeOnly(),
            dto.End.ToTimeOnly());
        await StopIfGamenetDayScheduleOverlaps(dto.Weekdays, newRange, gamenetId);

        var daySchedules = dto.Weekdays.Select(weekday =>
            new GamenetDaySchedule
            {
                GamenetWorkScheduleId = workScheduleId,
                WeekDays = (WeekDays)weekday,
                Day = new TimeRange(
                    dto.Start.ToTimeOnly(),
                    dto.End.ToTimeOnly()) 
            }).ToList();

        await repository.AddRange(daySchedules);
        await unitOfWork.Save();
    }
    private async Task StopIfGamenetNotFound(long gamenetId)
        => _ = !await gamenetRepository.IdExists(gamenetId)
            ? throw new GamenetNotFoundException()
            : true;
    private async Task StopIfGamenetDayScheduleOverlaps(
        List<int> weekdays,
        TimeRange newRange,
        long gamenetId)
    => _ = await repository.HasOverlapAsync(gamenetId, weekdays, newRange)
        ? throw new DayScheduleOverlapException()
        : true;
    

    private void StopIfStartIsBiggerThanEnd(DateTime start, DateTime end)
        => _ = !(start < end)
            ? throw new StartIsBiggerThanEndException()
            : true;


    private async Task StopIfWorkScheduleIdNotExists(long workScheduleId)
        => _ = !await gamenetWorkScheduleRepository.IdExists(workScheduleId)
            ? throw new GamenetWorkScheduleNotFoundException()
            : true;
}