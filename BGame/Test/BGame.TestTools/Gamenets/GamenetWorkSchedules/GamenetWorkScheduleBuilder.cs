using BGame.Entities.Gamenets.GamenetWorkSchedules;

namespace BGame.TestTools.Gamenets.GamenetWorkSchedules;

public class GamenetWorkScheduleBuilder
{
    private readonly GamenetWorkSchedule _gamenetWorkSchedule;

    public GamenetWorkScheduleBuilder()
    {
        _gamenetWorkSchedule = new GamenetWorkSchedule();
    }
    public GamenetWorkScheduleBuilder WithGamenetId(long gamenetId)
    {
        _gamenetWorkSchedule.GamenetId = gamenetId;
        return this;
    }

    public GamenetWorkSchedule Build()
    {
        return _gamenetWorkSchedule;
    }
}