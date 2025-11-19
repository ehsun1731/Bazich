using BGame.Services.DateTimes.Contracts;

namespace BGame.Services.DateTimes;

public class DateTimeAppService : DateTimeService
{
    public DateTime UtcNow()
    => DateTime.UtcNow;
}