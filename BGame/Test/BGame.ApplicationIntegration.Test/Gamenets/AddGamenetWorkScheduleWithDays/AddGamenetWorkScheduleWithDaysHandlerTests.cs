using BGame.Application.Gamenet.AddGamenetScheduleIWithDays;
using BGame.Application.Gamenet.AddGamenetScheduleIWithDays.Contracts.Commands;
using BGame.Services.Gamenets.GamenetWorkSchedules.Contracts;
using BGame.Services.Gamenets.GamenetWorkSchedules.GamenetDaySchedules.
    Contracts;
using BGame.Services.Gamenets.GamenetWorkSchedules.GamenetDaySchedules.
    Contracts.DTOs.Requests;
using BGame.Services.UnitOfWorks;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;
using FluentAssertions;
using Moq;

namespace BGame.ApplicationIntegration.Test.Gamenets.
    AddGamenetWorkScheduleWithDays;

public class
    AddGamenetWorkScheduleWithDaysHandlerTests : BusinessIntegrationTest
{
    private readonly Mock<UnitOfWork> _unitOfWork;
    private readonly Mock<GamenetWorkScheduleService> _workScheduleService;
    private readonly Mock<GamenetDayScheduleService> _dayScheduleService;

    private readonly AddGamenetWorkScheduleWithDaysCommandHandler _sut;

    public AddGamenetWorkScheduleWithDaysHandlerTests()
    {
        _unitOfWork = new Mock<UnitOfWork>();
        _workScheduleService = new Mock<GamenetWorkScheduleService>();
        _dayScheduleService = new Mock<GamenetDayScheduleService>();

        _sut = new AddGamenetWorkScheduleWithDaysCommandHandler(
            _unitOfWork.Object,
            _workScheduleService.Object,
            _dayScheduleService.Object
        );
    }

    [Fact]
    public async Task
        Handle_should_add_workSchedule_and_days_and_commit_transaction()
    {
        var gamenetId = 10;
        var workScheduleId = 20;
        var command = new AddGamenetWorkScheduleWithDaysCommand
        {
            Weekdays = new List<int> { 1, 2 },
            Start = new DateTime(2026, 1, 1, 9, 0, 0),
            End = new DateTime(2026, 1, 1, 23, 0, 0)
        };
        _unitOfWork.Setup(x => x.Begin()).Returns(Task.CompletedTask);
        _unitOfWork.Setup(x => x.Commit()).Returns(Task.CompletedTask);
        _workScheduleService
            .Setup(x => x.Add(gamenetId))
            .ReturnsAsync(workScheduleId);
        _dayScheduleService
            .Setup(x => x.AddRange(
                It.Is<AddRangeGamenetDaySchedulesDto>(_ =>
                    _.Weekdays.SequenceEqual(command.Weekdays) &&
                    _.Start == command.Start &&
                    _.End == command.End),
                workScheduleId,
                gamenetId))
            .Returns(Task.CompletedTask);

        await _sut.Handle(command, gamenetId);

        _unitOfWork.Verify(x => x.Begin(), Times.Once);
        _workScheduleService.Verify(x => x.Add(gamenetId), Times.Once);
        _dayScheduleService.Verify(x => x.AddRange(
            It.IsAny<AddRangeGamenetDaySchedulesDto>(),
            workScheduleId,
            gamenetId), Times.Once);
        _unitOfWork.Verify(x => x.Commit(), Times.Once);
        _unitOfWork.Verify(x => x.Rollback(), Times.Never);
    }

    [Fact]
    public async Task Handle_should_rollback_when_workSchedule_service_throws()
    {
        var gamenetId = 10;
        var command = new AddGamenetWorkScheduleWithDaysCommand
        {
            Weekdays = new List<int> { 1 },
            Start = DateTime.Now,
            End = DateTime.Now.AddHours(1)
        };
        _unitOfWork.Setup(x => x.Begin()).Returns(Task.CompletedTask);
        _workScheduleService
            .Setup(x => x.Add(gamenetId))
            .ThrowsAsync(new Exception("boom"));

        Func<Task> act = async () =>
            await _sut.Handle(command, gamenetId);

        await act.Should().ThrowAsync<Exception>();
        _unitOfWork.Verify(x => x.Begin(), Times.Once);
        _unitOfWork.Verify(x => x.Rollback(), Times.Once);
        _unitOfWork.Verify(x => x.Commit(), Times.Never);
        _dayScheduleService.Verify(
            x => x.AddRange(It.IsAny<AddRangeGamenetDaySchedulesDto>(),
                It.IsAny<long>(), It.IsAny<long>()),
            Times.Never);
    }
}