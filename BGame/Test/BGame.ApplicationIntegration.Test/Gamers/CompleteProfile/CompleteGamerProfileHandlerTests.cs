using BGame.Application.Gamers.CompleteProfile;
using BGame.Application.Gamers.CompleteProfile.Contracts;
using BGame.Application.Gamers.CompleteProfile.Contracts.Command;
using BGame.Services.Gamers.Contracts;
using BGame.Services.Gamers.Contracts.DTOs.Request;
using BGame.Services.UnitOfWorks;
using BGame.Services.Users.Contracts;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;
using Moq;

namespace BGame.ApplicationIntegration.Test.Gamers.CompleteProfile;

public class CompleteGamerProfileHandlerTests : BusinessIntegrationTest
{
    private readonly Mock<UnitOfWork> _unitOfWorkMock;
    private readonly Mock<GamerService> _gamerServiceMock;
    private readonly Mock<UserService> _userServiceMock;
    private readonly CompleteGamerProfileCommandHandler _sut;

    public CompleteGamerProfileHandlerTests()
    {
        _unitOfWorkMock = new Mock<UnitOfWork>();
        _gamerServiceMock = new Mock<GamerService>();
        _userServiceMock = new Mock<UserService>();

        _sut = new CompleteGamerProfileCommandHandler(
            _unitOfWorkMock.Object,
            _gamerServiceMock.Object,
            _userServiceMock.Object);
    }

    [Fact]
    public async Task
        Handle_complete_gamer_profile_with_set_cityId_PlatformId_gameIds_and_change_isComplete_in_user_to_true_properly()
    {
        var userId = "user-id";
        var command = new CompleteGamerProfileHandlerCommand()
        {
            PlatformId = 111,
            CityId = 222,
            GameIds = new List<int>()
            {
                333
            }
        };

        await _sut.Handle(userId, command);

        _unitOfWorkMock.Verify(u => u.Begin(), Times.Once);
        _gamerServiceMock.Verify(g => g.CompleteProfile(
            userId,
            It.Is<CompleteGamerProfileDto>(dto =>
                dto.CityId == command.CityId &&
                dto.PlatformIds.Count == 1 &&
                dto.PlatformIds.Contains(command.PlatformId) &&
                dto.GameIds.Count == command.GameIds.Count &&
                dto.GameIds.All(id => command.GameIds.Contains(id))
            )), Times.Once);
        _userServiceMock.Verify(u => u.CompleteProfile(userId), Times.Once);
        _unitOfWorkMock.Verify(u => u.Commit(), Times.Once);
    }
}