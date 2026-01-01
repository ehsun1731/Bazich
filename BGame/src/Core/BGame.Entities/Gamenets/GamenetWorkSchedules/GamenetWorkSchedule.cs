using BGame.Entities.Gamenets.GamenetWorkSchedules.GamenetDaySchedules;

namespace BGame.Entities.Gamenets.GamenetWorkSchedules;

public class GamenetWorkSchedule
{
    public long Id { get; set; }
    public long GamenetId { get; set; }
    public Gamenet Gamenet { get; set; }= default!;
    public HashSet<GamenetDaySchedule> Days { get; set; } = [];

}