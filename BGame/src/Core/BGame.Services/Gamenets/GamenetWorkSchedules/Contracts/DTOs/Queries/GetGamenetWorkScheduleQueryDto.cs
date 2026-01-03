using BGame.Entities.Infrastructure.Enums;

namespace BGame.Services.Gamenets.GamenetWorkSchedules.Contracts.DTOs.Queries;

public class GetGamenetWorkScheduleQueryDto
{
    public List<int> WeekDays { get; set; } = [];
    public DateTime Start { get; set; }
    public DateTime End { get; set; }
}