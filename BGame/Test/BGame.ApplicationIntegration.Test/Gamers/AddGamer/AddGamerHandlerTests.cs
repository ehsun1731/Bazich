using BGame.Application.Gamers.AddGamer;
using BGame.Application.Gamers.AddGamer.Contracts;
using BGame.Application.Gamers.AddGamer.Contracts.Commands;
using BGame.Entities.Infrastructure.Enums;
using BGame.Services.Common.Interfaces.identity;
using BGame.Services.Common.Interfaces.Security;
using BGame.Services.Common.Interfaces.Security.DTOs;
using BGame.Services.Gamers.Contracts;
using BGame.Services.Gamers.Contracts.DTOs.Request;
using BGame.Services.Security.RefreshTokens.Contracts;
using BGame.Services.Security.RefreshTokens.Contracts.DTOs.Request;
using BGame.Services.Security.UserDevices.Contracts;
using BGame.Services.Security.UserDevices.Contracts.DTOs.Request;
using BGame.Services.Security.UserSessions.Contracts;
using BGame.Services.Security.UserSessions.Contracts.DTOs.Request;
using BGame.Services.UnitOfWorks;
using BGame.Services.Users.Contracts;
using BGame.Services.Users.Contracts.DTOs.Request;
using BGame.Services.Users.Contracts.DTOs.Response;
using FluentAssertions;
using Moq;

namespace BGame.ApplicationIntegration.Test.Gamers.AddGamer;

public class AddGamerHandlerTests
{
    private readonly AddGamerHandler _sut;
    private readonly Mock<UserService> _userServiceMock;
    private readonly Mock<GamerService> _gamerServiceMock;
    private readonly Mock<UnitOfWork> _unitOfWorkMock;
    private readonly Mock<ITokenService> _tokenServiceMock;
    private readonly Mock<IIdentityService> _identityServiceMock;
    private readonly Mock<UserDeviceService> _userDeviceServiceMock;
    private readonly Mock<UserSessionService> _userSessionServiceMock;
    private readonly Mock<RefreshTokenService> _refreshTokenServiceMock;

    public AddGamerHandlerTests()
    {
        _unitOfWorkMock = new Mock<UnitOfWork>();
        _userServiceMock = new Mock<UserService>();
        _gamerServiceMock = new Mock<GamerService>();
        _tokenServiceMock = new Mock<ITokenService>();
        _identityServiceMock = new Mock<IIdentityService>();
        _userDeviceServiceMock = new Mock<UserDeviceService>();
        _userSessionServiceMock = new Mock<UserSessionService>();
        _refreshTokenServiceMock = new Mock<RefreshTokenService>();
        _sut = new AddGamerCommandHandler(
            _unitOfWorkMock.Object,
            _userServiceMock.Object,
            _gamerServiceMock.Object,
            _tokenServiceMock.Object,
            _identityServiceMock.Object,
            _userDeviceServiceMock.Object,
            _userSessionServiceMock.Object,
            _refreshTokenServiceMock.Object);
    }
    
