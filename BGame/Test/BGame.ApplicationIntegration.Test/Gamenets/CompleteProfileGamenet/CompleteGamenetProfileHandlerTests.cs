using BGame.Application.Gamenet.CompleteProfile;
using BGame.Application.Gamenet.CompleteProfile.Contracts;
using BGame.Application.Gamenet.CompleteProfile.Contracts.Command;
using BGame.Services.Gamenets.Contracts;
using BGame.Services.Gamenets.Contracts.DTOs.Request;
using BGame.Services.UnitOfWorks;
using BGame.Services.Users.Contracts;
using FluentAssertions;
using Moq;

namespace BGame.ApplicationIntegration.Test.Gamenets.CompleteProfileGamenet;

public class CompleteGamenetProfileHandlerTests
{
     private readonly CompleteGamenetProfileHandler _sut;
    private readonly Mock<UnitOfWork> _unitOfWorkMock;
    private readonly Mock<GamenetService> _gamenetServiceMock;
    private readonly Mock<UserService> _userServiceMock;

    public CompleteGamenetProfileHandlerTests()
    {
        _unitOfWorkMock = new Mock<UnitOfWork>();
        _gamenetServiceMock = new Mock<GamenetService>();
        _userServiceMock = new Mock<UserService>();
        _sut = new CompleteGamenetProfileCommandHandler(
            _unitOfWorkMock.Object,
            _gamenetServiceMock.Object,
            _userServiceMock.Object);
    }

    [Fact]
    public async Task Handle_Should_Complete_Profile_And_Commit()
    {
        // Arrange
        var userId = "U123";
        var cmd = new CompleteGamenetProfileCommand
        {
            Address = "Test Address",
            CityId = 10,
            Coordinate = new CompleteGamenetProfileCoordinateCommand { Lat = 1.1, Long = 2.2 },
            PlatformsCount = new List<CompleteGamenetProfilePlatformsCountCommand>
            {
                new() { PlatformId = 1, Count = 2 },
                new() { PlatformId = 2, Count = 1 }
            }
        };
        
        
        // Act
        await _sut.Handle(userId, cmd);

        
        // Assert
        _unitOfWorkMock.Verify(x => x.Begin(), Times.Once);
        _gamenetServiceMock.Verify(x => x.CompleteProfile(
            userId,
            It.Is<CompleteGamenetProfileDto>(dto =>
                dto.Address == cmd.Address &&
                dto.CityId == cmd.CityId &&
                dto.Coordinate.Lat == cmd.Coordinate.Lat &&
                dto.Coordinate.Long == cmd.Coordinate.Long &&
                dto.PlatformsCount.Count == 2 &&
                dto.PlatformsCount.Any(p => p.PlatformId == 1 && p.Count == 2) &&
                dto.PlatformsCount.Any(p => p.PlatformId == 2 && p.Count == 1)
            )), Times.Once);
        _userServiceMock.Verify(x => x.CompleteProfile(userId), Times.Once);
        _unitOfWorkMock.Verify(x => x.Commit(), Times.Once);
        _unitOfWorkMock.Verify(x => x.Rollback(), Times.Never);
    }

    [Fact]
    public async Task Handle_Should_Rollback_When_Exception_Occurs()
    {
        // Arrange
        var userId = "U999";
        var cmd = new CompleteGamenetProfileCommand
        {
            Address = "Test Address",
            CityId = 10,
            Coordinate = new CompleteGamenetProfileCoordinateCommand { Lat = 1, Long = 2 },
            PlatformsCount = new List<CompleteGamenetProfilePlatformsCountCommand>
            {
                new() { PlatformId = 1, Count = 1 }
            }
        };
        _gamenetServiceMock
            .Setup(x => x.CompleteProfile(It.IsAny<string>(), It.IsAny<CompleteGamenetProfileDto>()))
            .ThrowsAsync(new Exception("platform error"));

        // Act
        Func<Task> act = async () => await _sut.Handle(userId, cmd);

        // Assert
        await act.Should().ThrowAsync<Exception>()
            .WithMessage("platform error");
        _unitOfWorkMock.Verify(x => x.Begin(), Times.Once);
        _gamenetServiceMock.Verify(x => x.CompleteProfile(It.IsAny<string>(), It.IsAny<CompleteGamenetProfileDto>()), Times.Once);
        _userServiceMock.Verify(x => x.CompleteProfile(It.IsAny<string>()), Times.Never);
        _unitOfWorkMock.Verify(x => x.Commit(), Times.Never);
        _unitOfWorkMock.Verify(x => x.Rollback(), Times.Once);
    }
}