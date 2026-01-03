using BGame.Entities.Infrastructure.Enums;
using BGame.Persistence.Gamenets.GamenetWorkSchedules.Queries;
using BGame.Services.Common.Tools.DateTimes;
using BGame.Services.Gamenets.GamenetWorkSchedules.Contracts.DTOs.Queries;
using BGame.Services.Gamenets.GamenetWorkSchedules.Contracts.Queries;
using BGame.TestTools.Gamenets;
using BGame.TestTools.Gamenets.GamenetWorkSchedules;
using BGame.TestTools.Gamenets.GamenetWorkSchedules.GamenetDaySchedules;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;
using FluentAssertions;

namespace
    BGame.Service.Integration.Test.Gamenets.GamenetWorkSchedules.
    GamenetDaySchedules.Queries;

public class GetGamenetWorkSchedulesQueryTests : BusinessIntegrationTest
{
    private readonly GetGamenetWorkSchedulesQuery _sut;

    public GetGamenetWorkSchedulesQueryTests()
    {
        _sut = new EfGetGamenetWorkSchedulesQuery(SetupContext);
    }

    [Fact]
    public async Task Execute_should_return_gamenet_work_schedules_properly()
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
        var workSchedule2 = new GamenetWorkScheduleBuilder()
            .WithGamenetId(gamenet.Id)
            .Build();
        Save(workSchedule2);
        var daySchedule3 = new GamenetDayScheduleBuilder()
            .WithWeekDays(WeekDays.Friday)
            .WithWorkScheduleId(workSchedule2.Id)
            .Build();
        Save(daySchedule3);

        var actual = await _sut.Execute(gamenet.Id);

        actual.Should().NotBeNull();
        actual!.Should().HaveCount(2);
        var first = actual.First(x => x!.Id == workSchedule.Id);
        var second = actual.First(x => x!.Id == workSchedule2.Id);
        first!.WeekDays.Should().BeEquivalentTo(new[]
        {
            (int)WeekDays.Friday,
            (int)WeekDays.Saturday
        });
        second!.WeekDays.Should().BeEquivalentTo(new[]
        {
            (int)WeekDays.Friday
        });
        var expectedFirstStart = daySchedule.Day.Start.ToDateTime();
        var expectedFirstEnd = daySchedule.Day.End.ToDateTime();
        first.Start.Should().Be(expectedFirstStart);
        first.End.Should().Be(expectedFirstEnd);
        var expectedSecondStart = daySchedule3.Day.Start.ToDateTime();
        var expectedSecondEnd = daySchedule3.Day.End.ToDateTime();
        second.Start.Should().Be(expectedSecondStart);
        second.End.Should().Be(expectedSecondEnd);
    }
    [Theory]
    [InlineData(-1)]
    public async Task
        Execute_should_return_empty_list_with_GetGamenetPlatformsCountQueryDto_type_properly(long workScheduleId)
    {
        Assert.Empty(
            Assert.IsType<List<GetGamenetWorkSchedulesQueryDto>>(
                await _sut.Execute(workScheduleId)));
    }
}