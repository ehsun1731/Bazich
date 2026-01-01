using BGame.Entities.Gamenets.GamenetWorkSchedules;
using BGame.Entities.Infrastructure.Enums;
using BGame.Persistence.Gamenets.GamenetWorkSchedules.Queries;
using BGame.Services.Common.Tools.DateTimes;
using BGame.Services.Gamenets.GamenetWorkSchedules.Contracts.Queries;
using BGame.TestTools.Gamenets;
using BGame.TestTools.Gamenets.GamenetWorkSchedules;
using BGame.TestTools.Gamenets.GamenetWorkSchedules.GamenetDaySchedules;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace BGame.Service.Integration.Test.Gamenets.GamenetWorkSchedules.Queries;

public class GetGamenetWorkScheduleQueryTests : BusinessIntegrationTest
{
    private GetGamenetWorkScheduleQuery _sut;

    public GetGamenetWorkScheduleQueryTests()
    {
        _sut = new EfGetGamenetWorkScheduleQuery(SetupContext);
    }

    [Fact]
    public async Task Execute_should_return_gamenetWorkSchedule_properly()
    {
        var gamenet = new GamenetBuilder().Build();
        Save(gamenet);
        var workSchedule = new GamenetWorkScheduleBuilder()
            .WithGamenetId(gamenet.Id)
            .Build();
        Save(workSchedule);
        var daySchedule = new GamenetDayScheduleBuilder()
            .WithWeekDays(WeekDays.Friday)
            .WithWorkScheduleId(workSchedule.Id)
            .Build();
        Save(daySchedule);
        var daySchedule2 = new GamenetDayScheduleBuilder()
            .WithWeekDays(WeekDays.Saturday)
            .WithWorkScheduleId(workSchedule.Id)
            .Build();
        Save(daySchedule2);

        var actual = await _sut.Execute(workSchedule.Id);

        actual!.WeekDays.Should().BeEquivalentTo(new List<int>
        {
            (int)WeekDays.Friday,
            (int)WeekDays.Saturday
        });
        var expectedStart = daySchedule.Day.Start.ToDateTime();
        var expectedEnd = daySchedule.Day.End.ToDateTime();
        actual.Start.Should().Be(expectedStart);
        actual.End.Should().Be(expectedEnd);
    }
}