using BGame.Application.Gamenet.GamenetPlatformsPrices.XXs;
using BGame.Application.Gamenet.GamenetPlatformsPrices.XXs.Contracts;
using BGame.Services.Gamenets.GamenetFacilities.Contracts;
using BGame.Services.Gamenets.GamenetFacilities.Contracts.DTOs.Requests;
using BGame.Services.Gamenets.GamenetPlatformsPrices.Contracts;
using BGame.Services.Gamenets.GamenetPlatformsPrices.Contracts.DTOs.Request;
using BGame.Services.UnitOfWorks;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;
using FluentAssertions;
using Moq;

namespace BGame.ApplicationIntegration.Test.Gamenets.GamenetPlatformsPrices;

public class AddGamenetPlatformPriceWithVipHandlingHandlerTests : BusinessIntegrationTest
{
    private readonly Mock<UnitOfWork> _unitOfWork;
    private readonly Mock<GamenetPlatformsPriceService> _gppService;
    private readonly Mock<GamenetFacilityService> _facilityService;

    private readonly AddGamenetPlatformPriceWithVipHandlingCommandHandler _sut;

    public AddGamenetPlatformPriceWithVipHandlingHandlerTests()
    {
        _unitOfWork = new Mock<UnitOfWork>();
        _gppService = new Mock<GamenetPlatformsPriceService>();
        _facilityService = new Mock<GamenetFacilityService>();

        _sut = new AddGamenetPlatformPriceWithVipHandlingCommandHandler(
            _unitOfWork.Object,
            _gppService.Object,
            _facilityService.Object
        );
    }

    [Fact]
    public async Task
        Handle_should_add_price_and_facility_and_commit_transaction()
    {
        var gamenetId = 10;
        var command = new AddGamenetPlatformPriceWithVipHandlingCommand
        {
            AddGamenetPlatformsPriceDto = new AddGamenetPlatformsPriceDto
            {
                PlatformId = 1,
                Title = "VIP",
                PricePerHour = 100,
                Count = 5,
                IsVip = true
            },
            XDto = new XDto
            {
                IsVip = true
            }
        };
        _unitOfWork.Setup(x => x.Begin()).Returns(Task.CompletedTask);
        _unitOfWork.Setup(x => x.Commit()).Returns(Task.CompletedTask);
        _gppService
            .Setup(x => x.Add(command.AddGamenetPlatformsPriceDto, gamenetId))
            .Returns(Task.CompletedTask);
        _facilityService
            .Setup(x => x.VipFacilityAssignment(command.XDto, gamenetId))
            .Returns(Task.CompletedTask);

        await _sut.Handle(command, gamenetId);

        _unitOfWork.Verify(x => x.Begin(), Times.Once);
        _gppService.Verify(x =>
                x.Add(command.AddGamenetPlatformsPriceDto, gamenetId),
            Times.Once);
        _facilityService.Verify(x =>
                x.VipFacilityAssignment(command.XDto, gamenetId),
            Times.Once);
        _unitOfWork.Verify(x => x.Commit(), Times.Once);
        _unitOfWork.Verify(x => x.Rollback(), Times.Never);
    }

    [Fact]
    public async Task Handle_should_rollback_when_exception_occurs()
    {
        var gamenetId = 10;
        var command = new AddGamenetPlatformPriceWithVipHandlingCommand
        {
            AddGamenetPlatformsPriceDto = new AddGamenetPlatformsPriceDto(),
            XDto = new XDto()
        };
        _unitOfWork.Setup(x => x.Begin()).Returns(Task.CompletedTask);
        _gppService
            .Setup(x =>
                x.Add(It.IsAny<AddGamenetPlatformsPriceDto>(), gamenetId))
            .ThrowsAsync(new Exception("boom"));

        Func<Task> act = async () =>
            await _sut.Handle(command, gamenetId);

        await act.Should().ThrowAsync<Exception>();
        _unitOfWork.Verify(x => x.Begin(), Times.Once);
        _unitOfWork.Verify(x => x.Rollback(), Times.Once);
        _unitOfWork.Verify(x => x.Commit(), Times.Never);
        _facilityService.Verify(x =>
                x.VipFacilityAssignment(It.IsAny<XDto>(), It.IsAny<long>()),
            Times.Never);
    }
}