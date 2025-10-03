namespace BGame.Entities.Infrastructure.Entities.DateTimes;

public class DateRange : ValueObject
{
    public DateTime Start { get; set; }
    public DateTime End { get; set; }

    public DateRange() {}

    public DateRange(DateTime start, DateTime end)
    {
        Start = start;
        End = end;
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Start;
        yield return End;
    }
}