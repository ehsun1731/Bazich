using BGame.Application.Gamenet.AddGamenet;
using BGame.Application.Gamenet.AddGamenet.Contracts;
using BGame.Application.Gamenet.AddGamenet.Contracts.Commands;
using BGame.Services.Common.Interfaces.identity;
using BGame.Services.Common.Interfaces.Security;
using BGame.Services.Gamenets.Contracts;
using BGame.Services.Gamenets.Contracts.DTOs.Request;
using BGame.Services.UnitOfWorks;
using BGame.Services.Users.Contracts;
using BGame.Services.Users.Contracts.DTOs.Request;
using BGame.Services.Users.Contracts.DTOs.Response;
using FluentAssertions;
using Moq;

namespace BGame.ApplicationIntegration.Test.Gamenets.AddGamenet;

public class AddGamenetHandlerTests
{
    private readonly AddGamenetHandler _sut;
    private readonly Mock<UserService> _userServiceMock;
    private readonly Mock<GamenetService> _gamenetServiceMock;
    private readonly Mock<UnitOfWork> _unitOfWorkMock;
    private readonly Mock<ITokenService> _tokenServiceMock;
    private readonly Mock<IIdentityService> _identityServiceMock;

    public AddGamenetHandlerTests()
    {
        _unitOfWorkMock = new Mock<UnitOfWork>();
        _userServiceMock = new Mock<UserService>();
        _gamenetServiceMock = new Mock<GamenetService>();
        _tokenServiceMock = new Mock<ITokenService>();
        _identityServiceMock = new Mock<IIdentityService>();

        _sut = new AddGamenetCommandHandler(
            _userServiceMock.Object,
            _gamenetServiceMock.Object,
            _tokenServiceMock.Object,
            _unitOfWorkMock.Object,
            _identityServiceMock.Object);
    }


    [Fact]
    public async Task Handle_Should_Create_User_And_Gamenet_And_Return_Token()
    {
        var hashedPassword = "hashed-pass";
        var userId = "UID123";
        var jwt = "jwt-token";
        long gamenetId = 6;
        var cmd = new AddGamenetHandlerCommand
        {
            User = new AddGamenetUserCommand
            {
                Username = "testUser",
                Password = "123",
                FirstName = "Ali",
                LastName = "Reza",
                NationalCode = "1234567899",
                PhoneNumber = "09000000000",
                Email = "a@a.com"
            },
            Gamenet = new AddGamenetCommand
            {
                Name = "ProNet",
                Licence = "LIC-123",
                LandLinePhone = "07132220000"
            }
        };
        var baseInfo = new BaseUserInformationDto
        {
            Id = userId,
            PhoneNumber = cmd.User.PhoneNumber,
            FirstName = cmd.User.FirstName,
            LastName = cmd.User.LastName,
            Username = cmd.User.Username,
            Email = cmd.User.Email,
            Roles = new List<string> { "Gamenet" }
        };
        _identityServiceMock.Setup(x => x.HashString(cmd.User.Password))
            .Returns(hashedPassword);
        _userServiceMock.Setup(x => x.AddGamenetUser(It.Is<AddGamenetUserDto>(_ =>
                _.Username == cmd.User.Username &&
                _.Password == hashedPassword &&
                _.Email == cmd.User.Email &&
                _.FirstName == cmd.User.FirstName &&
                _.LastName == cmd.User.LastName &&
                _.PhoneNumber == cmd.User.PhoneNumber &&
                _.NationalCode == cmd.User.NationalCode)))
            .ReturnsAsync(userId);
        _gamenetServiceMock.Setup(x =>
                x.Add(It.Is<AddGamenetDto>(_ =>
                    _.UserId == userId &&
                    _.Name == cmd.Gamenet.Name &&
                    _.Licence == cmd.Gamenet.Licence &&
                    _.LandLinePhone == cmd.Gamenet.LandLinePhone)))
            .ReturnsAsync(gamenetId);
        _userServiceMock.Setup(x => x.AddGamenetRole(userId,gamenetId))
            .ReturnsAsync(baseInfo);
        _tokenServiceMock.Setup(x =>
                x.OldGenerateToken(It.Is<BaseUserInformationDto>(_ =>
                    _.Id == baseInfo.Id &&
                    _.FirstName == baseInfo.FirstName &&
                    _.LastName == baseInfo.LastName &&
                    _.Email == baseInfo.Email &&
                    _.Username == baseInfo.Username &&
                    _.PhoneNumber == baseInfo.PhoneNumber &&
                    _.Roles.All(r => baseInfo.Roles.Contains(r)))))
            .Returns(jwt);

        // Act
        var result = await _sut.Handle(cmd);

        // Assert
        result.Should().Be(jwt);
        _unitOfWorkMock.Verify(x => x.Begin(), Times.Once);
        _identityServiceMock.Verify(x => x.HashString(cmd.User.Password), Times.Once);
        _userServiceMock.Verify(x => x.AddGamenetUser(It.Is<AddGamenetUserDto>(_ =>
            _.Username == cmd.User.Username &&
            _.Password == hashedPassword &&
            _.Email == cmd.User.Email &&
            _.FirstName == cmd.User.FirstName &&
            _.LastName == cmd.User.LastName &&
            _.PhoneNumber == cmd.User.PhoneNumber &&
            _.NationalCode == cmd.User.NationalCode)), Times.Once);
        _gamenetServiceMock.Verify(x => x.Add(It.Is<AddGamenetDto>(_ =>
            _.UserId == userId &&
            _.Name == cmd.Gamenet.Name &&
            _.Licence == cmd.Gamenet.Licence &&
            _.LandLinePhone == cmd.Gamenet.LandLinePhone)), Times.Once);
        _tokenServiceMock.Verify(x => x.OldGenerateToken(It.Is<BaseUserInformationDto>(_ =>
            _.Id == baseInfo.Id &&
            _.FirstName == baseInfo.FirstName &&
            _.LastName == baseInfo.LastName &&
            _.Email == baseInfo.Email &&
            _.Username == baseInfo.Username &&
            _.PhoneNumber == baseInfo.PhoneNumber &&
            _.Roles.All(r => baseInfo.Roles.Contains(r)))), Times.Once);
        _unitOfWorkMock.Verify(x => x.Commit(), Times.Once);
        _unitOfWorkMock.Verify(x => x.Rollback(), Times.Never);
    }


