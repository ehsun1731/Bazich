using BGame.Entities.Infrastructure.Entities;
using BGame.Entities.Infrastructure.Entities.DateTimes;

namespace BGame.Entities.Users.RecoveryOpportunities;

public class RecoveryOpportunity
{
    public long Id { get; set; }
    public string UserId { get; set; } = default!;
    public User User { get; set; } = default!;
    public DateRange Validity { get; set; } = default!;
}