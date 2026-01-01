using BGame.Entities.Gamenets.GamenetWorkSchedules.GamenetDaySchedules;
using BGame.Entities.Infrastructure.Entities.DateTimes;
using BGame.Entities.Infrastructure.Enums;

namespace BGame.TestTools.Gamenets.GamenetWorkSchedules.GamenetDaySchedules;

public class GamenetDayScheduleBuilder
{
    private readonly GamenetDaySchedule _gamenetDaySchedule;

    public GamenetDayScheduleBuilder()
    {
        _gamenetDaySchedule = new GamenetDaySchedule()
        {
            WeekDays = WeekDays.Monday,
            Day = new TimeRange()
            {
                Start = TimeOnly.MinValue,
                End = TimeOnly.MaxValue,
            }
        };
    }

    public GamenetDayScheduleBuilder WithWeekDays(WeekDays weekDays)
    {
        _gamenetDaySchedule.WeekDays = weekDays;
        return this;
    }

    public GamenetDayScheduleBuilder WithStartDayRange(TimeOnly timeRange)
    {
        _gamenetDaySchedule.Day.Start = timeRange;
        return this;
    }
    public GamenetDayScheduleBuilder WithEndDayRange(TimeOnly timeRange)
    {
        _gamenetDaySchedule.Day.End = timeRange;
        return this;
    }

    public GamenetDayScheduleBuilder WithWorkScheduleId(long id)
    {
        _gamenetDaySchedule.GamenetWorkScheduleId = id;
        return this;
    }

    public GamenetDaySchedule Build()
    {
        return _gamenetDaySchedule;
    }
}