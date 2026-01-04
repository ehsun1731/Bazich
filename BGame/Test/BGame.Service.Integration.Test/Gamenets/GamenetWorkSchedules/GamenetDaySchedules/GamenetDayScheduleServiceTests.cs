using System.ComponentModel.DataAnnotations;
using BGame.Entities.Gamenets.GamenetWorkSchedules;
using BGame.Entities.Gamenets.GamenetWorkSchedules.GamenetDaySchedules;
using BGame.Entities.Infrastructure.Entities.DateTimes;
using BGame.Entities.Infrastructure.Enums;
using BGame.Services.Common.Tools.DateTimes;
using BGame.Services.Gamenets.Exceptions;
using BGame.Services.Gamenets.GamenetWorkSchedules.Exceptions;
using BGame.Services.Gamenets.GamenetWorkSchedules.GamenetDaySchedules.
    Contracts;
using BGame.Services.Gamenets.GamenetWorkSchedules.GamenetDaySchedules.
    Contracts.DTOs.Requests;
using BGame.Services.Gamenets.GamenetWorkSchedules.GamenetDaySchedules.Exceptions;
using BGame.TestTools.Gamenets;
using BGame.TestTools.Gamenets.GamenetWorkSchedules;
using BGame.TestTools.Gamenets.GamenetWorkSchedules.GamenetDaySchedules;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace BGame.Service.Integration.Test.Gamenets.GamenetWorkSchedules.
    GamenetDaySchedules;

public class GamenetDayScheduleServiceTests : BusinessIntegrationTest
{
    private readonly GamenetDayScheduleService _sut;

    public GamenetDayScheduleServiceTests()
    {
        _sut = GamenetDayScheduleServiceFactory.Generate(SetupContext);
    }

    [Fact]
    public async Task AddRange_should_add_range_gamenetDaySchedules_properly()
    {
        var gamenet = new GamenetBuilder().Build();
        Save(gamenet);
        var workSchedule = new GamenetWorkScheduleBuilder()
            .WithGamenetId(gamenet.Id)
            .Build();
        Save(workSchedule);
        var dto = new AddRangeGamenetDaySchedulesDto()
        {
            Weekdays = new List<int> { 1, 2, },
            Start = new DateTime(2026, 1, 1, 9, 0, 0),
            End = new DateTime(2026, 1, 1, 23, 0, 0)
        };

        await _sut.AddRange(dto, workSchedule.Id, gamenet.Id);

        var actual = ReadContext.Set<GamenetWorkSchedule>()
            .Include(_ => _.Days)
            .FirstOrDefault(_ => _.Id == workSchedule.Id);
        actual!.Days.Should().HaveCount(dto.Weekdays.Count);
        foreach (var weekday in dto.Weekdays)
        {
            actual.Days.Should().Contain(day =>
                day.WeekDays == (WeekDays)weekday &&
                day.Day.Start == dto.Start.ToTimeOnly() &&
                day.Day.End == dto.End.ToTimeOnly()
            );
        }
    }

    [Fact]
    public async Task
        AddRange_should_throw_GamenetWorkScheduleNotFoundException_when_workSchedule_not_found()
    {
        var gamenet = new GamenetBuilder().Build();
        Save(gamenet);
        var workScheduleId = -1;
        var dto = new AddRangeGamenetDaySchedulesDto();

        var result = async () =>
            await _sut.AddRange(dto, workScheduleId, gamenet.Id);

        await result.Should()
            .ThrowExactlyAsync<GamenetWorkScheduleNotFoundException>();
    }

    [Fact]
    public async Task
        AddRange_should_throw_GamenetNotFoundException_when_gamenet_not_found()
    {
        var gamenetId = -1;
        var workScheduleId = -1;
        var dto = new AddRangeGamenetDaySchedulesDto();

        var result = async () =>
            await _sut.AddRange(dto, workScheduleId, gamenetId);

        await result.Should().ThrowExactlyAsync<GamenetNotFoundException>();
    }

    [Fact]
    public void AddRange_should_fail_when_weekdays_are_invalid()
    {
        var dto = new AddRangeGamenetDaySchedulesDto
        {
            Weekdays = new List<int> { 0, 8 }, 
            Start = DateTime.Now,
            End = DateTime.Now.AddHours(1)
        };
        var validationContext = new ValidationContext(dto);
        var validationResults = new List<ValidationResult>();

        var isValid = Validator.TryValidateObject(
            dto,
            validationContext,
            validationResults,
            validateAllProperties: true);

        isValid.Should().BeFalse();
        validationResults.Should().ContainSingle();

    }

