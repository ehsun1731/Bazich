namespace BGame.Entities.Infrastructure.Entities.DateTimes;

public class TimeRange : ValueObject
{
    public TimeOnly Start { get; set; } 
    public TimeOnly End { get; set; } 
    
    public TimeRange() {}

    public TimeRange(TimeOnly start, TimeOnly end)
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