namespace BGame.Services.Common.Tools.DateTimes;

public static class DateTimeHelper
{
    public static DateTime TruncateMilliseconds(this DateTime dateTime)
    {
        return new DateTime(dateTime.Ticks - (dateTime.Ticks % TimeSpan.TicksPerSecond), dateTime.Kind);
    }
    public static DateTime ToDateTime(this TimeOnly time)
    {
        return new DateTime(
            year: 1,
            month: 1,
            day: 1,
            hour: time.Hour,
            minute: time.Minute,
            second: time.Second
        );
    }
    public static TimeOnly ToTimeOnly(this DateTime dateTime)
    {
        return new TimeOnly(
            dateTime.Hour,
            dateTime.Minute,
            dateTime.Second
        );
    }
}