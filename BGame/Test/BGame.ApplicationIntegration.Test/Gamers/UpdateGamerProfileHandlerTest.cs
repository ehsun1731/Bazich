using BGame.Application.Gamers.UpdateGamerProfile;
using BGame.Application.Gamers.UpdateGamerProfile.Contracts;
using BGame.Application.Gamers.UpdateGamerProfile.Contracts.Commands;
using BGame.Services.Gamers.Contracts;
using BGame.Services.Gamers.Contracts.DTOs.Request;
using BGame.Services.UnitOfWorks;
using BGame.Services.Users.Contracts;
using BGame.Services.Users.Contracts.DTOs.Request;
using Moq;

namespace BGame.ApplicationIntegration.Test.Gamers;

public class UpdateGamerProfileHandlerTest
{
    private readonly UpdateGamerProfileHandler _handler;
    private readonly Mock<UserService> _userServiceMock;
    private readonly Mock<GamerService> _gamerServiceMock;
    private readonly Mock<UnitOfWork> _unitOfWorkMock;

    public UpdateGamerProfileHandlerTest()
    {
        _userServiceMock = new Mock<UserService>();
        _gamerServiceMock = new Mock<GamerService>();
        _unitOfWorkMock = new Mock<UnitOfWork>();
        _handler = new UpdateGamerProfileCommandHandler(
            _userServiceMock.Object,
            _gamerServiceMock.Object,
            _unitOfWorkMock.Object);
    }

    [Fact]
    public async Task Handle_should_update_gamer_profile_properly()
    {
        var command = new UpdateGamerProfileCommand()
        {
            UserName = "user1",
            FirstName = "John",
            LastName = "Doe",
            Email = "john@test.com",
            NicKName = "ProGamer",
            Avatar = "avatar.png",
            CityId = 10,
            PlatformId = 5
        };

        var userId = "U-123";


        await _handler.Handle(command, userId);


        _userServiceMock.Verify(s => s.UpdateGamerUser(
                userId,
                It.Is<UpdateGamerUserDto>(dto =>
                    dto.Username == "user1" &&
                    dto.Avatar == "avatar.png" &&
                    dto.FirstName == "John" &&
                    dto.LastName == "Doe" &&
                    dto.Email == "john@test.com"
                )),
            Times.Once);


        _gamerServiceMock.Verify(s => s.Update(
                userId,
                It.Is<UpdateGamerDto>(dto =>
                    dto.NicKName == "ProGamer" &&
                    dto.CityId == 10 &&
                    dto.PlatformId == 5
                )),
            Times.Once);


        _unitOfWorkMock.Verify(u => u.Begin(), Times.Once);
        _unitOfWorkMock.Verify(u => u.Commit(), Times.Once);
        _unitOfWorkMock.Verify(u => u.Rollback(), Times.Never);
    }
}