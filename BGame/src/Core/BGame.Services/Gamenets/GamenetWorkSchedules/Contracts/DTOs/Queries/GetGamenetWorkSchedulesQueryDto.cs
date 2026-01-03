namespace BGame.Services.Gamenets.GamenetWorkSchedules.Contracts.DTOs.Queries;

public class GetGamenetWorkSchedulesQueryDto
{
    public long Id { get; set; }
    public List<int> WeekDays { get; set; } = [];
    public DateTime Start { get; set; }
    public DateTime End { get; set; }
}