     [Fact]
    public async Task Handle_Should_Create_User_And_Gamer_And_Return_Token()
    {
        var hashedPassword = "hashedPassword";
        var userId = "userId";
        var jwt = "jwt-Token";
        var ip = "127.0.0.1";
        var deviceId = 555L;
        var refreshToken = "refresh-token";
        var accessToken = "access-token";
        var expiresAt = DateTime.UtcNow.AddHours(8);
        var cmd = new AddGamerRequestHandlerCommand
        {
            User = new AddUserCommand
            {
                Username = "testUser",
                Password = "123",
                Email = "t@t.com",
                FirstName = "Ali",
                LastName = "Reza",
                PhoneNumber = "09000000000"
            },
            Gamer = new AddGamerCommand
            {
                NickName = "ProPlayer",
                BirthDate = new DateOnly(2025,01,01),
                Gender = Gender.Male
            },
            UserDevice = new RegisterUserDeviceCommand()
            {
            DeviceId = "device-01",
            DeviceName = "iPhone",
            OsVersion = "iOS 17",
            AppVersion = "1.0.0"
            }
        };
        var basicInfo = new BaseUserInformationDto()
        {
            Id = userId,
            PhoneNumber = cmd.User.PhoneNumber,
            FirstName = cmd.User.FirstName,
            LastName = cmd.User.LastName,
            Email = cmd.User.Email,
            Username = cmd.User.Username,
            Roles = new List<string>() { "Gamer" }
        };
        var createAccessTokenResultDto = new CreateAccessTokenResultDto()
        {
            AccessToken = accessToken,
            Jit = "jit-123"
        };
        _identityServiceMock.Setup(_ => _.HashString(cmd.User.Password))
            .Returns(hashedPassword);
        _userServiceMock.Setup(_ => _.AddGamerUser(It.Is<AddGamerUserDto>(_ =>
                _.Password == hashedPassword &&
                _.Username == cmd.User.Username &&
                _.FirstName == cmd.User.FirstName &&
                _.LastName == cmd.User.LastName &&
                _.Email == cmd.User.Email)))
            .ReturnsAsync(userId);
        _userServiceMock.Setup(_ => _.AddGamerRole(userId))
            .ReturnsAsync(basicInfo);
        _tokenServiceMock.Setup(_ => _.OldGenerateToken(
                It.Is<BaseUserInformationDto>(_ =>
                    _.Id == basicInfo.Id &&
                    _.FirstName == basicInfo.FirstName &&
                    _.LastName == basicInfo.LastName &&
                    _.Email == basicInfo.Email &&
                    _.Username == basicInfo.Username &&
                    _.PhoneNumber == basicInfo.PhoneNumber &&
                    _.Roles.All(r => basicInfo.Roles.Contains(r)))))
            .Returns(jwt);
        _userDeviceServiceMock
            .Setup(s => s.RegisterOrUpdate(userId, It.Is<RegisterUserDeviceDto>(d =>
                d.DeviceId == cmd.UserDevice.DeviceId &&
                d.DeviceName == cmd.UserDevice.DeviceName &&
                d.OsVersion == cmd.UserDevice.OsVersion &&
                d.AppVersion == cmd.UserDevice.AppVersion)))
            .ReturnsAsync(deviceId);
        _tokenServiceMock
            .Setup(s => s.CreateAccessToken(It.Is<BaseUserInformationDto>(u =>
                u.Id == basicInfo.Id &&
                u.Username == basicInfo.Username &&
                u.FirstName == basicInfo.FirstName &&
                u.LastName == basicInfo.LastName &&
                u.Email == basicInfo.Email &&
                u.PhoneNumber == basicInfo.PhoneNumber &&
                u.Roles.SequenceEqual(basicInfo.Roles)), deviceId))
            .Returns(createAccessTokenResultDto);
        _tokenServiceMock
            .Setup(s => s.CreateRefreshToken())
            .Returns(refreshToken);
        
        
        var result = await _sut.Handle(cmd,ip);

        result.Should().NotBeNull();
        result.AccessToken.Should().Be(accessToken);
        result.RefreshToken.Should().Be(refreshToken);
        result.Id.Should().Be(basicInfo.Id);
        result.Username.Should().Be(basicInfo.Username);
        result.PhoneNumber.Should().Be(basicInfo.PhoneNumber);
        result.FirstName.Should().Be(basicInfo.FirstName);
        result.LastName.Should().Be(basicInfo.LastName);
        result.Email.Should().Be(basicInfo.Email);
        result.Roles.Should().BeEquivalentTo(basicInfo.Roles);        
        _unitOfWorkMock.Verify(x => x.Begin(), Times.Once);
        _identityServiceMock.Verify(_ => _.HashString(cmd.User.Password),
            Times.Once);
        _userServiceMock.Verify(x =>
                x.AddGamerUser(It.Is<AddGamerUserDto>(_ =>
                    _.Username == cmd.User.Username &&
                    _.FirstName == cmd.User.FirstName &&
                    _.LastName == cmd.User.LastName &&
                    _.Password == hashedPassword &&
                    _.Email == cmd.User.Email)),
            Times.Once);
        _gamerServiceMock.Verify(_ => _.Add(It.Is<AddGamerDto>(_ =>
                _.NickName == cmd.Gamer.NickName &&
                _.Gender == cmd.Gamer.Gender &&
                _.BirthDate == cmd.Gamer.BirthDate &&
                _.UserId == userId)),
            Times.Once);
        _userDeviceServiceMock.Verify(s => s.RegisterOrUpdate(userId, It.Is<RegisterUserDeviceDto>(_ =>
            _.DeviceId == cmd.UserDevice.DeviceId &&
            _.DeviceName == cmd.UserDevice.DeviceName &&
            _.OsVersion == cmd.UserDevice.OsVersion &&
            _.AppVersion == cmd.UserDevice.AppVersion
        )), Times.Once);
        _refreshTokenServiceMock.Verify(s => s.Add(deviceId, It.Is<AddRefreshTokenDto>(r =>
            r.Token == refreshToken && r.CreatedByIp == ip && r.ExpiresAt > DateTime.UtcNow)), Times.Once);
        _userSessionServiceMock.Verify(s => s.Add(deviceId, It.IsAny<AddUserSessionDto>()), Times.Once);///ehsan:q:ino khastam beshkanamesh be it is natoonestam.say kardam az khate 68 estefade konam.
        _unitOfWorkMock.Verify(x => x.Commit(), Times.Once);
        _unitOfWorkMock.Verify(x => x.Rollback(), Times.Never);
    }
    