    [Fact]
    public async Task Handle_Should_Rollback_When_Exception_Occurs()
    {
        var cmd = new AddGamenetHandlerCommand
        {
            User = new AddGamenetUserCommand
            {
                Username = "testUser",
                Password = "123",
                FirstName = "Ali",
                LastName = "Reza",
                NationalCode = "1234567899",
                PhoneNumber = "09000000000",
                Email = "a@a.com"
            },
            Gamenet = new AddGamenetCommand
            {
                Name = "ProNet",
                Licence = "LIC-123",
                LandLinePhone = "07132220000"
            }
        };

        var hashedPassword = "hashed-pass";

        _identityServiceMock.Setup(x => x.HashString(cmd.User.Password))
            .Returns(hashedPassword);

        _userServiceMock.Setup(x => x.AddGamenetUser(It.IsAny<AddGamenetUserDto>()))
            .ThrowsAsync(new Exception("User create failed"));

        Func<Task> act = async () => await _sut.Handle(cmd);

        await act.Should().ThrowAsync<Exception>()
            .WithMessage("User create failed");

        _unitOfWorkMock.Verify(x => x.Begin(), Times.Once);
        _identityServiceMock.Verify(x => x.HashString(cmd.User.Password), Times.Once);
        _userServiceMock.Verify(x => x.AddGamenetUser(It.IsAny<AddGamenetUserDto>()), Times.Once);

        _gamenetServiceMock.Verify(x => x.Add(It.IsAny<AddGamenetDto>()), Times.Never);
        _tokenServiceMock.Verify(x => x.OldGenerateToken(It.IsAny<BaseUserInformationDto>()), Times.Never);
        _unitOfWorkMock.Verify(x => x.Commit(), Times.Never);
        _unitOfWorkMock.Verify(x => x.Rollback(), Times.Once);
    }
}
