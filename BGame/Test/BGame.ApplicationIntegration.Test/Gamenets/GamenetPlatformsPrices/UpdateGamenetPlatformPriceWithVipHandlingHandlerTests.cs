using BGame.Application.Gamenet.GamenetPlatformsPrices.UpdateGamenetPlatformPriceWithVipHandling;
using BGame.Application.Gamenet.GamenetPlatformsPrices.UpdateGamenetPlatformPriceWithVipHandling.Contracts.Commands;
using BGame.Services.Gamenets.GamenetFacilities.Contracts;
using BGame.Services.Gamenets.GamenetFacilities.Contracts.DTOs.Requests;
using BGame.Services.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices.Contracts;
using BGame.Services.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices.Contracts.DTOs.Request;
using BGame.Services.UnitOfWorks;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;
using FluentAssertions;
using Moq;

namespace BGame.ApplicationIntegration.Test.Gamenets.GamenetPlatformsPrices;

public class UpdateGamenetPlatformPriceWithVipHandlingHandlerTests : BusinessIntegrationTest
{
    private readonly Mock<UnitOfWork> _unitOfWork;
    private readonly Mock<GamenetPlatformsPriceService> _gppService;
    private readonly Mock<GamenetFacilityService> _facilityService;

    private readonly UpdateGamenetPlatformPriceWithVipHandlingCommandHandler _sut;

    public UpdateGamenetPlatformPriceWithVipHandlingHandlerTests()
    {
        _unitOfWork = new Mock<UnitOfWork>();
        _gppService = new Mock<GamenetPlatformsPriceService>();
        _facilityService = new Mock<GamenetFacilityService>();

        _sut = new UpdateGamenetPlatformPriceWithVipHandlingCommandHandler(
            _unitOfWork.Object,
            _gppService.Object,
            _facilityService.Object
        );
    }

    [Fact]
    public async Task
        Handle_should_update_price_and_facility_and_commit_transaction()
    {
        var gamenetId = 10;
        var priceId = 20;
    
        var command = new UpdateGamenetPlatformPriceWithVipHandlingCommand
        {
            PlatformsPriceDto = new UpdateGamenetPlatformPriceCommand
            {
                Title = "VIP Updated",
                PricePerHour = 150,
                Count = 3,
                IsVip = true
            },
            FacilityDto = new UpdateVipFacilityAssignmentCommand
            {
                IsVip = true
            }
        };
    
        _unitOfWork.Setup(x => x.Begin()).Returns(Task.CompletedTask);
        _unitOfWork.Setup(x => x.Commit()).Returns(Task.CompletedTask);
    
        _gppService
            .Setup(x => x.Update(
                It.Is<UpdateGamenetPlatformPriceDto>(_ =>
                    _.Title == command.PlatformsPriceDto.Title &&
                    _.PricePerHour == command.PlatformsPriceDto.PricePerHour &&
                    _.Count == command.PlatformsPriceDto.Count &&
                    _.IsVip == command.PlatformsPriceDto.IsVip),
                gamenetId,
                priceId))
            .Returns(Task.CompletedTask);
    
        _facilityService
            .Setup(x => x.VipFacilityAssignment(
                It.Is<VipFacilityAssignmentDto>(_ =>
                    _.IsVip == command.FacilityDto.IsVip),
                gamenetId))
            .Returns(Task.CompletedTask);
    
        await _sut.Handle(command, gamenetId, priceId);
    
        _unitOfWork.Verify(x => x.Begin(), Times.Once);
    
        _gppService.Verify(x =>
            x.Update(It.Is<UpdateGamenetPlatformPriceDto>(_ =>
                    _.Title == command.PlatformsPriceDto.Title &&
                    _.PricePerHour == command.PlatformsPriceDto.PricePerHour &&
                    _.Count == command.PlatformsPriceDto.Count &&
                    _.IsVip == command.PlatformsPriceDto.IsVip),
                gamenetId,
                priceId),
            Times.Once);
    
        _facilityService.Verify(x =>
            x.VipFacilityAssignment(It.Is<VipFacilityAssignmentDto>(_ =>
                _.IsVip == command.FacilityDto.IsVip), gamenetId),
            Times.Once);
    
        _unitOfWork.Verify(x => x.Commit(), Times.Once);
        _unitOfWork.Verify(x => x.Rollback(), Times.Never);
    }

    [Fact]
    public async Task
        Handle_should_rollback_when_exception_occurs()
    {
        var gamenetId = 10;
        var priceId = 20;
    
        var command = new UpdateGamenetPlatformPriceWithVipHandlingCommand
        {
            PlatformsPriceDto = new UpdateGamenetPlatformPriceCommand(),
            FacilityDto = new UpdateVipFacilityAssignmentCommand()
        };
    
        _unitOfWork.Setup(x => x.Begin()).Returns(Task.CompletedTask);
    
        _gppService
            .Setup(x => x.Update(It.IsAny<UpdateGamenetPlatformPriceDto>(),gamenetId, priceId))
            .ThrowsAsync(new Exception("boom"));
    
        Func<Task> act = async () =>
            await _sut.Handle(command, gamenetId, priceId);
    
        await act.Should().ThrowAsync<Exception>();
    
        _unitOfWork.Verify(x => x.Begin(), Times.Once);
        _unitOfWork.Verify(x => x.Rollback(), Times.Once);
        _unitOfWork.Verify(x => x.Commit(), Times.Never);
    
        _facilityService.Verify(x =>
                x.VipFacilityAssignment(It.IsAny<VipFacilityAssignmentDto>(), It.IsAny<long>()),
            Times.Never);
    }
}