    [Fact]
    public async Task Handle_Should_Rollback_When_Exception_Occurs()
    {
        var ip = "127.0.0.1";
        var cmd = new AddGamerRequestHandlerCommand
        {
            User = new AddUserCommand
            {
                Username = "testUser",
                Password = "123",
                Email = "t@t.com",
                FirstName = "Ali",
                LastName = "Reza",
                PhoneNumber = "09000000000"
            },
            Gamer = new AddGamerCommand
            {
                NickName = "ProPlayer",
                BirthDate = new DateOnly(2025, 01, 01),
                Gender = Gender.Male
            },
            UserDevice = new RegisterUserDeviceCommand()
            {
                DeviceId = "device-01",
                DeviceName = "iPhone",
                OsVersion = "iOS 17",
                AppVersion = "1.0.0"
            }
        };
        var hashedPassword = "hashedPassword";
        _identityServiceMock
            .Setup(_ => _.HashString(cmd.User.Password))
            .Returns(hashedPassword);
        _userServiceMock
            .Setup(_ => _.AddGamerUser(It.IsAny<AddGamerUserDto>()))
            .ThrowsAsync(new Exception("User create failed"));
    
        
        Func<Task> act = async () => await _sut.Handle(cmd,ip);

        
        await act.Should().ThrowAsync<Exception>()
            .WithMessage("User create failed");
        _unitOfWorkMock.Verify(x => x.Begin(), Times.Once);
        _identityServiceMock.Verify(_ => _.HashString(cmd.User.Password),
            Times.Once);
        _userServiceMock.Verify(_ => _.AddGamerUser(It.IsAny<AddGamerUserDto>()),
            Times.Once);
        _gamerServiceMock.Verify(_ => _.Add(It.IsAny<AddGamerDto>()), Times.Never);
        _tokenServiceMock.Verify(_ => _.OldGenerateToken(It.IsAny<BaseUserInformationDto>()), Times.Never);
        _unitOfWorkMock.Verify(x => x.Commit(), Times.Never);
        _unitOfWorkMock.Verify(x => x.Rollback(), Times.Once);
    }

}
