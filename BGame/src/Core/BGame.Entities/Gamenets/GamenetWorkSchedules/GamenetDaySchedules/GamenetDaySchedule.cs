using BGame.Entities.Infrastructure.Entities.DateTimes;
using BGame.Entities.Infrastructure.Enums;

namespace BGame.Entities.Gamenets.GamenetWorkSchedules.GamenetDaySchedules;

public class GamenetDaySchedule
{
    public long Id { get; set; }
    public long  GamenetWorkScheduleId{ get; set; }
    public WeekDays WeekDays { get; set; }
    public GamenetWorkSchedule WorkSchedule { get; set; }= default!;
    public TimeRange Day { get; set; }= default!;
}