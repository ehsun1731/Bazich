using BGame.Services.Common.Interfaces.DateTimes;

namespace BGame.Infrastructure.DateTimes.Services;

public class DateTimeAppService : DateTimeService
{
    public DateTime Now() => DateTime.UtcNow;

    public DateTime Today => DateTime.UtcNow;

    public DateTime ToLocal(DateTime time)
    {
        var iranTimeZone = TimeZoneInfo.GetSystemTimeZones()
            .First(_ => _.StandardName.Contains("Iran")
                        || _.StandardName.Contains("Tehran")
                        || _.Id.Contains("Iran")
                        || _.Id.Contains("Tehran"));
        return TimeZoneInfo.ConvertTimeFromUtc(time, iranTimeZone);
    }
}