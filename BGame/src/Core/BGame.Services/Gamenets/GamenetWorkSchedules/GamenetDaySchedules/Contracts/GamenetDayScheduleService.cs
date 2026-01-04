using BGame.Contracts;
using BGame.Services.Gamenets.GamenetWorkSchedules.GamenetDaySchedules.Contracts.DTOs.Requests;

namespace BGame.Services.Gamenets.GamenetWorkSchedules.GamenetDaySchedules.Contracts;

public interface GamenetDayScheduleService : IService
{
    Task AddRange(
        AddRangeGamenetDaySchedulesDto dto,
        long workScheduleId,
        long gamenetDayId);
}