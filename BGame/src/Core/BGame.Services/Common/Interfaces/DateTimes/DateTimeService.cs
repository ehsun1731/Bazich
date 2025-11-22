using BGame.Contracts;

namespace BGame.Services.Common.Interfaces.DateTimes;

public interface DateTimeService : IService
{
    DateTime Now();
    DateTime Today { get; }
    DateTime ToLocal(DateTime time);
}