    [Fact]
    public async Task
        AddRange_should_throw_StartIsBiggerThanEndException_when_start_is_after_end()
    {

        var gamenet = new GamenetBuilder().Build();
        Save(gamenet);
        var workSchedule = new GamenetWorkScheduleBuilder()
            .WithGamenetId(gamenet.Id)
            .Build();
        Save(workSchedule);
        var dto = new AddRangeGamenetDaySchedulesDto
        {
            Weekdays = new List<int> { 1, 2 },
            Start = new DateTime(2026, 1, 1, 23, 0, 0),
            End = new DateTime(2026, 1, 1, 9, 0, 0)
        };

        var result = async () => await _sut.AddRange(dto, workSchedule.Id, gamenet.Id);

        await result.Should()
            .ThrowExactlyAsync<StartIsBiggerThanEndException>();
    }
     [Fact]
    public async Task AddRange_should_throw_DayScheduleOverlapException_when_new_shift_overlaps_existing_shift()
    {
        var gamenet = new GamenetBuilder().Build();
        Save(gamenet);
        var workSchedule = new GamenetWorkScheduleBuilder()
            .WithGamenetId(gamenet.Id)
            .Build();
        Save(workSchedule);
        var existingShift = new GamenetDaySchedule
        {
            GamenetWorkScheduleId = workSchedule.Id,
            WeekDays = WeekDays.Monday,
            Day = new TimeRange(
                new DateTime(2026, 1, 1, 9, 0, 0).ToTimeOnly(),
                new DateTime(2026, 1, 1, 12, 0, 0).ToTimeOnly())
        };
        Save(existingShift);
        var dto = new AddRangeGamenetDaySchedulesDto
        {
            Weekdays = new List<int> { 3 },
            Start = new DateTime(2026, 1, 1, 11, 0, 0),
            End = new DateTime(2026, 1, 1, 13, 0, 0)
        };

        var result = async () => await _sut.AddRange(dto, workSchedule.Id, gamenet.Id);

        await result.Should().ThrowExactlyAsync<DayScheduleOverlapException>();
    }

    [Fact]
    public async Task AddRange_should_throw_DayScheduleOverlapException_when_new_shift_starts_before_and_ends_after_existing_shift()
    {
        var gamenet = new GamenetBuilder().Build();
        Save(gamenet);
        var workSchedule = new GamenetWorkScheduleBuilder()
            .WithGamenetId(gamenet.Id)
            .Build();
        Save(workSchedule);
        var existingShift = new GamenetDaySchedule
        {
            GamenetWorkScheduleId = workSchedule.Id,
            WeekDays = WeekDays.Monday,
            Day = new TimeRange(
                new DateTime(2026, 1, 1, 10, 0, 0).ToTimeOnly(),
                new DateTime(2026, 1, 1, 12, 0, 0).ToTimeOnly())
        };
        Save(existingShift);
        var dto = new AddRangeGamenetDaySchedulesDto
        {
            Weekdays = new List<int> { 3 },
            Start = new DateTime(2026, 1, 1, 9, 0, 0),
            End = new DateTime(2026, 1, 1, 13, 0, 0)
        };

        var result= async () => await _sut.AddRange(dto, workSchedule.Id, gamenet.Id);

        await result.Should().ThrowExactlyAsync<DayScheduleOverlapException>();
    }

    [Fact]
    public async Task AddRange_should_throw_DayScheduleOverlapException_when_new_shift_inside_existing_shift()
    {
        var gamenet = new GamenetBuilder().Build();
        Save(gamenet);
        var workSchedule = new GamenetWorkScheduleBuilder()
            .WithGamenetId(gamenet.Id)
            .Build();
        Save(workSchedule);
        var existingShift = new GamenetDaySchedule
        {
            GamenetWorkScheduleId = workSchedule.Id,
            WeekDays = WeekDays.Monday,
            Day = new TimeRange(
                new DateTime(2026, 1, 1, 9, 0, 0).ToTimeOnly(),
                new DateTime(2026, 1, 1, 17, 0, 0).ToTimeOnly())
        };
        Save(existingShift);
        var dto = new AddRangeGamenetDaySchedulesDto
        {
            Weekdays = new List<int> { 3 },
            Start = new DateTime(2026, 1, 1, 10, 0, 0),
            End = new DateTime(2026, 1, 1, 12, 0, 0)
        };

        var result = async () => await _sut.AddRange(dto, workSchedule.Id, gamenet.Id);

        await result.Should().ThrowExactlyAsync<DayScheduleOverlapException>();
    }

    [Fact]
    public async Task AddRange_should_not_throw_when_new_shift_is_adjacent_to_existing_shift()
    {
        var gamenet = new GamenetBuilder().Build();
        Save(gamenet);
        var workSchedule = new GamenetWorkScheduleBuilder()
            .WithGamenetId(gamenet.Id)
            .Build();
        Save(workSchedule);
        var existingShift = new GamenetDaySchedule
        {
            GamenetWorkScheduleId = workSchedule.Id,
            WeekDays = WeekDays.Monday,
            Day = new TimeRange(
                new DateTime(2026, 1, 1, 9, 0, 0).ToTimeOnly(),
                new DateTime(2026, 1, 1, 12, 0, 0).ToTimeOnly())
        };
        Save(existingShift);
        var dto = new AddRangeGamenetDaySchedulesDto
        {
            Weekdays = new List<int> { 1 },
            Start = new DateTime(2026, 1, 1, 12, 0, 0),
            End = new DateTime(2026, 1, 1, 14, 0, 0)
        };

        var result = async () => await _sut.AddRange(dto, workSchedule.Id, gamenet.Id);

        await result.Should().NotThrowAsync();
    }
}